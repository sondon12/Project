$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$out = Join-Path $root 'StudyOrganizer.exe'
$manifest = Join-Path $root 'app.manifest'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) {
    throw 'Не найден csc.exe (.NET Framework 4.x). Установите .NET Framework 4.8 или используйте dotnet build.'
}

$sources = Get-ChildItem -Path $root -Recurse -Filter *.cs |
    Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' } |
    ForEach-Object { '"' + $_.FullName + '"' }

$rsp = Join-Path $env:TEMP 'studyorganizer_build.rsp'
@(
    '/nologo',
    '/langversion:5',
    '/target:winexe',
    '/optimize+',
    ('/out:"' + $out + '"'),
    ('/win32manifest:"' + $manifest + '"'),
    '/r:System.dll',
    '/r:System.Core.dll',
    '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll'
) + $sources | Set-Content -Path $rsp -Encoding Default

& $csc "@$rsp"
if ($LASTEXITCODE -ne 0) {
    throw "Сборка завершилась с кодом $LASTEXITCODE"
}

Write-Host ('Готово: ' + $out)
