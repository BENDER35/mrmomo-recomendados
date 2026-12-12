@echo off
rem Lanzador Windows para Mr. Momo — Recomendados por tipo de libro (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0mrmomo-recomendados.ps1" %*
exit /b %ERRORLEVEL%
