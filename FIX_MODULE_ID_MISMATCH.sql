-- ========================================
-- CRITICAL CHECK: Module ID Mismatch
-- ========================================

-- Check what module_id is actually used in your database
SELECT DISTINCT module_id, module_name 
FROM workflow 
WHERE module_name LIKE '%SIMPER%'
ORDER BY module_id;

-- Check your exact workflow data
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name
FROM workflow
WHERE id IN (64, 65, 66);

-- ========================================
-- EXPECTED vs ACTUAL
-- ========================================

-- Code expects: module_id = 'SP'
-- Database has: module_id = ??? (we need to check!)

-- ========================================
-- FIX: Update module_id to match code
-- ========================================

-- Update workflows 64, 65, 66 to use 'SP' as module_id
UPDATE workflow
SET module_id = 'SP'
WHERE id IN (64, 65, 66)
  AND module_name = 'SIMPER';

-- ========================================
-- VERIFY AFTER UPDATE
-- ========================================

SELECT 
    id,
    workflow_name,
    role_id,
    module_id,
    module_name,
    CASE 
        WHEN module_id = 'SP' THEN '? CORRECT'
        ELSE '? WRONG - Should be SP'
    END as status
FROM workflow
WHERE id IN (64, 65, 66);

-- ========================================
-- FINAL CHECK: Match with role
-- ========================================

-- This should now return 3 rows
SELECT 
    id,
    workflow_name,
    role_id,
    module_id,
    module_name
FROM workflow
WHERE module_id = 'SP'
ORDER BY step_level;

-- Expected result:
-- 64 | ADMIN DEPARTMENT  | 1  | SP | SIMPER
-- 65 | MANAGER DEPT      | 5  | SP | SIMPER
-- 66 | ADMIN TRAINING    | 16 | SP | SIMPER
