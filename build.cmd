@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (echo .NET Framework compiler not found. & exit /b 1)
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:ShutdownTimer.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll ShutdownTimer.cs
if errorlevel 1 exit /b 1
start /wait "" ShutdownTimer.exe --self-test
if errorlevel 1 exit /b 1
start /wait "" ShutdownTimer.exe --menu-test
if errorlevel 1 exit /b 1
echo Build and safe tests completed.

