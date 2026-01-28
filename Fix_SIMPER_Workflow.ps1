# ========================================
# CHECK & FIX SIMPER WORKFLOW
# ========================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "CHECKING SIMPER WORKFLOW IN DATABASE" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

# Database connection string
$server = "localhost"
$port = "5432"
$database = "indexsafe"  # Replace with your database name
$username = "postgres"   # Replace with your username
$env:PGPASSWORD = "root" # Replace with your password

Write-Host "Connecting to: $database on $server" -ForegroundColor Yellow
Write-Host ""

# Function to execute SQL and display results
function Execute-SQL {
    param(
        [string]$Query,
        [string]$Description
    )
    
    Write-Host ">>> $Description" -ForegroundColor Green
    
    try {
        $result = & psql -h $server -p $port -U $username -d $database -c $Query 2>&1
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host $result -ForegroundColor White
            Write-Host ""
            return $true
        } else {
            Write-Host "ERROR: $result" -ForegroundColor Red
            Write-Host ""
            return $false
        }
    }
    catch {
        Write-Host "ERROR: $_" -ForegroundColor Red
        Write-Host ""
        return $false
    }
}

# ========================================
# STEP 1: Check existing SIMPER workflows
# ========================================

$query1 = @"
SELECT 
    id,
    workflow_name,
    module_id,
    role_id,
    level,
    company_id
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY level;
"@

Execute-SQL -Query $query1 -Description "STEP 1: Checking existing SIMPER workflows"

# ========================================
# STEP 2: Check all roles
# ========================================

$query2 = @"
SELECT id, role_name 
FROM public.role 
WHERE id IN (1, 2, 3)
ORDER BY id;
"@

Execute-SQL -Query $query2 -Description "STEP 2: Checking available roles"

# ========================================
# STEP 3: Fix - Insert missing workflows
# ========================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "FIXING: INSERTING MISSING WORKFLOWS" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

$fixQuery = @"
DO `$`$
BEGIN
    -- Role 1: ADMIN DEPARTMENT
    IF NOT EXISTS (SELECT 1 FROM public.workflow WHERE role_id = 1 AND module_id = 'SP') THEN
        INSERT INTO public.workflow (
            workflow_name, module_id, module_name, role_id, company_id, level, 
            is_by_department, is_approve_ic, created_at
        ) VALUES (
            'ADMIN DEPARTMENT', 'SP', 'SIMPER', 1, NULL, 1, false, false, NOW()
        );
        RAISE NOTICE 'Created workflow for ADMIN DEPARTMENT (Role 1)';
    ELSE
        RAISE NOTICE 'Workflow for Role 1 already exists';
    END IF;
    
    -- Role 2: ADMIN HSE
    IF NOT EXISTS (SELECT 1 FROM public.workflow WHERE role_id = 2 AND module_id = 'SP') THEN
        INSERT INTO public.workflow (
            workflow_name, module_id, module_name, role_id, company_id, level, 
            is_by_department, is_approve_ic, created_at
        ) VALUES (
            'ADMIN HSE', 'SP', 'SIMPER', 2, NULL, 2, false, false, NOW()
        );
        RAISE NOTICE 'Created workflow for ADMIN HSE (Role 2)';
    END IF;
    
    -- Role 3: KADEPT HSE
    IF NOT EXISTS (SELECT 1 FROM public.workflow WHERE role_id = 3 AND module_id = 'SP') THEN
        INSERT INTO public.workflow (
            workflow_name, module_id, module_name, role_id, company_id, level, 
            is_by_department, is_approve_ic, created_at
        ) VALUES (
            'KADEPT HSE', 'SP', 'SIMPER', 3, NULL, 3, false, false, NOW()
        );
        RAISE NOTICE 'Created workflow for KADEPT HSE (Role 3)';
    END IF;
END `$`$;
"@

$success = Execute-SQL -Query $fixQuery -Description "Inserting missing SIMPER workflows"

if ($success) {
    Write-Host "? Workflows created successfully!" -ForegroundColor Green
} else {
    Write-Host "? Failed to create workflows. Please check errors above." -ForegroundColor Red
}

Write-Host ""

# ========================================
# STEP 4: Verify - Check workflows again
# ========================================

$verifyQuery = @"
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
"@

Execute-SQL -Query $verifyQuery -Description "STEP 4: Verifying workflows after fix"

# ========================================
# SUMMARY
# ========================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "SUMMARY" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

Write-Host "1. Check the output above" -ForegroundColor Yellow
Write-Host "2. Verify that workflow with role_id = 1 exists" -ForegroundColor Yellow
Write-Host "3. If successful, restart your application:" -ForegroundColor Yellow
Write-Host "   - Press Ctrl+Shift+F5 in Visual Studio" -ForegroundColor White
Write-Host "4. Test SIMPER submission again" -ForegroundColor Yellow
Write-Host ""

# Cleanup
$env:PGPASSWORD = ""

Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
