-- ========================================
-- COMPREHENSIVE CHECK: User Access Structure
-- ========================================

-- 1. Check current user's info
SELECT 
    u.id as user_id,
    u.employee_id as nik,
    u.fullname,
    u.role_id as default_role_id,
    r.role_name as default_role_name,
    u.company_id,
    u.company_name,
    u.department_id,
    u.department
FROM public.tb_user u
LEFT JOIN public.tb_role r ON u.role_id = r.id
WHERE u.employee_id = '24051940986'  -- ?? REPLACE WITH YOUR NIK
   OR u.id = 554;  -- ?? OR YOUR USER ID

-- 2. Check user's access (company & department)
SELECT 
    ua.id,
    ua.user_id,
    ua.company_id,
    c.company_name,
    ua.department_id,
    d.department_name,
    ua.created_at
FROM public.tb_user_access ua
LEFT JOIN public.tb_company c ON ua.company_id = c.id
LEFT JOIN public.tb_department d ON ua.department_id = d.id
WHERE ua.user_id = 554  -- ?? REPLACE WITH YOUR USER ID
ORDER BY ua.id;

-- 3. Check user's roles (multi-role support)
SELECT 
    ur.id,
    ur.user_id,
    ur.role_id,
    r.role_name,
    u.employee_id,
    u.fullname
FROM public.tb_user_role ur
JOIN public.tb_role r ON ur.role_id = r.id
JOIN public.tb_user u ON ur.user_id = u.id
WHERE ur.user_id = 554  -- ?? REPLACE WITH YOUR USER ID
ORDER BY ur.role_id;

-- 4. Check ALL SIMPER workflows
SELECT 
    w.id,
    w.workflow_name,
    w.role_id,
    r.role_name,
    w.step_level,
    w.company_id,
    c.company_name,
    w.module_id,
    w.module_name
FROM public.tb_workflow w
LEFT JOIN public.tb_role r ON w.role_id = r.id
LEFT JOIN public.tb_company c ON w.company_id = c.id
WHERE w.module_name = 'SIMPER' OR w.module_id = 'SP'
ORDER BY w.step_level;

-- 5. Check if user's role has SIMPER workflow
SELECT 
    u.id as user_id,
    u.employee_id,
    u.fullname,
    u.role_id as user_role_id,
    r.role_name as user_role_name,
    w.id as workflow_id,
    w.workflow_name,
    w.step_level,
    w.company_id as workflow_company_id
FROM public.tb_user u
JOIN public.tb_role r ON u.role_id = r.id
LEFT JOIN public.tb_workflow w ON w.role_id = u.role_id 
    AND (w.module_name = 'SIMPER' OR w.module_id = 'SP')
WHERE u.id = 554  -- ?? REPLACE WITH YOUR USER ID
ORDER BY w.step_level;

-- ========================================
-- DIAGNOSTIC: What's Missing?
-- ========================================

-- Check: User has role_id, but no workflow for that role?
SELECT 
    u.id as user_id,
    u.employee_id,
    u.role_id,
    r.role_name,
    CASE 
        WHEN EXISTS (
            SELECT 1 FROM tb_workflow w 
            WHERE w.role_id = u.role_id 
              AND (w.module_name = 'SIMPER' OR w.module_id = 'SP')
        ) THEN '? Workflow EXISTS'
        ELSE '? Workflow MISSING'
    END as workflow_status
FROM tb_user u
JOIN tb_role r ON u.role_id = r.id
WHERE u.id = 554;  -- ?? REPLACE WITH YOUR USER ID

-- ========================================
-- FIX OPTIONS
-- ========================================

-- OPTION 1: Add workflow for user's role
-- First, check what role user has:
DO $$
DECLARE
    v_user_role_id INT;
    v_role_name TEXT;
BEGIN
    -- Get user's role
    SELECT role_id, r.role_name 
    INTO v_user_role_id, v_role_name
    FROM tb_user u
    JOIN tb_role r ON u.role_id = r.id
    WHERE u.id = 554;  -- ?? REPLACE WITH YOUR USER ID
    
    RAISE NOTICE 'User role_id: %, role_name: %', v_user_role_id, v_role_name;
    
    -- Check if workflow exists
    IF NOT EXISTS (
        SELECT 1 FROM tb_workflow 
        WHERE role_id = v_user_role_id 
          AND (module_name = 'SIMPER' OR module_id = 'SP')
    ) THEN
        RAISE NOTICE '? No workflow found for role_id: %', v_user_role_id;
        RAISE NOTICE '?? Run INSERT statement to add workflow for this role';
    ELSE
        RAISE NOTICE '? Workflow exists for role_id: %', v_user_role_id;
    END IF;
