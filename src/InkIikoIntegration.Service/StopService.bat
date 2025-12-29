@echo off
REM - File: StopService.bat
REM - Description: Stop's InkIikoIntegrationService
REM - Author: mlunev

echo Stoping InkIikoIntegrationService...
echo ======================================================

net stop "InkIikoIntegrationService"

echo ======================================================
echo InkIikoIntegrationService Stoped

