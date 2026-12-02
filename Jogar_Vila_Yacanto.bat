@echo off
cd /d "%~dp0"
if not exist "VilaYacanto.exe" (
    call Compilar_Vila_Yacanto.bat
)
start "" "VilaYacanto.exe"
