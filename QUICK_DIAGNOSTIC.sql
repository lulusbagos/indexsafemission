-- ========================================
-- QUICK DIAGNOSTIC: User ? Workflow Match
-- ========================================

-- STEP 1: Check your user's role
SELECT 
    id,
    employee_id,
    fullname,
    role_id,
    'This is your role ID' as info
FROM tb_user
WHERE employee_id = '24051940986';  -- ?? GANTI NIK ANDA
-- Expected: role_id should be 1, 5, or 16

-- STEP 2: Check workflows for your role
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_name,
    'This is the workflow for your role' as info
FROM workflow
WHERE role_id = (SELECT role_id FROM tb_user WHERE employee_id = '24051940986')  -- ?? GANTI NIK
  AND module_id = 'SP';
-- Expected: Should return 1 row (workflow id 64, 65, or 66)

-- STEP 3: Check the match
SELECT 
    u.employee_id,
    u.fullname,
    u.role_id as user_role,
    w.id as workflow_id,
    w.workflow_name,
    CASE 
        WHEN w.id IS NOT NULL THEN '? MATCH - You can use SIMPER!'
        ELSE '? NO MATCH - Need to fix (see below)'
    END as result
FROM tb_user u
LEFT JOIN workflow w ON w.role_id = u.role_id AND w.module_id = 'SP'
WHERE u.employee_id = '24051940986';  -- ?? GANTI NIK ANDA

-- ========================================
-- INTERPRETATION
-- ========================================

-- Result ? MATCH: 
--   ? Your user role has a workflow
--   ? Just restart app and test
--   ? Ctrl+Shift+F5

-- Result ? NO MATCH:
--   ? Your user role does NOT have a workflow
--   ? Choose fix below:

-- ========================================
-- FIX OPTION 1: Add workflow for your role
-- ========================================

-- Find your role_id from Step 1, then:
INSERT INTO workflow (
    workflow_name, 
    role_id,              -- ?? YOUR role_id from Step 1
    step_level, 
    module_id, 
    module_name,
    workflow_type, 
    is_need_approval, 
    is_by_department, 
    created_at
)
SELECT 
    r.role_name,          -- Use role name as workflow name
    u.role_id,            -- Your role_id
    1,                    -- Level 1
    'SP', 
    'SIMPER', 
    'SEQUENCE', 
    true, 
    true, 
    NOW()
FROM tb_user u
JOIN tb_role r ON u.role_id = r.id
WHERE u.employee_id = '24051940986'  -- ?? GANTI NIK
  AND NOT EXISTS (
      SELECT 1 FROM workflow w 
      WHERE w.role_id = u.role_id AND w.module_id = 'SP'
  );

-- ========================================
-- FIX OPTION 2: Change user to existing role
-- ========================================

-- Change user to ADMIN DEPARTMENT (role_id=1)
-- UPDATE tb_user
-- SET role_id = 1
-- WHERE employee_id = '24051940986';  -- ?? GANTI NIK

-- ========================================
-- VERIFY AFTER FIX
-- ========================================

-- Run Step 3 again - should now show ? MATCH
