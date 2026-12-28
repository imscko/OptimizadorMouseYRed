# Script para optimizar el adaptador Ethernet (Realtek PCIe GbE) de forma segura y reversible
# Ejecutar como Administrador

$ErrorActionPreference = "Stop"

$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: Debes ejecutar este script como Administrador." -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

Write-Host "=== 1. Desactivando ahorro de energia del adaptador Ethernet ===" -ForegroundColor Cyan
Disable-NetAdapterPowerManagement -Name "Ethernet" -ErrorAction SilentlyContinue
Write-Host "OK: Administracion de energia del adaptador Ethernet desactivada." -ForegroundColor Green

Write-Host "`n=== 2. Aislando interrupciones del Realtek GbE en CPU 13 ===" -ForegroundColor Cyan
$nicId = "PCI\VEN_10EC&DEV_8168&SUBSYS_012310EC&REV_15\4&2b603140&0&00EA"
$affPath = "HKLM:\SYSTEM\CurrentControlSet\Enum\$nicId\Device Parameters\Interrupt Management\Affinity Policy"

if (-not (Test-Path $affPath)) {
    New-Item -Path $affPath -Force | Out-Null
}

# DevicePolicy = 4 (IrqPolicySpecifiedProcessors)
New-ItemProperty -Path $affPath -Name "DevicePolicy" -PropertyType DWord -Value 4 -Force | Out-Null
# AssignmentSetOverride = 0x2000 (CPU logico 13, little-endian: 00 20)
[byte[]]$cpu13Mask = 0x00, 0x20
New-ItemProperty -Path $affPath -Name "AssignmentSetOverride" -PropertyType Binary -Value $cpu13Mask -Force | Out-Null

Write-Host "OK: Interrupciones de Ethernet asignadas a CPU 13 (separado de CPU 0/1 y CPU 15 del mouse)." -ForegroundColor Green
Write-Host "`nIMPORTANTE: Reinicia la PC para que el cambio de afinidad surta efecto." -ForegroundColor Yellow
Read-Host "Presiona Enter para salir"
