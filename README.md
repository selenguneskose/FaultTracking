# Arıza Takip Sistemi (FaultTracking)

Katmanlı mimariyle geliştirilmiş, PostgreSQL/PostGIS tabanlı bir arıza bildirim, ekip atama ve harita üzerinde takip uygulamasıdır.

## Mimari

- **`FaultTracking.Common`** — Entity modelleri, DTO'lar, enum'lar ve rol sabitleri
- **`FaultTracking.Data`** — `AppDbContext`, snake_case tablo/kolon eşleştirme ve anahtarsız view/function tipleri
- **`FaultTracking.DataAccess`** — Generic repository ve özel sorgular (`IFaultRepository`, `ITeamRepository`, `IInterventionRepository`)
- **`FaultTracking.Business`** — İş kuralları, JWT üretimi, şifre hash'leme, durum makinesi (`AllowedTransitions`) ve yetki kontrolleri
- **`FaultTracking.API`** — REST uç noktaları, Swagger, JWT Bearer doğrulama, CORS ve global hata yakalama middleware'i
- **`frontend/`** — Ayrı sunucuda çalışan vanilla HTML/CSS/JS + Leaflet harita arayüzü
- **`database/`** — PostgreSQL şeması, view ve PostGIS fonksiyonu

## Teknolojiler

- .NET (`net11.0`) / ASP.NET Core Web API / Entity Framework Core
- PostgreSQL `18.4` + PostGIS eklentisi
- JWT Bearer kimlik doğrulama ve rol bazlı yetkilendirme (`Citizen`, `Operator`, `TeamLeader`, `Admin`)
- HTML / CSS / JavaScript + Leaflet (`OpenStreetMap`)

## Veritabanı

- **`database/01_schema.sql`**: `users`, `equipment`, `teams`, `faults`, `interventions` tabloları ve kısıtlamalar (`CHECK`, `UNIQUE`, `FOREIGN KEY`)
- **`database/02_view_and_function.sql`**:
  - `vw_open_faults`: aktif arızaları, ekipman kodunu ve atanmış ekibi tek sonuç kümesinde birleştiren view
  - `fn_nearest_available_teams(p_fault_id, p_limit)`: PostGIS `ST_Distance` (`geography`, SRID 4326) ile bir arızaya en yakın müsait ekipleri km cinsinden döndüren fonksiyon

ER diyagramı: `docs/er-diagram.png`

## Kurulum ve Çalıştırma

### 1. Veritabanı
`fault_tracking` veritabanını oluşturup SQL dosyalarını sırayla çalıştırın:

```bash
createdb fault_tracking
psql -d fault_tracking -f database/01_schema.sql
psql -d fault_tracking -f database/02_view_and_function.sql
```

### 2. Backend API
`FaultTracking.API/appsettings.Development.json` dosyası güvenlik nedeniyle depoda tutulmaz. Yerel ortamınızda PostgreSQL bağlantı dizesini ve JWT ayarlarını yapılandırdıktan sonra API'yi başlatın:

```bash
dotnet run --project FaultTracking.API
```

- API adresi: `http://localhost:5080`
- Swagger UI: `http://localhost:5080/swagger`

### 3. Frontend
Ayrı bir Terminal sekmesinde:

```bash
cd frontend
python3 -m http.server 5500
```

- Arayüz adresi: `http://localhost:5500` *(CORS nedeniyle `file://` yerine HTTP üzerinden açılmalıdır.)*

## Test Kullanıcıları ve Roller

Kayıt ucundan (`POST /api/Auth/register`) açılan her hesap güvenlik gereği `Citizen` (`role = 1`) rolüyle başlar. Test amaçlı `TeamLeader` veya `Admin` hesabı oluşturmak için kayıt olduktan sonra veritabanında rolü güncelleyebilirsiniz:

```sql
UPDATE users SET role = 4 WHERE email = 'admin@test.com'; -- Admin
UPDATE users SET role = 3 WHERE email = 'sef@test.com';   -- TeamLeader
```

*(Roller: `1` Citizen, `2` Operator, `3` TeamLeader, `4` Admin)*

## Temel API Uç Noktaları

| Modül | Metot ve Yol | Açıklama |
| --- | --- | --- |
| Auth | `POST /api/Auth/register`, `POST /api/Auth/login` | Kayıt ve giriş (JWT döner) |
| Faults | `GET /api/Faults/map` | Herkese açık aktif arızalar |
| Faults | `POST /api/Faults` | Yeni arıza bildirimi |
| Faults | `GET /api/Faults/pending`, `POST /api/Faults/{id}/approve`, `POST /api/Faults/{id}/reject` | Bekleyen bildirim yönetimi |
| Teams | `GET /api/Teams`, `POST /api/Teams`, `PUT /api/Teams/my/location` | Ekip listeleme, ekleme ve konum güncelleme |
| Interventions | `POST /api/Interventions`, `GET /api/Interventions/fault/{faultId}`, `GET /api/Interventions/my`, `PUT /api/Interventions/{id}/status` | Ekip atama ve müdahale yaşam döngüsü |
| Dispatch | `GET /api/Dispatch/open-faults`, `GET /api/Dispatch/faults/{faultId}/nearest-teams` | View ve PostGIS function sorguları |

## Tasarım Notları

- **Durum makinesi**: Müdahale geçişleri `Assigned → EnRoute → OnSite → Completed` (ve herhangi bir adımdan `Cancelled`) kuralına tabidir; geçersiz geçişler `400 Bad Request` döner.
- **Tek transaction / Scoped `DbContext`**: Ekip atamasında arıza, ekip ve müdahale tek `SaveChanges` çağrısıyla kaydedilir.
- **Yetkilendirme ayrımı**: `401` kimlik doğrulama eksikliğini, `403` rol/sahiplik yetersizliğini ifade eder.
- **XSS koruması**: Kullanıcı kaynaklı metinler arayüze basılmadan önce `escapeHtml` ile temizlenir.
- **Bilinen kapsam sınırları**: Harita 15 saniyelik polling ile güncellenir (WebSocket/SignalR kapsam dışı). Token'lar basitlik için `localStorage` içinde tutulur; üretim ortamında `httpOnly` çerez tercih edilmelidir.
