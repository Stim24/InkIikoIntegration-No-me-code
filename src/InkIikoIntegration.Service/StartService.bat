@echo off
REM - File: StartService.bat
REM - Description: Start's InkIikoIntegrationService
REM - Author: mlunev

echo Starting InkIikoIntegrationService...
echo ======================================================

net start "InkIikoIntegrationService" 

echo ======================================================
echo InkIikoIntegrationService Started
