@echo off
setlocal
set "compiler=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%compiler%" set "compiler=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%compiler%" (
  echo The .NET Framework 4.x C# compiler was not found. 1>&2
  exit /b 1
)

pushd "%~dp0" || exit /b 1
if not exist "dist\" mkdir "dist"
if not exist "dist\" goto fail
"%compiler%" /nologo /target:winexe /platform:anycpu /optimize+ /debug- /warnaserror+ /codepage:65001 /reference:System.Windows.Forms.dll "/resource:index.html,RhythmOffsetCalibrator.App.html" "/out:dist\RhythmOffsetCalibrator.exe" Launcher.cs
if errorlevel 1 goto fail

powershell.exe -NoLogo -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $digest = (Get-FileHash -LiteralPath 'dist\RhythmOffsetCalibrator.exe' -Algorithm SHA256).Hash.ToLowerInvariant(); Set-Content -LiteralPath 'dist\SHA256SUMS.txt' -Encoding Ascii -Value ($digest + '  RhythmOffsetCalibrator.exe'); Write-Output ('Built RhythmOffsetCalibrator.exe (SHA-256: ' + $digest + ')')"
if errorlevel 1 goto fail
popd
exit /b 0

:fail
popd
exit /b 1
