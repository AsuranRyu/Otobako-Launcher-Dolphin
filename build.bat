@echo off
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist %CSC% (
    echo No se encontro el compilador de .NET Framework 4.x en esta PC.
    pause
    exit /b 1
)

%CSC% /target:winexe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /win32icon:Otobako.ico /out:"Otobako Launcher By Asuran.exe" OtobakoLauncher.cs

if %errorlevel% equ 0 (
    echo.
    echo Compilacion exitosa: Otobako Launcher By Asuran.exe
) else (
    echo.
    echo Hubo un error al compilar.
)
pause