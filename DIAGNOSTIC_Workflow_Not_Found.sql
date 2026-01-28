-- ========================================
-- DIAGNOSTIC: Check Why Workflow Not Found
-- Run this in pgAdmin to debug the issue
-- ========================================

-- 1. CHECK WHAT MODULE.SIMPER VALUE IS
-- This should return 'SP'
SELECT 'SP' as expected_module_id;

-- 2. CHECK WORKFLOW TABLE FOR SIMPER
SELECT 
    id,
    workflow_name,
    module_id,
    company_id,
    company_name,
    role_id,
    step_level,
    is_by_department
FROM public.workflow
WHERE module_id = 'SP';

-- 3. CHECK IF WORKFLOW EXISTS WITH NULL company_id
SELECT 
    COUNT(*) as workflow_count,
    COUNT(CASE WHEN company_id IS NULL THEN 1 END) as global_workflows,
    COUNT(CASE WHEN company_id IS NOT NULL THEN 1 END) as company_specific
FROM public.workflow
WHERE module_id = 'SP';

-- 4. TEST THE EXACT QUERY THAT CODE USES
-- Replace @companyId with your actual company_id (e.g., 1)
DO $$
DECLARE
    test_company_id INTEGER := 1; -- CHANGE THIS TO YOUR COMPANY ID
    workflow_found RECORD;
BEGIN
    RAISE NOTICE 'Testing workflow query with company_id: %', test_company_id;
    
    -- This mimics the exact query in the code
    SELECT *
    INTO workflow_found
    FROM public.workflow
    WHERE module_id = 'SP' 
      AND (company_id = test_company_id OR company_id IS NULL)
    ORDER BY 
        CASE WHEN company_id IS NOT NULL THEN 0 ELSE 1 END,
        step_level
    LIMIT 1;
    
    IF workflow_found.id IS NOT NULL THEN
        RAISE NOTICE 'SUCCESS: Workflow found!';
        RAISE NOTICE '  ID: %, Name: %, Level: %, Company: %', 
            workflow_found.id, 
            workflow_found.workflow_name,
            workflow_found.step_level,
            workflow_found.company_id;
    ELSE
        RAISE WARNING 'FAILED: No workflow found!';
        RAISE WARNING 'This means the SQL fix was not applied correctly';
    END IF;
END $$;

-- 5. CHECK MODULE TABLE/CONSTANT
-- Make sure Module.SIMPER constant value matches database
SELECT 
    'Expected module_id' as description,
    'SP' as value
UNION ALL
SELECT 
    'Actual workflows in database',
    DISTINCT module_id
FROM public.workflow
WHERE module_id LIKE '%S%' OR module_id LIKE '%P%';

-- 6. IF WORKFLOW STILL HAS company_id=3, RUN THIS FIX AGAIN:
/*
UPDATE public.workflow 
SET company_id = NULL, 
    company_name = NULL,
    is_contractor = NULL
WHERE module_id = 'SP';
*/

-- 7. VERIFY AFTER FIX
SELECT 
    'After fix verification' as checkpoint,
    id,
    workflow_name,
    module_id,
    company_id,
    CASE 
        WHEN company_id IS NULL THEN '? CORRECT (Global)'
        ELSE '? WRONG (Should be NULL)'
    END as status
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY step_level;
