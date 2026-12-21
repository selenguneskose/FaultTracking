// Backend adresi (backend ayri bir sunucuda calisir)
const API_BASE = 'http://localhost:5080/api';

const LABELS = {
  priority: { Low: 'Düşük', Medium: 'Orta', High: 'Yüksek', Critical: 'Kritik' },
  faultStatus: { Reported: 'Onay bekliyor', Open: 'Açık', Assigned: 'Ekip atandı', InProgress: 'Müdahalede', Resolved: 'Çözüldü', Rejected: 'Reddedildi' },
  interventionStatus: { Assigned: 'Atandı', EnRoute: 'Yolda', OnSite: 'Sahada', Completed: 'Tamamlandı', Cancelled: 'İptal edildi' },
  teamStatus: { Available: 'Müsait', EnRoute: 'Yolda', Busy: 'Meşgul' },
  role: { Citizen: 'Vatandaş', Operator: 'Operatör', TeamLeader: 'Ekip Şefi', Admin: 'Yönetici' }
};

const PRIORITY_COLORS = { Low: '#2e9e5b', Medium: '#d4a300', High: '#ee7a1a', Critical: '#c62828' };

// --- Oturum (token) islemleri ---
function getAuth() {
  try {
    const auth = JSON.parse(localStorage.getItem('auth'));
    if (auth && auth.expiresAt && new Date(auth.expiresAt) < new Date()) {
      localStorage.removeItem('auth');
      return null;
    }
    return auth;
  } catch {
    return null;
  }
}
function setAuth(auth) { localStorage.setItem('auth', JSON.stringify(auth)); }
function clearAuth() { localStorage.removeItem('auth'); }

// Kullanicidan gelen metni HTML'e basmadan once temizler (XSS korumasi)
function escapeHtml(value) {
  return String(value ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
}

function fmtDate(iso) { return new Date(iso).toLocaleString('tr-TR'); }

function badge(text, color) {
  return `<span class="badge" style="background:${color}">${escapeHtml(text)}</span>`;
}

function extractError(data, status) {
  if (data) {
    if (data.error) return data.error;
    if (data.errors) return Object.values(data.errors).flat().join(' ');
    if (data.title) return data.title;
  }
  if (status === 401) return 'Oturum gerekli veya süresi dolmuş. Lütfen giriş yapın.';
  if (status === 403) return 'Bu işlem için yetkiniz yok.';
  return `Beklenmeyen hata (${status}).`;
}

// Tum API cagrilari buradan gecer; varsa token'i otomatik ekler
async function apiFetch(path, options = {}) {
  const auth = getAuth();
  const headers = { 'Content-Type': 'application/json', ...(options.headers || {}) };
  if (auth && auth.token) headers['Authorization'] = 'Bearer ' + auth.token;

  const response = await fetch(API_BASE + path, { ...options, headers });
  const text = await response.text();
  let data = null;
  if (text) {
    try { data = JSON.parse(text); } catch { data = null; }
  }

  if (!response.ok) {
    throw new Error(extractError(data, response.status));
  }
  return data;
}

// --- Ortak ust menu ---
function renderNav() {
  const nav = document.getElementById('nav');
  if (!nav) return;
  const auth = getAuth();
  let html = '<a href="index.html">Harita</a>';
  if (auth) {
    html += '<a href="report.html">Arıza Bildir</a>';
    if (auth.role !== 'Citizen') html += '<a href="panel.html">Panel</a>';
    html += `<span class="user">${escapeHtml(auth.fullName)} (${escapeHtml(LABELS.role[auth.role] || auth.role)})</span>`;
    html += '<button id="logoutBtn" type="button">Çıkış</button>';
  } else {
    html += '<a href="login.html">Giriş / Kayıt</a>';
  }
  nav.innerHTML = html;
  const logout = document.getElementById('logoutBtn');
  if (logout) {
    logout.addEventListener('click', () => { clearAuth(); window.location.href = 'index.html'; });
  }
}

// Giris gerektiren sayfalarda cagrilir; uygun degilse baska sayfaya yollar
function requireLogin(allowedRoles) {
  const auth = getAuth();
  if (!auth) { window.location.href = 'login.html'; return null; }
  if (allowedRoles && !allowedRoles.includes(auth.role)) { window.location.href = 'index.html'; return null; }
  return auth;
}
