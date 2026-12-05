@echo off
rem Doble clic para compilar, arrancar la API y abrir dos clientes de AgendaClinic.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\run-demo.ps1"
if errorlevel 1 pause
