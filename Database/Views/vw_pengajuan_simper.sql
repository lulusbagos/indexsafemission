-- SPDX-License-Identifier: MIT
CREATE OR REPLACE VIEW public.vw_pengajuan_simper AS
SELECT
    s.id,
    s.req_id,
    s.permit_id,
    s.nomor,
    s.tanggal,
    s.status,
    s.jenis_simper,
    s.company_id,
    s.departemen,
    s.employee_id,
    u.fullname AS employee_name,
    u.department AS employee_department,
    u.role_id AS employee_role_id,
    unit.kendaraan,
    unit.akses,
    ra.level_approval AS current_level,
    ra.req_status AS current_status,
    ra.status_approval AS status_approval,
    COALESCE(ra.req_status, '') = 'REJECTED' AS is_rejected,
    ra.action_by AS last_action_by,
    ra.action_by_name AS last_action_by_name,
    ra.action_time AS last_action_time,
    ra.notes AS last_action_notes,
    w.workflow_name,
    w.step_level AS workflow_level,
    n.id AS notification_id,
    n.title AS notification_title,
    n.description AS notification_description,
    n.created_at AS notification_time
FROM public.tb_simper s
LEFT JOIN LATERAL (
    SELECT
        u.kendaraan,
        u.jenis_simper,
        u.jam_min,
        u.jam_aktual,
        u.kewenangan AS akses
    FROM public.tb_simper_unit u
    WHERE u.simper_id = s.id
    ORDER BY u.created_at DESC
    LIMIT 1
) unit ON true
LEFT JOIN LATERAL (
    SELECT ra.*
    FROM public.request_approval ra
    WHERE ra.req_id = s.req_id
    ORDER BY ra.level_approval DESC NULLS LAST
    LIMIT 1
) ra ON true
LEFT JOIN public.workflow w ON w.id = ra.workflow_id
LEFT JOIN LATERAL (
    SELECT n.*
    FROM public.notification n
    WHERE n.req_id = s.req_id
    ORDER BY n.created_at DESC
    LIMIT 1
) n ON true
LEFT JOIN public.tb_user u ON u.employee_id = s.employee_id
LEFT JOIN public.tb_user_access ua ON ua.user_id = u.id AND ua.company_id = s.company_id;
