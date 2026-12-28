# Script para revertir los cambios de Ethernet a los valores por defecto de Windows
# Ejecutar como Administrador

$ErrorActionPreference = "Stop"

$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: Debes ejecutar este script como Administrador." -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

Write-Host "=== 1. Restaurando administracion de energia de Ethernet ===" -ForegroundColor Cyan
Enable-NetAdapterPowerManagement -Name "Ethernet" -ErrorAction SilentlyContinue
Write-Host "OK: Administracion de energia restaurada." -ForegroundColor Green

Write-Host "`n=== 2. Restaurando afinidad por defecto del Realtek GbE ===" -ForegroundColor Cyan
$nicId = "PCI\VEN_10EC&DEV_8168&SUBSYS_012310EC&REV_15\4&2b603140&0&00EA"
$affPath = "HKLM:\SYSTEM\CurrentControlSet\Enum\$nicId\Device Parameters\Interrupt Management\Affinity Policy"

if (Test-Path $affPath) {
    Remove-ItemProperty -Path $affPath -Name "DevicePolicy" -ErrorAction SilentlyContinue
    Remove-ItemProperty -Path $affPath -Name "AssignmentSetOverride" -ErrorAction SilentlyContinue
}

Write-Host "OK: Afinidad de Ethernet restaurada al valor por defecto de Windows." -ForegroundColor Green
Write-Host "Reinicia la PC para aplicar los cambios." -ForegroundColor Yellow
Read-Host "Presiona Enter para salir"
