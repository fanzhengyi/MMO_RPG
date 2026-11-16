@echo off
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Export.ps1"
set "EXPORT_RESULT=%ERRORLEVEL%"
pause
exit /b %EXPORT_RESULT%
