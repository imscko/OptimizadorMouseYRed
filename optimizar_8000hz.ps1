# Script para optimizar el polling rate 4000Hz / 8000Hz del AJAZZ AJ179 PRO
# Ejecutar como Administrador

$ErrorActionPreference = "Stop"

# Verificar privilegios de administrador
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: Debes ejecutar este script como Administrador." -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

Write-Host "=== 1. Desactivando Suspension Selectiva de USB (AC y DC) ===" -ForegroundColor Cyan
powercfg /setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0
powercfg /setdcvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0
powercfg /setactive SCHEME_CURRENT
Write-Host "OK: Suspension selectiva de USB deshabilitada." -ForegroundColor Green

Write-Host "`n=== 2. Aislando interrupciones del controlador USB 3.20 (DEV_43ED) en CPU 15 ===" -ForegroundColor Cyan
$ctrlId = "PCI\VEN_8086&DEV_43ED&SUBSYS_72708086&REV_00\3&11583659&0&A0"
$affPath = "HKLM:\SYSTEM\CurrentControlSet\Enum\$ctrlId\Device Parameters\Interrupt Management\Affinity Policy"

if (-not (Test-Path $affPath)) {
    New-Item -Path $affPath -Force | Out-Null
}

# DevicePolicy = 4 (IrqPolicySpecifiedProcessors)
New-ItemProperty -Path $affPath -Name "DevicePolicy" -PropertyType DWord -Value 4 -Force | Out-Null
# AssignmentSetOverride = 0x8000 (CPU logico 15, little-endian: 00 80)
[byte[]]$cpu15Mask = 0x00, 0x80
New-ItemProperty -Path $affPath -Name "AssignmentSetOverride" -PropertyType Binary -Value $cpu15Mask -Force | Out-Null

Write-Host "OK: Interrupciones de DEV_43ED asignadas a CPU 15 (antes en CPU 0/1)." -ForegroundColor Green
Write-Host "`nIMPORTANTE: Reinicia la PC para que el cambio de afinidad surta efecto." -ForegroundColor Yellow
Read-Host "Presiona Enter para salir"
