-- ========================================
-- DATABASE STRUCTURE CHECK SCRIPT
-- Run this in pgAdmin Query Tool
-- ========================================

-- 1. CHECK ALL TABLES IN DATABASE
SELECT 
    schemaname,
    tablename,
    tableowner
FROM pg_tables
WHERE schemaname = 'public'
ORDER BY tablename;

-- 2. CHECK WORKFLOW TABLE STRUCTURE
SELECT 
    column_name,
    data_type,
    character_maximum_length,
    is_nullable,
    column_default
FROM information_schema.columns
WHERE table_schema = 'public' 
  AND table_name = 'workflow'
ORDER BY ordinal_position;

-- 3. CHECK CURRENT WORKFLOW DATA
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    company_id,
    company_name,
    is_by_department,
    is_contractor,
    is_approve_ic
FROM public.workflow
WHERE module_id IN ('10', 'SP', '40', '20')
ORDER BY module_id, company_id NULLS FIRST, step_level;

-- 4. CHECK ROLES TABLE
SELECT 
    id,
    role_name,
    description
FROM public.roles
ORDER BY id;

-- 5. CHECK IF ADMIN TRAINING ROLE EXISTS
SELECT 
    id,
    role_name,
    description,
    created_at
FROM public.roles
WHERE role_name ILIKE '%training%';

-- 6. CHECK SIMPER WORKFLOW SPECIFICALLY
SELECT 
    w.id,
    w.workflow_name,
    w.role_id,
    r.role_name,
    w.step_level,
    w.module_id,
    w.company_id,
    w.company_name,
    w.is_by_department,
    w.is_contractor
FROM public.workflow w
LEFT JOIN public.roles r ON w.role_id = r.id
WHERE w.module_id = 'SP'
ORDER BY w.step_level;

-- 7. CHECK IF THERE ARE ANY SIMPER SUBMISSIONS
SELECT 
    COUNT(*) as total_simper,
    COUNT(CASE WHEN status = 'DRAFT' THEN 1 END) as draft_count,
    COUNT(CASE WHEN status = 'WAITING' THEN 1 END) as waiting_count,
    COUNT(CASE WHEN status = 'APPROVED' THEN 1 END) as approved_count
FROM public.tb_simper;

-- 8. CHECK REQUEST APPROVAL TABLE FOR SIMPER
SELECT 
    COUNT(*) as total_approvals,
    COUNT(CASE WHEN module = 'SIMPER' THEN 1 END) as simper_approvals
FROM public.tb_request_approval;

-- 9. CHECK USER ROLES
SELECT 
    ur.id,
    ur.user_id,
    ur.role_id,
    r.role_name,
    u.full_name,
    u.employee_id
FROM public.tb_user_roles ur
LEFT JOIN public.roles r ON ur.role_id = r.id
LEFT JOIN public.users u ON ur.user_id = u.id
WHERE r.role_name ILIKE '%admin%' OR r.role_name ILIKE '%training%'
ORDER BY ur.user_id, ur.role_id;

-- 10. CHECK COMPANY TABLE
SELECT 
    id,
    company_name,
    company_code
FROM public.company
ORDER BY id;

-- ========================================
-- EXPECTED ISSUES TO LOOK FOR:
-- ========================================
-- 1. Workflow with module_id='SP' should have company_id=NULL after fix
-- 2. Role 'ADMIN TRAINING' should exist (or will be created)
-- 3. Workflow level 3 should use different role_id than level 1
-- 4. No SIMPER submissions should fail after workflow fix
