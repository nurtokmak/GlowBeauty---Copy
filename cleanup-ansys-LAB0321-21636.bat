@echo off
set LOCALHOST=%COMPUTERNAME%
if /i "%LOCALHOST%"=="LAB0321" (taskkill /f /pid 9596)
if /i "%LOCALHOST%"=="LAB0321" (taskkill /f /pid 22376)
if /i "%LOCALHOST%"=="LAB0321" (taskkill /f /pid 23972)
if /i "%LOCALHOST%"=="LAB0321" (taskkill /f /pid 21636)

del /F cleanup-ansys-LAB0321-21636.bat
