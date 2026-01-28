-- ========================================
-- DIAGNOSTIC: Check User's Role vs Workflow
-- ========================================

-- 1. Check current user's role (replace NIK)
SELECT 
    u.id as user_id,
    u.employee_id as nik,
    u.full_name,
    u.role_id,
    r.role_name,
    u.company_id,
    c.company_name
FROM public.users u
LEFT JOIN public.role r ON u.role_id = r.id
LEFT JOIN public.company c ON u.company_id = c.id
WHERE u.employee_id = '24051940986';  -- ?? REPLACE WITH YOUR NIK

-- 2. Check if user has UserRole (multiple roles)
SELECT 
    ur.user_id,
    ur.role_id,
    r.role_name,
    u.employee_id,
    u.full_name
FROM public.user_role ur
JOIN public.role r ON ur.role_id = r.id
JOIN public.users u ON ur.user_id = u.id
WHERE u.employee_id = '24051940986';  -- ?? REPLACE WITH YOUR NIK

-- 3. Check existing SIMPER workflows
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name
FROM public.workflow
WHERE module_name = 'SIMPER'
ORDER BY step_level;

-- 4. Check if workflow exists for user's role
SELECT 
    w.id as workflow_id,
    w.workflow_name,
    w.role_id,
    r.role_name,
    w.step_level,
    w.module_name
FROM public.workflow w
JOIN public.role r ON w.role_id = r.id
WHERE w.module_name = 'SIMPER'
  AND w.role_id IN (
      -- Get user's role from users table
      SELECT role_id FROM public.users WHERE employee_id = '24051940986'
      UNION
      -- Get user's roles from user_role table
      SELECT ur.role_id 
      FROM public.user_role ur 
      JOIN public.users u ON ur.user_id = u.id
      WHERE u.employee_id = '24051940986'
  );

-- ========================================
-- FIX OPTIONS
-- ========================================

-- OPTION 1: If user role_id is NOT in workflow (e.g., role_id = 2, 3, 4)
-- Add new workflow for that role

-- Example: If user has role_id = 2 (ADMIN HSE)
INSERT INTO public.workflow (
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    workflow_type,
    is_need_approval,
    is_by_department,
    created_at
)
VALUES (
    'ADMIN HSE',           -- Workflow name
    2,                     -- ?? REPLACE with user's role_id
    1,                     -- Level 1 (first approver)
    'SP',
    'SIMPER',
    'SEQUENCE',
    true,
    true,
    NOW()
);

-- OPTION 2: Update user's role to match existing workflow
-- If user should use ADMIN DEPARTMENT workflow (role_id = 1)

UPDATE public.users
SET role_id = 1  -- ADMIN DEPARTMENT
WHERE employee_id = '24051940986';  -- ?? REPLACE WITH YOUR NIK

-- OPTION 3: Add user to user_role table for multiple roles
-- If user should have ADMIN DEPARTMENT role

INSERT INTO public.user_role (user_id, role_id)
SELECT u.id, 1  -- role_id = 1 (ADMIN DEPARTMENT)
FROM public.users u
WHERE u.employee_id = '24051940986'  -- ?? REPLACE WITH YOUR NIK
  AND NOT EXISTS (
      SELECT 1 FROM public.user_role ur 
      WHERE ur.user_id = u.id AND ur.role_id = 1
  );

-- ========================================
-- VERIFY FIX
-- ========================================

-- After applying fix, verify workflow can be found
SELECT 
    u.employee_id,
    u.full_name,
    u.role_id as user_role_id,
    r.role_name as user_role_name,
    w.id as workflow_id,
    w.workflow_name,
    w.step_level
FROM public.users u
JOIN public.role r ON u.role_id = r.id
LEFT JOIN public.workflow w ON w.role_id = u.role_id AND w.module_name = 'SIMPER'
WHERE u.employee_id = '24051940986'  -- ?? REPLACE WITH YOUR NIK
ORDER BY w.step_level;

-- Should return workflow_id = 64, 65, or 66 depending on user's role
