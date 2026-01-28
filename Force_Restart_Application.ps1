# ========================================
# FORCE APPLICATION RESTART
# Run this PowerShell script to ensure clean restart
# ========================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Force Application Restart & Rebuild" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$workspaceRoot = "D:\4. PROJECT\2. Web\indexsafe-2.0-new"

# Check if in correct directory
if (-not (Test-Path $workspaceRoot)) {
    Write-Host "ERROR: Workspace not found at $workspaceRoot" -ForegroundColor Red
    exit 1
}

Set-Location $workspaceRoot

Write-Host "1. Killing any running dotnet processes..." -ForegroundColor Yellow
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Stop-Process -Force
Get-Process -Name "ApiMyMine" -ErrorAction SilentlyContinue | Stop-Process -Force
Get-Process -Name "MyMine" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 2
Write-Host "   ? Processes killed" -ForegroundColor Green
Write-Host ""

Write-Host "2. Cleaning bin and obj folders..." -ForegroundColor Yellow
Get-ChildItem -Path . -Include bin,obj -Recurse -Directory | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "   ? Clean complete" -ForegroundColor Green
Write-Host ""

Write-Host "3. Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "   ? Restore failed!" -ForegroundColor Red
    exit 1
}
Write-Host "   ? Restore complete" -ForegroundColor Green
Write-Host ""

Write-Host "4. Building solution..." -ForegroundColor Yellow
dotnet build --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "   ? Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "   ? Build complete" -ForegroundColor Green
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Application ready to start!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Press F5 in Visual Studio to start debugging" -ForegroundColor White
Write-Host "2. Navigate to /Simper/PersonalData" -ForegroundColor White
Write-Host "3. Try to create SIMPER again" -ForegroundColor White
Write-Host ""
