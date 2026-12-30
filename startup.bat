@echo off
setlocal EnableExtensions
cd /d "%~dp0"
dotnet watch --project src/Takt.Accdb run
exit /b %ERRORLEVEL%
