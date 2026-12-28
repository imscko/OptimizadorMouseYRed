# Script para revertir los cambios a los valores por defecto de Windows
# Ejecutar como Administrador

$ErrorActionPreference = "Stop"

$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: Debes ejecutar este script como Administrador." -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

Write-Host "=== 1. Restaurando Suspension Selectiva de USB ===" -ForegroundColor Cyan
powercfg /setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 1
powercfg /setdcvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 1
powercfg /setactive SCHEME_CURRENT
Write-Host "OK: Suspension selectiva de USB restaurada." -ForegroundColor Green

Write-Host "`n=== 2. Restaurando afinidad por defecto del controlador USB 3.20 (DEV_43ED) ===" -ForegroundColor Cyan
$ctrlId = "PCI\VEN_8086&DEV_43ED&SUBSYS_72708086&REV_00\3&11583659&0&A0"
$affPath = "HKLM:\SYSTEM\CurrentControlSet\Enum\$ctrlId\Device Parameters\Interrupt Management\Affinity Policy"

if (Test-Path $affPath) {
    Remove-ItemProperty -Path $affPath -Name "DevicePolicy" -ErrorAction SilentlyContinue
    Remove-ItemProperty -Path $affPath -Name "AssignmentSetOverride" -ErrorAction SilentlyContinue
}

Write-Host "OK: Afinidad restaurada al valor por defecto de Windows." -ForegroundColor Green
Write-Host "Reinicia la PC para aplicar los cambios." -ForegroundColor Yellow
Read-Host "Presiona Enter para salir"
