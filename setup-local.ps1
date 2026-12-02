$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$serverProject = Join-Path $root "BenzinaNet.Server\BenzinaNet.Server.csproj"
$solution = Join-Path $root "BenzinaNet.sln"

Write-Host "=== BenzinaNet local setup ===" -ForegroundColor Cyan

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw "The .NET SDK was not found. Install the .NET 9 SDK and run this script again."
}

$dbPasswordSecure = Read-Host "Enter the local PostgreSQL password for user postgres" -AsSecureString
$dbPasswordPtr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($dbPasswordSecure)
try {
    $dbPassword = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($dbPasswordPtr)
    $escapedPassword = $dbPassword.Replace('"', '""')
    $connectionString = 'Host=localhost;Port=5432;Database=benzina_net;Username=postgres;Password="' + $escapedPassword + '"'
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($dbPasswordPtr)
}

$randomBytes = New-Object byte[] 32
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($randomBytes) } finally { $rng.Dispose() }
$jwtKey = [Convert]::ToBase64String($randomBytes)

Push-Location (Split-Path -Parent $serverProject)
try {
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connectionString
    if ($LASTEXITCODE -ne 0) { throw "Could not save the database connection string to User Secrets." }

    dotnet user-secrets set "Jwt:Key" $jwtKey
    if ($LASTEXITCODE -ne 0) { throw "Could not save the JWT key to User Secrets." }
}
finally {
    Pop-Location
    $dbPassword = $null
    $connectionString = $null
    $jwtKey = $null
    $randomBytes = $null
}

Write-Host "Trusting the local HTTPS development certificate..." -ForegroundColor Yellow
dotnet dev-certs https --trust
if ($LASTEXITCODE -ne 0) { throw "Could not trust the HTTPS development certificate." }

Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore $solution
if ($LASTEXITCODE -ne 0) { throw "NuGet restore failed." }

Write-Host "Building the solution..." -ForegroundColor Yellow
dotnet build $solution --no-restore
if ($LASTEXITCODE -ne 0) { throw "Build failed. Open the solution in Visual Studio and inspect the build errors." }

Write-Host "Checking Entity Framework tools..." -ForegroundColor Yellow
dotnet ef --version *> $null
if ($LASTEXITCODE -ne 0) {
    dotnet tool install --global dotnet-ef --version 9.0.23
    if ($LASTEXITCODE -ne 0) { throw "Could not install dotnet-ef. Run: dotnet tool install --global dotnet-ef --version 9.0.23" }
}

Write-Host "Applying database migrations..." -ForegroundColor Yellow
dotnet ef database update --project $serverProject --startup-project $serverProject
if ($LASTEXITCODE -ne 0) {
    throw "Database migration failed. Check that PostgreSQL is running and the benzina_net database exists."
}

Write-Host "Setup completed. Local secrets are stored in .NET User Secrets." -ForegroundColor Green
Write-Host "Open BenzinaNet.sln and start the server with the https launch profile." -ForegroundColor Green
