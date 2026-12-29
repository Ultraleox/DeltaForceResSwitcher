@echo off
chcp 65001 >nul
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo 未找到 .NET Framework 4.x 编译器: %CSC%
    pause
    exit /b 1
)

echo 正在编译 DeltaForceResSwitcher.exe ...
"%CSC%" /nologo /target:winexe /optimize+ /codepage:65001 ^
    /out:"%~dp0DeltaForceResSwitcher.exe" ^
    /reference:System.Windows.Forms.dll ^
    /reference:System.Drawing.dll ^
    /reference:System.Web.Extensions.dll ^
    /reference:System.Core.dll ^
    "%~dp0DeltaForceResSwitcher.cs"

if %ERRORLEVEL% NEQ 0 (
    echo 编译失败！
    pause
    exit /b %ERRORLEVEL%
)

echo 编译成功：DeltaForceResSwitcher.exe
pause
