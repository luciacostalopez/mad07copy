param([string]$Filter = 'FullyQualifiedName~.Test.Web.', [int]$Port = 5077)
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
if (-not $vs) { throw 'Se necesita Visual Studio con desarrollo web ASP.NET y .NET Framework 4.8.' }
$msbuild = Join-Path $vs 'MSBuild/Current/Bin/MSBuild.exe'
$vstest = Join-Path $vs 'Common7/IDE/Extensions/TestPlatform/vstest.console.exe'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/aspnet_compiler.exe'
$iis = Join-Path $env:ProgramFiles 'IIS Express/iisexpress.exe'
$run = Join-Path $repo ('TestResults/Web-' + [Guid]::NewGuid().ToString('N'))
$publish = Join-Path $run 'site'
New-Item -ItemType Directory -Path $run | Out-Null
& $msbuild "$repo/MAD-Template.sln" /t:Build /p:Configuration=Debug /v:minimal /nologo *> "$run/build.log"
if ($LASTEXITCODE -ne 0) { Get-Content "$run/build.log" -Tail 30; throw 'Error de compilación.' }
& $compiler -v / -p "$repo/Web" $publish *> "$run/publish.log"
if ($LASTEXITCODE -ne 0) { Get-Content "$run/publish.log" -Tail 30; throw 'Error de publicación ASP.NET.' }
# Cambiar solo la copia publicada, nunca web.config de desarrollo.
[xml]$testConfig = Get-Content -LiteralPath "$repo/Test/App.config"
$testConnection = $testConfig.configuration.connectionStrings.add | Where-Object name -eq 'PracticaMADTestEntities'
Add-Type -AssemblyName System.Data
$entity = New-Object System.Data.Common.DbConnectionStringBuilder
$entity.set_ConnectionString([string]$testConnection.connectionString)
$sql = [System.Data.SqlClient.SqlConnectionStringBuilder]::new([string]$entity.get_Item('provider connection string'))
if ($sql.get_InitialCatalog() -ne 'PracticaMAD_test') { throw 'La prueba solo puede usar PracticaMAD_test.' }
[xml]$config = Get-Content -LiteralPath "$publish/web.config"
$webConnection = $config.configuration.connectionStrings.add | Where-Object name -eq 'PracticaMADEntities'
$webConnection.connectionString = $testConnection.connectionString
$config.Save("$publish/web.config")
$oldUrl = $env:MAD_WEB_TEST_URL; $oldRoot = $env:MAD_WEB_TEST_ROOT
$process = $null
try {
    if ([System.Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners() | Where-Object Port -eq $Port) {
        throw "El puerto $Port está ocupado. Elige otro con -Port; no se probará un servidor ajeno."
    }
    $env:MAD_WEB_TEST_URL = "http://localhost:$Port/"
    $env:MAD_WEB_TEST_ROOT = $publish
    $process = Start-Process -FilePath $iis -ArgumentList @("/path:`"$publish`"", "/port:$Port", '/systray:false') -WindowStyle Hidden -PassThru -RedirectStandardOutput "$run/iis.log" -RedirectStandardError "$run/iis-error.log"
    $ready = $false
    for ($i=0; $i -lt 40; $i++) {
        if ($process.HasExited) { throw "IIS Express terminó. Consultar $run/iis-error.log" }
        try { $null = Invoke-WebRequest -UseBasicParsing -Uri ($env:MAD_WEB_TEST_URL + 'Pages/MainPage.aspx') -TimeoutSec 5; $ready=$true; break }
        catch { Start-Sleep -Milliseconds 250 }
    }
    if (-not $ready) { throw "La web no respondió correctamente. Consultar $run/iis.log" }
    $ErrorActionPreference = 'Continue'
    & $vstest "$repo/Test/bin/Debug/PracticaMAD.Test.dll" "/TestCaseFilter:$Filter" "/ResultsDirectory:$run" '/Logger:trx'
    $testExit = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    if ($testExit -ne 0) { throw "Hay pruebas fallidas. Resultados: $run" }
    Write-Output "Pruebas correctas. Resultados: $run"
}
finally {
    if ($process -and -not $process.HasExited) { Stop-Process -Id $process.Id }
    $env:MAD_WEB_TEST_URL = $oldUrl; $env:MAD_WEB_TEST_ROOT = $oldRoot
}
