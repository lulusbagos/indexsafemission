-- ========================================
-- CHECK SIMPER WORKFLOW DIAGNOSTIC
-- ========================================

-- 1. Check all SIMPER workflows
SELECT 
    id,
    workflow_name,
    module_id,
    module_name,
    role_id,
    company_id,
    level,
    is_by_department
FROM public.workflow
WHERE module_id = 'SP' OR module_name LIKE '%SIMPER%'
ORDER BY level;

-- 2. Check all roles
SELECT id, role_name, description
FROM public.role
ORDER BY id;

-- 3. Check user roles (for current user)
SELECT 
    ur.user_id,
    ur.role_id,
    r.role_name,
    u.employee_id,
    u.full_name
FROM public.user_role ur
JOIN public.role r ON ur.role_id = r.id
JOIN public.users u ON ur.user_id = u.id
WHERE u.employee_id = '24051940986'  -- Replace with your NIK
ORDER BY ur.role_id;

-- 4. Check workflow-role mapping for SIMPER
SELECT 
    w.id as workflow_id,
    w.workflow_name,
    w.module_id,
    w.role_id,
    r.role_name,
    w.level
FROM public.workflow w
LEFT JOIN public.role r ON w.role_id = r.id
WHERE w.module_id = 'SP'
ORDER BY w.level;

-- ========================================
-- FIX: INSERT SIMPER WORKFLOW IF MISSING
-- ========================================

-- Check if workflow exists for role 1 (ADMIN DEPARTMENT) and SIMPER
DO $$
BEGIN
    -- If no workflow exists for Role 1 + SIMPER, insert it
    IF NOT EXISTS (
        SELECT 1 FROM public.workflow 
        WHERE role_id = 1 AND module_id = 'SP'
    ) THEN
        INSERT INTO public.workflow (
            workflow_name,
            module_id,
            module_name,
            role_id,
            company_id,
            level,
            is_by_department,
            is_approve_ic,
            created_at
        )
        VALUES (
            'ADMIN DEPARTMENT',
            'SP',
            'SIMPER',
            1,  -- Role ID untuk ADMIN DEPARTMENT
            NULL,  -- Company ID null = global
            1,  -- Level 1
            false,
            false,
            NOW()
        );
        
        RAISE NOTICE 'Workflow SIMPER untuk ADMIN DEPARTMENT (Role 1) berhasil dibuat';
    ELSE
        RAISE NOTICE 'Workflow SIMPER untuk Role 1 sudah ada';
    END IF;
    
    -- Check for other common roles
    -- Role 2: ADMIN HSE
    IF NOT EXISTS (
        SELECT 1 FROM public.workflow 
        WHERE role_id = 2 AND module_id = 'SP'
    ) THEN
        INSERT INTO public.workflow (
            workflow_name,
            module_id,
            module_name,
            role_id,
            company_id,
            level,
            is_by_department,
            is_approve_ic,
            created_at
        )
        VALUES (
            'ADMIN HSE',
            'SP',
            'SIMPER',
            2,
            NULL,
            2,
            false,
            false,
            NOW()
        );
        
        RAISE NOTICE 'Workflow SIMPER untuk ADMIN HSE (Role 2) berhasil dibuat';
    END IF;
    
    -- Role 3: KADEPT HSE
    IF NOT EXISTS (
        SELECT 1 FROM public.workflow 
        WHERE role_id = 3 AND module_id = 'SP'
    ) THEN
        INSERT INTO public.workflow (
            workflow_name,
            module_id,
            module_name,
            role_id,
            company_id,
            level,
            is_by_department,
            is_approve_ic,
            created_at
        )
        VALUES (
            'KADEPT HSE',
            'SP',
            'SIMPER',
            3,
            NULL,
            3,
            false,
            false,
            NOW()
        );
        
        RAISE NOTICE 'Workflow SIMPER untuk KADEPT HSE (Role 3) berhasil dibuat';
    END IF;
END $$;

-- ========================================
-- VERIFY: Check workflows after insert
-- ========================================

SELECT 
    w.id,
    w.workflow_name,
    w.module_id,
    w.role_id,
    r.role_name,
    w.level,
    w.company_id
FROM public.workflow w
LEFT JOIN public.role r ON w.role_id = r.id
WHERE w.module_id = 'SP'
ORDER BY w.level;

-- ========================================
-- ALTERNATIVE FIX: Update existing workflow
-- ========================================

-- If workflow exists but role_id is NULL, update it
UPDATE public.workflow
SET role_id = 1  -- ADMIN DEPARTMENT
WHERE module_id = 'SP' 
  AND level = 1 
  AND role_id IS NULL;

-- Verify update
SELECT 
    id,
    workflow_name,
    module_id,
    role_id,
    level
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY level;
