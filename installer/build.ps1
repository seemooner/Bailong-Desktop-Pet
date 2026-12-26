$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot)
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /resource:out\payload.zip,payload /out:out\Bailong-2.0.0-Setup-x64.exe installer\Setup.cs
if($LASTEXITCODE){throw 'Build failed'}
