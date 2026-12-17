<#
  Starts the whole app in one go:
    Salary.Api  -> http://localhost:5001
    Tax.Api     -> http://localhost:5002
    Gateway.Api -> http://localhost:5000  (also serves the page, in the version that calls the services)

  Each service opens in its own window. Close those windows to stop the app.

  .\run-all.ps1              build everything, start it, open the browser
  .\run-all.ps1 -NoBrowser   same, without opening the browser
#>
param([switch]$NoBrowser)

$root = $PSScriptRoot
$ports = 5000, 5001, 5002

foreach ($port in $ports) {
    if (Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue) {
        Write-Host "Port $port is already in use. Close the program that uses it (or the windows of an earlier run) and try again." -ForegroundColor Red
        exit 1
    }
}

Write-Host 'Building the .NET solution...' -ForegroundColor Cyan
dotnet build "$root\SalaryCalculator.sln" --nologo -v quiet
if ($LASTEXITCODE -ne 0) { Write-Host 'The .NET build failed.' -ForegroundColor Red; exit 1 }

Write-Host 'Building the React page (the version that calls the C# gateway)...' -ForegroundColor Cyan
Push-Location "$root\web"
try {
    if (-not (Test-Path 'node_modules')) {
        npm install --no-audit --no-fund
        if ($LASTEXITCODE -ne 0) { Write-Host 'npm install failed.' -ForegroundColor Red; exit 1 }
    }

    # Vite warns about the "#" in a folder name such as "C# Practices". The build still works.
    npm run build:api
    if ($LASTEXITCODE -ne 0) { Write-Host 'The page build failed.' -ForegroundColor Red; exit 1 }
}
finally {
    Pop-Location
}

function Start-ServiceWindow([string]$title, [string]$project) {
    $folder = Join-Path $root "src\$project"
    $command = "`$Host.UI.RawUI.WindowTitle = '$title'; Set-Location -LiteralPath '$folder'; dotnet run --no-build"
    Start-Process powershell -ArgumentList '-NoExit', '-Command', $command | Out-Null
}

Write-Host 'Starting the services...' -ForegroundColor Cyan
Start-ServiceWindow 'Salary.Api :5001' 'Salary.Api'
Start-ServiceWindow 'Tax.Api :5002' 'Tax.Api'
Start-ServiceWindow 'Gateway.Api :5000' 'Gateway.Api'

$deadline = (Get-Date).AddSeconds(60)
foreach ($port in 5001, 5002, 5000) {
    while ($true) {
        try {
            Invoke-WebRequest "http://localhost:$port/health" -UseBasicParsing -TimeoutSec 2 | Out-Null
            break
        }
        catch {
            if ((Get-Date) -gt $deadline) { Write-Host "Timed out waiting for the service on port $port." -ForegroundColor Red; exit 1 }
            Start-Sleep -Milliseconds 500
        }
    }
}

Write-Host 'Ready: http://localhost:5000' -ForegroundColor Green
if (-not $NoBrowser) { Start-Process 'http://localhost:5000' }
