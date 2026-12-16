$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$configFile = Join-Path $projectRoot '.local-mysql\my.ini'
$ownedProcess = Get-CimInstance Win32_Process -Filter "Name='mysqld.exe'" |
    Where-Object { $_.CommandLine -and $_.CommandLine.Contains($configFile) } | Select-Object -First 1
if (-not $ownedProcess) { Write-Host 'MySQL bai tap da dung.'; return }
$admin = Join-Path (Split-Path -Parent $ownedProcess.ExecutablePath) 'mysqladmin.exe'
$portLine = Get-Content -LiteralPath $configFile | Where-Object { $_ -match '^port=\d+$' } | Select-Object -First 1
if (-not $portLine) { throw 'Khong doc duoc cong MySQL tu my.ini.' }
$databasePort = $portLine.Substring(5)
& $admin --no-defaults --protocol=TCP --host=127.0.0.1 "--port=$databasePort" --user=root shutdown
if ($LASTEXITCODE -ne 0) { throw 'Khong dung duoc MySQL bai tap.' }
Write-Host 'Da dung MySQL bai tap. Du lieu van duoc giu nguyen.'
