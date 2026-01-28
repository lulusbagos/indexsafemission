# ========================================
# PostgreSQL Database Structure Check
# Database: Bima on 172.16.1.96:5432
# ========================================

$PG_HOST = "172.16.1.96"
$PG_PORT = "5432"
$PG_DATABASE = "Bima"
$PG_USER = "postgres"
$PG_PASSWORD = "index.123"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Checking Database: $PG_DATABASE" -ForegroundColor Cyan
Write-Host "Host: $PG_HOST`:$PG_PORT" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Set PGPASSWORD environment variable to avoid password prompt
$env:PGPASSWORD = $PG_PASSWORD

# Function to run psql query
function Run-PsqlQuery {
    param (
        [string]$Query,
        [string]$Description
    )
    
    Write-Host "$Description" -ForegroundColor Yellow
    Write-Host "----------------------------------------" -ForegroundColor DarkGray
    
    $result = psql -h $PG_HOST -p $PG_PORT -U $PG_USER -d $PG_DATABASE -t -A -F"," -c $Query 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host $result -ForegroundColor Green
    } else {
        Write-Host "ERROR: $result" -ForegroundColor Red
    }
    Write-Host ""
}

# Check if psql is available
$psqlPath = Get-Command psql -ErrorAction SilentlyContinue
if (-not $psqlPath) {
    Write-Host "ERROR: psql command not found!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please use one of these alternatives:" -ForegroundColor Yellow
    Write-Host "1. Install PostgreSQL client tools" -ForegroundColor White
    Write-Host "2. Use pgAdmin and run: Database_Structure_Check.sql" -ForegroundColor White
    Write-Host "3. Run the SQL fix script directly in pgAdmin" -ForegroundColor White
    Write-Host ""
    
    # Clear password from environment
    Remove-Item Env:PGPASSWORD -ErrorAction SilentlyContinue
    exit 1
}

Write-Host "? psql found at: $($psqlPath.Source)" -ForegroundColor Green
Write-Host ""

# 1. Check SIMPER Workflows
Run-PsqlQuery -Query "SELECT id, workflow_name, role_id, step_level, module_id, company_id, company_name FROM public.workflow WHERE module_id = 'SP' ORDER BY step_level;" -Description "1. SIMPER Workflows (module_id='SP')"

# 2. Check if ADMIN TRAINING role exists
Run-PsqlQuery -Query "SELECT id, role_name, description FROM public.roles WHERE role_name ILIKE '%training%';" -Description "2. ADMIN TRAINING Role"

# 3. Check all roles
Run-PsqlQuery -Query "SELECT id, role_name FROM public.roles ORDER BY id LIMIT 20;" -Description "3. All Roles (first 20)"

# 4. Check SIMPER submissions count
Run-PsqlQuery -Query "SELECT COUNT(*) as total, COUNT(CASE WHEN status='DRAFT' THEN 1 END) as draft, COUNT(CASE WHEN status='WAITING' THEN 1 END) as waiting FROM public.tb_simper;" -Description "4. SIMPER Submissions Count"

# 5. Check workflow for all modules
Run-PsqlQuery -Query "SELECT module_id, COUNT(*) as workflow_count, COUNT(CASE WHEN company_id IS NULL THEN 1 END) as global_workflows FROM public.workflow GROUP BY module_id ORDER BY module_id;" -Description "5. Workflow Summary by Module"

# 6. Check if there are conflicting role assignments in SIMPER workflow
Run-PsqlQuery -Query "SELECT role_id, COUNT(*) as times_used, string_agg(workflow_name || ' (L' || step_level::text || ')', ', ') as workflows FROM public.workflow WHERE module_id = 'SP' GROUP BY role_id HAVING COUNT(*) > 1;" -Description "6. Duplicate Role IDs in SIMPER Workflow"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Check Complete!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Review the output above" -ForegroundColor White
Write-Host "2. If SIMPER workflows have company_id=3, run the fix SQL" -ForegroundColor White
Write-Host "3. If ADMIN TRAINING role doesn't exist, it will be created by fix SQL" -ForegroundColor White
Write-Host "4. Run: QUICK_FIX_WORKFLOW.sql in pgAdmin" -ForegroundColor Green
Write-Host ""

# Clear password from environment
Remove-Item Env:PGPASSWORD -ErrorAction SilentlyContinue
