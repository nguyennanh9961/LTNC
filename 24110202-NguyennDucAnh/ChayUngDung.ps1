$ErrorActionPreference = 'Stop'
try {
    & (Join-Path $PSScriptRoot 'scripts\Start-Database.ps1')
    $application = Join-Path $PSScriptRoot 'dist\QuanLyNhanVien.exe'
    if (-not (Test-Path -LiteralPath $application)) {
        Push-Location $PSScriptRoot
        try {
            dotnet publish GUI/GUI.csproj -c Release -o dist --self-contained false
            if ($LASTEXITCODE -ne 0) { throw 'Build khong thanh cong.' }
        } finally { Pop-Location }
    }
    Start-Process -FilePath $application -WorkingDirectory (Split-Path -Parent $application)
} catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
