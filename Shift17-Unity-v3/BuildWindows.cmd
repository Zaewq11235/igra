@echo off
setlocal
cd /d "%~dp0"
set "EDITOR=%ProgramFiles%\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe"
if not "%~1"=="" set "EDITOR=%~1"
if not exist "%EDITOR%" (
 echo Unity 2022.3.62f3 not found. Pass the full path to Unity.exe as the first argument.
 pause
 exit /b 1
)
"%EDITOR%" -batchmode -quit -projectPath "%CD%" -buildTarget Win64 -executeMethod Echo17.WindowsBuild.Build -logFile "%CD%\BuildWindows.log"
if errorlevel 1 (
 echo See BuildWindows.log
 pause
 exit /b 1
)
echo Done. Open Build\Windows\Shift17.exe
pause
