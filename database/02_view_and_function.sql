-- Aktif arizalar + ekipman + o an atanmis ekip (sanal tablo)
CREATE OR REPLACE VIEW vw_open_faults AS
SELECT
    f.id           AS fault_id,
    f.description,
    f.priority,
    f.status,
    f.latitude,
    f.longitude,
    f.created_at,
    e.code         AS equipment_code,
    t.id           AS team_id,
    t.name         AS team_name,
    i.status       AS current_intervention_status
FROM faults f
LEFT JOIN equipment e     ON e.id = f.equipment_id
LEFT JOIN interventions i ON i.fault_id = f.id AND i.status NOT IN (4, 5)
LEFT JOIN teams t         ON t.id = i.team_id
WHERE f.status IN (2, 3, 4);

-- Bir arizaya en yakin musait ekipler (mesafe km, PostGIS)
CREATE OR REPLACE FUNCTION fn_nearest_available_teams(p_fault_id integer, p_limit integer DEFAULT 3)
RETURNS TABLE (team_id integer, team_name varchar, distance_km double precision)
LANGUAGE sql STABLE
AS $$
    SELECT
        t.id,
        t.name::varchar,
        ST_Distance(
            ST_SetSRID(ST_MakePoint(t.longitude, t.latitude), 4326)::geography,
            ST_SetSRID(ST_MakePoint(f.longitude, f.latitude), 4326)::geography
        ) / 1000
    FROM faults f
    JOIN teams t ON t.status = 1
    WHERE f.id = p_fault_id
      AND t.latitude IS NOT NULL
      AND t.longitude IS NOT NULL
    ORDER BY 3
    LIMIT p_limit;
$$;
