[CmdletBinding()]
param(
    [switch]$ResetConnection,
    [switch]$SkipCertificate,
    [switch]$SetupOnly
)

$ErrorActionPreference = 'Stop'
function Assert-InteractiveTerminal {
    if ([Console]::IsInputRedirected) {
        throw 'Open Terminal > New Terminal in VS Code and run .\START HRMS.bat from the parent project folder. Code Runner Output cannot answer first-run database questions.'
    }
}
Push-Location $PSScriptRoot
try {
    function Test-DatabasePort {
        $tcp = [System.Net.Sockets.TcpClient]::new()
        try {
            $attempt = $tcp.ConnectAsync('127.0.0.1', 3306)
            return ($attempt.Wait(1000) -and $tcp.Connected)
        }
        catch { return $false }
        finally { $tcp.Dispose() }
    }

    if (-not (Test-DatabasePort)) {
        $xamppStarter = 'C:\xampp\mysql_start.bat'
        if (Test-Path -LiteralPath $xamppStarter) {
            Write-Host 'Starting XAMPP MySQL...'
            Start-Process -FilePath $xamppStarter -WorkingDirectory 'C:\xampp' -WindowStyle Hidden
            for ($attempt = 0; $attempt -lt 20; $attempt++) {
                Start-Sleep -Seconds 1
                if (Test-DatabasePort) { break }
            }
        }
    }
    if (-not (Test-DatabasePort)) { throw 'MariaDB is not running on port 3306. Start MySQL in XAMPP Control Panel and try again.' }

    $credentialFile = Join-Path $PSScriptRoot '.local\db-credential.xml'
    $savedCredential = $null
    $newCredential = $null
    $autoDetectedRoot = $false
    if (-not $env:ConnectionStrings__Hotel) {
        if ((Test-Path -LiteralPath $credentialFile) -and -not $ResetConnection) {
            try {
                $candidate = Import-Clixml -LiteralPath $credentialFile
                if ($candidate -isnot [PSCredential]) { throw 'Invalid saved credential format.' }
                $savedCredential = $candidate
            }
            catch { Write-Host 'The saved database login cannot be read. Checking the local XAMPP account...' }
        }
        if (-not $savedCredential) {
            $mysqlExe = 'C:\xampp\mysql\bin\mysql.exe'
            $localRootWorks = $false
            if (-not $ResetConnection -and (Test-Path -LiteralPath $mysqlExe)) {
                & $mysqlExe -h 127.0.0.1 -u root --silent --skip-column-names -e 'SELECT 1' 2>$null | Out-Null
                $localRootWorks = $LASTEXITCODE -eq 0
            }
            if ($localRootWorks) {
                Write-Host 'Using the local XAMPP MariaDB account.'
                $savedCredential = [PSCredential]::new('root', [System.Security.SecureString]::new())
                $autoDetectedRoot = $true
            }
            else {
                Assert-InteractiveTerminal
                $username = Read-Host 'MariaDB username (usually root in XAMPP)'
                if ([string]::IsNullOrWhiteSpace($username)) { throw 'A MariaDB username is required.' }
                $password = Read-Host 'MariaDB password (press Enter if blank)' -AsSecureString
                $newCredential = [PSCredential]::new($username, $password)
                $savedCredential = $newCredential
            }
        }
        $connection = [System.Data.Common.DbConnectionStringBuilder]::new()
        $connection['Server'] = '127.0.0.1'
        $connection['Database'] = 'db_hrms'
        $connection['User ID'] = $savedCredential.UserName
        $connection['Password'] = $savedCredential.GetNetworkCredential().Password
        $env:ConnectionStrings__Hotel = $connection.ConnectionString
    }

    Write-Host 'Preparing HRMS...'
    & dotnet build src/HRMS.Web/HRMS.Web.csproj --nologo --tl:off -v:q
    if ($LASTEXITCODE -ne 0) { throw 'The application could not be built. Review the error above.' }

    Write-Host 'Preparing the database...'
    & dotnet run --no-build --no-restore --project src/HRMS.Web -- --prepare
    if ($LASTEXITCODE -ne 0) {
        if ($savedCredential -and -not $newCredential) {
            throw 'Could not connect with the saved MariaDB login. Run START HRMS.bat -ResetConnection from the Desktop project folder to enter it again.'
        }
        throw 'Database preparation failed. Check the MariaDB login and permissions in the error above.'
    }
    if ($newCredential -and -not $autoDetectedRoot) {
        New-Item -ItemType Directory -Path (Split-Path -Parent $credentialFile) -Force | Out-Null
        try { $newCredential | Export-Clixml -LiteralPath $credentialFile }
        catch { Write-Warning 'The database login could not be saved on this Windows profile. You can still use HRMS now; enter the login again next time if needed.' }
    }
    if ($SetupOnly) { return }

    $httpsReady = $false
    if (-not $SkipCertificate) {
        & dotnet dev-certs https --check --trust *> $null
        $httpsReady = $LASTEXITCODE -eq 0
    }
    if ($httpsReady) {
        Write-Host 'Open https://localhost:7001 in your browser. Keep this terminal running while using HRMS.'
        & dotnet run --no-build --no-restore --project src/HRMS.Web
    }
    else {
        $env:ASPNETCORE_ENVIRONMENT = 'Development'
        $env:HRMS_LOCAL_HTTP = '1'
        Write-Host 'Open http://127.0.0.1:5101 in your browser. Keep this terminal running while using HRMS.'
        & dotnet run --no-launch-profile --no-build --no-restore --project src/HRMS.Web --urls http://127.0.0.1:5101
    }
    if ($LASTEXITCODE -ne 0) { throw 'The HRMS server stopped with an error.' }
}
finally {
    Pop-Location
}
