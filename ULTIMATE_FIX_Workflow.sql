-- ========================================
-- ULTIMATE FIX: SIMPER Workflow Debug
-- ========================================

-- STEP 1: Check EXACT workflow data
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    company_id,
    is_need_approval,
    is_by_department
FROM workflow
WHERE role_id = 1  -- User's role
ORDER BY id;

-- STEP 2: Check SIMPER workflows specifically
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    company_id
FROM workflow
WHERE module_name ILIKE '%SIMPER%' OR module_id = 'SP'
ORDER BY step_level;

-- STEP 3: Check if workflow exists with exact conditions
SELECT 
    id,
    workflow_name,
    role_id,
    module_id,
    module_name,
    step_level
FROM workflow
WHERE role_id = 1
  AND (module_id = 'SP' OR module_name = 'SIMPER')
ORDER BY step_level;

-- ========================================
-- DIAGNOSTIC: Check User Role vs Workflow
-- ========================================

-- Check current user's role
SELECT 
    id,
    employee_id,
    fullname,
    role_id,
    company_id,
    department_id
FROM tb_user
WHERE employee_id = '24051940986';  -- ?? REPLACE WITH YOUR NIK

-- Check if user's role has SIMPER workflow
SELECT 
    u.employee_id,
    u.fullname,
    u.role_id as user_role_id,
    w.id as workflow_id,
    w.workflow_name,
    w.step_level
FROM tb_user u
LEFT JOIN workflow w ON w.role_id = u.role_id AND w.module_id = 'SP'
WHERE u.employee_id = '24051940986';  -- ?? REPLACE WITH YOUR NIK

-- ========================================
-- VERIFY: Your Current Workflows
-- ========================================

-- You already have these workflows (from your data):
-- id=64, role_id=1, ADMIN DEPARTMENT, Level 1
-- id=65, role_id=5, MANAGER DEPARTMENT, Level 2  
-- id=66, role_id=16, ADMIN TRAINING, Level 3

SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    CASE 
        WHEN role_id = 1 THEN '? For ADMIN DEPARTMENT (role 1)'
        WHEN role_id = 5 THEN '? For MANAGER DEPARTMENT (role 5)'
        WHEN role_id = 16 THEN '? For ADMIN TRAINING (role 16)'
        ELSE '?? For other role'
    END as status
FROM workflow
WHERE module_id = 'SP' OR module_name = 'SIMPER'
ORDER BY step_level;

-- ========================================
-- FIX: Add workflow for OTHER roles if needed
-- ========================================

-- Example: If user has role_id = 2 (ADMIN HSE)
-- INSERT INTO workflow (
--     workflow_name, role_id, step_level, module_id, module_name,
--     workflow_type, is_need_approval, is_by_department, 
--     is_approve_ic, created_at
-- )
-- VALUES (
--     'ADMIN HSE', 2, 1, 'SP', 'SIMPER', 
--     'SEQUENCE', true, true, false, NOW()
-- );

-- ========================================
-- ALTERNATIVE: Update user role
-- ========================================

-- If user should use ADMIN DEPARTMENT workflow (role_id=1)
-- UPDATE tb_user
-- SET role_id = 1
-- WHERE employee_id = '24051940986';  -- ?? REPLACE WITH YOUR NIK

-- ========================================
-- FINAL VERIFICATION
-- ========================================

-- This should show your user with matching workflow
SELECT 
    u.id as user_id,
    u.employee_id,
    u.fullname,
    u.role_id,
    w.id as workflow_id,
    w.workflow_name,
    w.step_level,
    CASE 
        WHEN w.id IS NOT NULL THEN '? WORKFLOW MATCHED - READY TO USE'
        ELSE '? NO WORKFLOW - NEED TO FIX'
    END as status
FROM tb_user u
LEFT JOIN workflow w ON w.role_id = u.role_id 
    AND (w.module_id = 'SP' OR w.module_name = 'SIMPER')
WHERE u.employee_id = '24051940986'  -- ?? REPLACE WITH YOUR NIK
ORDER BY w.step_level;

-- ========================================
-- EXPECTED OUTPUT
-- ========================================

-- If user has role_id = 1, 5, or 16: ? Should return workflow
-- If user has other role_id: ? NULL workflow - need to add workflow OR change user role

-- After fix, you should see:
-- user_id=XXX, employee_id='24051940986', role_id=1, 
-- workflow_id=64, workflow_name='ADMIN DEPARTMENT', 
-- status='? WORKFLOW MATCHED - READY TO USE'