END $$;

-- INSERT WORKFLOW for user's role (if missing)
-- ?? Update values based on diagnostic results above

INSERT INTO public.tb_workflow (
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    workflow_type,
    is_need_approval,
    is_by_department,
    company_id,
    created_at
)
SELECT 
    r.role_name,           -- Use role name as workflow name
    u.role_id,             -- User's role_id
    1,                     -- Level 1 (first approver)
    'SP',
    'SIMPER',
    'SEQUENCE',
    true,
    true,
    NULL,                  -- NULL = global workflow
    NOW()
FROM tb_user u
JOIN tb_role r ON u.role_id = r.id
WHERE u.id = 554          -- ?? REPLACE WITH YOUR USER ID
  AND NOT EXISTS (
      SELECT 1 FROM tb_workflow w
      WHERE w.role_id = u.role_id 
        AND (w.module_name = 'SIMPER' OR w.module_id = 'SP')
  );

-- ========================================
-- VERIFY AFTER FIX
-- ========================================

-- Verify workflow created
SELECT 
    w.id,
    w.workflow_name,
    w.role_id,
    r.role_name,
    w.step_level,
    w.module_name,
    w.company_id
FROM tb_workflow w
JOIN tb_role r ON w.role_id = r.id
WHERE (w.module_name = 'SIMPER' OR w.module_id = 'SP')
  AND w.role_id IN (
      SELECT role_id FROM tb_user WHERE id = 554  -- ?? YOUR USER ID
  );

-- Final check: User ? Role ? Workflow mapping
SELECT 
    u.id as user_id,
    u.employee_id,
    u.fullname,
    u.role_id,
    r.role_name,
    w.id as workflow_id,
    w.workflow_name,
    w.step_level,
    CASE 
        WHEN w.id IS NOT NULL THEN '? READY'
        ELSE '? NO WORKFLOW'
    END as status
FROM tb_user u
JOIN tb_role r ON u.role_id = r.id
LEFT JOIN tb_workflow w ON w.role_id = u.role_id 
    AND (w.module_name = 'SIMPER' OR w.module_id = 'SP')
WHERE u.id = 554  -- ?? YOUR USER ID
ORDER BY w.step_level;

-- ========================================
-- SUMMARY REPORT
-- ========================================

-- Show complete user access structure
SELECT 
    '1. USER INFO' as section,
    u.id::TEXT as user_id,
    u.employee_id as nik,
    u.fullname,
    u.role_id::TEXT,
    r.role_name,
    u.company_id::TEXT,
    u.company_name,
    u.department_id::TEXT,
    u.department
FROM tb_user u
JOIN tb_role r ON u.role_id = r.id
WHERE u.id = 554  -- ?? YOUR USER ID

UNION ALL

SELECT 
    '2. USER ACCESS' as section,
    ua.id::TEXT,
    NULL,
    NULL,
    NULL,
    'Company: ' || c.company_name,
    ua.company_id::TEXT,
    'Department: ' || COALESCE(d.department_name, 'NULL'),
    ua.department_id::TEXT,
    NULL
FROM tb_user_access ua
LEFT JOIN tb_company c ON ua.company_id = c.id
LEFT JOIN tb_department d ON ua.department_id = d.id
WHERE ua.user_id = 554  -- ?? YOUR USER ID

UNION ALL

SELECT 
    '3. WORKFLOW' as section,
    w.id::TEXT,
    NULL,
    w.workflow_name,
    w.role_id::TEXT,
    r.role_name,
    w.step_level::TEXT,
    w.module_name,
    w.company_id::TEXT,
    NULL
FROM tb_workflow w
JOIN tb_role r ON w.role_id = r.id
WHERE (w.module_name = 'SIMPER' OR w.module_id = 'SP')
  AND w.role_id = (SELECT role_id FROM tb_user WHERE id = 554)  -- ?? YOUR USER ID

ORDER BY section, user_id;
