# ========================================
# PostgreSQL Database Structure Check
# Run this in PowerShell (if psql is installed)
# ========================================

# Configuration - UPDATE THESE VALUES!
$PG_HOST = "localhost"
$PG_PORT = "5432"
$PG_DATABASE = "your_database_name"  # UPDATE THIS!
$PG_USER = "postgres"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "PostgreSQL Database Structure Check" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if psql is installed
$psqlPath = Get-Command psql -ErrorAction SilentlyContinue
if (-not $psqlPath) {
    Write-Host "ERROR: psql command not found!" -ForegroundColor Red
    Write-Host "Please install PostgreSQL or add psql to your PATH" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Alternative: Use the SQL file created in the workspace" -ForegroundColor Green
    Write-Host "File: Database_Structure_Check.sql" -ForegroundColor Green
    Write-Host "Run it in pgAdmin Query Tool" -ForegroundColor Green
    exit 1
}

Write-Host "Found psql at: $($psqlPath.Source)" -ForegroundColor Green
Write-Host ""

# Check Workflow table
Write-Host "Checking SIMPER Workflows..." -ForegroundColor Yellow
$query = @"
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    company_id,
    company_name
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY step_level;
"@

psql -h $PG_HOST -p $PG_PORT -U $PG_USER -d $PG_DATABASE -c $query

Write-Host ""
Write-Host "Checking if ADMIN TRAINING role exists..." -ForegroundColor Yellow
$query2 = @"
SELECT id, role_name FROM public.roles WHERE role_name ILIKE '%training%';
"@

psql -h $PG_HOST -p $PG_PORT -U $PG_USER -d $PG_DATABASE -c $query2

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Check Complete!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
