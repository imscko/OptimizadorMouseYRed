# OptimizadorMouseYRed — Suite de Optimización Mouse 8000 Hz y Red Ethernet

![Windows](https://img.shields.io/badge/OS-Windows%2010%20%7C%2011%20(64--bit)-0078D6?logo=windows)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.7.2%2B-512BD4?logo=dotnet)
![Version](https://img.shields.io/badge/Version-1.0.0-2ea44f)
![License](https://img.shields.io/badge/License-MIT-blue)

Herramienta todo-en-uno con interfaz gráfica (**`OptimizadorMouseYRed.exe`**) y scripts de PowerShell reversibles para optimizar la estabilidad y latencia de **mouse de alta tasa de sondeo (8000 Hz)** y **adaptadores de red Ethernet** en Windows.

---

## 🎯 ¿Qué problemas soluciona?

- **Inestabilidad en mouse de 8000 Hz:** Reduce micro-cortes y stutter provocados por altas tasas de sondeo en Windows.
- **Latencia en red Ethernet:** Optimiza el adaptador de red para gaming competitivo y menor ping/jitter.
- **Tweaks seguros y reversibles:** A diferencia de optimizadores agresivos sin marcha atrás, cada ajuste incluye su script para revertir Windows a su estado original.

---

## ✨ Características Principales

- **Interfaz gráfica en C# (WinForms)**: `OptimizadorMouseYRed.exe` lista para ejecutar.
- **Optimización Mouse 8000 Hz** (`optimizar_8000hz.ps1` / `revertir_8000hz.ps1`):
  - Ajustes seguros y totalmente reversibles para reducir micro-cortes y stutter con polling rates altos.
- **Optimización de Red Ethernet** (`optimizar_ethernet.ps1` / `revertir_ethernet.ps1`):
  - Ajustes de rendimiento de red orientados a gaming competitivo y baja latencia.
- **100% Reversible**: Cada optimización incluye su script de reversión correspondiente.

---

## 📋 Requisitos del Sistema

| Componente | Requisito |
| :--- | :--- |
| **Sistema Operativo** | Windows 10 / Windows 11 (x64) |
| **Runtime** | **.NET Framework 4.7.2 o superior** (incluido en Windows 10/11) |
| **Shell** | **PowerShell 5.1+** (incluido en Windows) |
| **Permisos** | **Administrador** (requerido para aplicar ajustes de drivers y red) |

---

## 🚀 Instalación y Uso

1. Descarga **`OptimizadorMouseYRed.exe`** desde [Releases](../../releases) (o clona el repositorio para usar los scripts `.ps1`).
2. Haz clic derecho en **`OptimizadorMouseYRed.exe`** › **Ejecutar como administrador**.
3. Selecciona las optimizaciones de Mouse 8000 Hz y/o Ethernet que desees aplicar.
4. Para restaurar los valores originales de Windows, usa la opción de revertir o ejecuta `revertir_8000hz.ps1` / `revertir_ethernet.ps1`.

---

## 🗂️ Control de Versiones (Changelog)

### `v1.0.0` (2026-12-28)
- Lanzamiento inicial de `OptimizadorMouseYRed.exe`.
- Scripts de optimización y reversión para Mouse 8000 Hz y Ethernet.

---

## 💖 Apoya el Proyecto / Donaciones

Si esta herramienta mejoró la respuesta de tu mouse o tu ping en juegos, puedes apoyar su desarrollo:

- [![Donar con PayPal](https://img.shields.io/badge/PayPal-Donar%20con%20PayPal-00457C?logo=paypal&logoColor=white)](https://www.paypal.com/donate/?hosted_button_id=EJV2WGUVFABBU)
- 💳 **Enlace directo de PayPal**: [Apoyar con una donación](https://www.paypal.com/donate/?hosted_button_id=EJV2WGUVFABBU)
- ⭐ **GitHub**: ¡Deja una estrella en el repositorio!

---

## 👤 Autor

Desarrollado por **imscko** — [@imscko](https://github.com/imscko)
