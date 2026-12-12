@echo off
rem Lanzador Windows para paginas amarillas polocaceres (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0paginas-amarillas-polocaceres.ps1" %*
exit /b %ERRORLEVEL%
