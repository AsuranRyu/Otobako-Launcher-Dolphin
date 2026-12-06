# Otobako Launcher By Asuran

Launcher portátil en C# (WinForms) diseñado para gestionar y ejecutar **Rock Band 3 Enhanced** y **Rock Band 2** en **Dolphin Emulator (Windows)** sin necesidad de configurar rutas ni parámetros manualmente.

## Características

* **Perfiles de rendimiento integrados:**
  * **Modo Calidad:** Vulkan, resolución automática, V-Sync, texturas HD activadas, Ubershaders híbridos y overclock de CPU al 85%.
  * **Modo Compatibilidad:** Direct3D 11, resolución nativa (1x), shaders ligeros, sin texturas HD y underclock de CPU al 50% para equipos de gama baja.
  * **Modo Avanzado:** Desbloquea cada ajuste gráfico, overclock, V-Sync y texturas HD de forma individual.
* **Audio y pantalla:** Selección rápida entre motores de audio (`Cubeb` / `WASAPI`), pantalla completa y relación de aspecto.
* **Perfiles de mando:** Cambio rápido de perfiles de Wiimote para Jugador 1 desde `User\Config\Profiles\Wiimote` más diagrama visual de controles en teclado.
* **Gestión de partidas y portabilidad:**
  * Respaldo, restauración y reinicio de partidas guardadas (`535a4245` / `535a4145`) sin afectar los DLC instalados.
  * Limpieza automática de rutas absolutas (`C:\`, `F:\`) en `Dolphin.ini` para mantener la instalación 100% portátil.
  * Creación de accesos directos en Escritorio y Menú Inicio con soporte de lanzamiento directo (`--rb3` y `--rb2`).

## Estructura esperada junto al ejecutable

Para funcionar, `Otobako Launcher By Asuran.exe` debe ubicarse en la raíz junto a la carpeta `Dolphin-x64`:

```text
Carpeta del Repack/
├── Otobako Launcher By Asuran.exe
└── Dolphin-x64/
    ├── Dolphin.exe
    ├── portable.txt
    ├── games/
    │   ├── Rock Band 3 (USA).wbfs
    │   ├── Rock Band 2 (USA).wbfs
    │   └── [Mod RB3 Enhanced .dol]
    └── User/
        ├── Backup/
        │   ├── Otobako.ico
        │   ├── Rock Band 2.ico
        │   └── Rock Band 3.ico
        └── Config/
            └── Profiles/
                └── Wiimote/
                    ├── RB (Guitarra).ini
                    └── RB (Batería).ini
```

## Compilación

No requiere instalar Visual Studio ni SDKs externos; utiliza el compilador nativo de .NET Framework incluido en Windows. Ejecuta `build.bat` o corre en PowerShell:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /win32icon:Otobako.ico /out:"Otobako Launcher By Asuran.exe" OtobakoLauncher.cs
```