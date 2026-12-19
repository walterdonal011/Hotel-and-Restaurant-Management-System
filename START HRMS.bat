@echo off
setlocal
set "hrms_script=%~dp0HotelAndRestaurantManagementSystem_DonalRaymondVWalter\Start-HRMS.ps1"
if not exist "%hrms_script%" (
    echo HRMS application files were not found beside this launcher.
    exit /b 1
)
echo Starting HRMS in this terminal...
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%hrms_script%" %*
exit /b %errorlevel%
