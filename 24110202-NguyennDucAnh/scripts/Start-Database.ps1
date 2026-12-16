param([int]$Port = 3307)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$runtimeDirectory = Join-Path $projectRoot '.local-mysql'
$dataDirectory = Join-Path $runtimeDirectory 'data'
$configFile = Join-Path $runtimeDirectory 'my.ini'
$preferredServer = Join-Path $env:ProgramFiles 'MySQL\MySQL Server 8.0\bin\mysqld.exe'
if (Test-Path -LiteralPath $preferredServer) {
    $serverFile = Get-Item -LiteralPath $preferredServer
} else {
    $serverFile = Get-ChildItem -LiteralPath (Join-Path $env:ProgramFiles 'MySQL') -Filter mysqld.exe -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
}
if (-not $serverFile) { throw 'Khong tim thay MySQL Server. Hay cai MySQL 8.x hoac sua GUI/App.config de dung server cua ban.' }
$mysqlClient = Join-Path $serverFile.DirectoryName 'mysql.exe'
$serverBase = Split-Path -Parent $serverFile.DirectoryName

# Chi quan ly instance rieng cua bai tap; khong dung/reset dich vu MySQL36 hien co.
$ownedProcess = Get-CimInstance Win32_Process -Filter "Name='mysqld.exe'" |
    Where-Object { $_.CommandLine -and $_.CommandLine.Contains($configFile) } | Select-Object -First 1
if ($ownedProcess) {
    & $mysqlClient --no-defaults --protocol=TCP --host=127.0.0.1 "--port=$Port" --user=root --batch --skip-column-names --execute='SELECT 1;' 2>$null | Out-Null
    if ($LASTEXITCODE -eq 0) { Write-Host "MySQL bai tap da san sang: 127.0.0.1:$Port"; return }
    throw "Instance bai tap dang chay nhung chua ket noi duoc. Xem $runtimeDirectory\server.err"
}
$probe = [System.Net.Sockets.TcpClient]::new()
try {
    $connect = $probe.ConnectAsync('127.0.0.1', $Port)
    try { $occupied = $connect.Wait(500) -and $probe.Connected } catch { $occupied = $false }
} finally { $probe.Dispose() }
if ($occupied) { throw "Cong $Port da duoc chuong trinh khac su dung. Khong thay doi server do. Hay chon cong khac va sua App.config." }

New-Item -ItemType Directory -Path $runtimeDirectory -Force | Out-Null
$serverBaseIni = $serverBase.Replace('\', '/')
$dataDirectoryIni = $dataDirectory.Replace('\', '/')
$runtimeDirectoryIni = $runtimeDirectory.Replace('\', '/')
@"
[mysqld]
basedir="$serverBaseIni"
datadir="$dataDirectoryIni"
port=$Port
bind-address=127.0.0.1
mysqlx=0
character-set-server=utf8mb4
collation-server=utf8mb4_unicode_ci
log-error="$runtimeDirectoryIni/server.err"
pid-file="$runtimeDirectoryIni/server.pid"
"@ | Set-Content -LiteralPath $configFile -Encoding ascii
if (-not (Test-Path -LiteralPath (Join-Path $dataDirectory 'mysql'))) {
    Write-Host 'Dang khoi tao MySQL rieng cho bai tap (lan dau)...'
    New-Item -ItemType Directory -Path $dataDirectory -Force | Out-Null
    & $serverFile.FullName "--defaults-file=$configFile" --initialize-insecure
    if ($LASTEXITCODE -ne 0) { throw "Khong khoi tao duoc MySQL. Xem $runtimeDirectory\server.err" }
}
$databaseProcess = Start-Process -FilePath $serverFile.FullName -ArgumentList @("--defaults-file=`"$configFile`"") -WindowStyle Hidden -PassThru
$timer = [System.Diagnostics.Stopwatch]::StartNew()
while ($timer.Elapsed.TotalSeconds -lt 30) {
    $databaseProcess.Refresh()
    if ($databaseProcess.HasExited) { throw "MySQL da dung. Xem $runtimeDirectory\server.err" }
    try {
        & $mysqlClient --no-defaults --protocol=TCP --host=127.0.0.1 "--port=$Port" --user=root --connect-timeout=1 --batch --skip-column-names --execute='SELECT 1;' 2>$null | Out-Null
        if ($LASTEXITCODE -eq 0) { Write-Host "MySQL bai tap da san sang: 127.0.0.1:$Port"; return }
    } catch { }
    Start-Sleep -Milliseconds 300
}
throw "MySQL chua san sang sau 30 giay. Xem $runtimeDirectory\server.err"
