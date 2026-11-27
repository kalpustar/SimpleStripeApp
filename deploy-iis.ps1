<#
    deploy-iis.ps1
    Publishes SimpleStripeApp to IIS with an HTTPS binding on port 8066.

    >>> RUN THIS AS ADMINISTRATOR <<<
      Right-click Windows PowerShell -> "Run as administrator", then:
        Set-ExecutionPolicy -Scope Process Bypass -Force
        & "C:\Users\Nikhil\Documents\Projects\dotnetProject\deploy-iis.ps1"

    It is safe to re-run; it tears down and recreates the site/binding/cert.
#>

$ErrorActionPreference = 'Stop'

# ----------------------------- settings ---------------------------------
$SiteName   = 'SimpleStripeApp'
$PoolName   = 'SimpleStripeAppPool'
$Port       = 8066
$IpForCert  = '62.151.181.156'
$Source     = 'C:\Users\Nikhil\Documents\Projects\dotnetProject\publish'
$Dest       = 'C:\inetpub\SimpleStripeApp'
$AppId      = '{7a1b9c2d-3e4f-5061-7283-94a5b6c7d8e9}'   # arbitrary GUID for the SSL binding
# ------------------------------------------------------------------------

function Assert-Admin {
    $p = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
    if (-not $p.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw 'This script must be run from an ELEVATED (Administrator) PowerShell window.'
    }
}

Assert-Admin
Import-Module WebAdministration

Write-Host '== 1/8  Ensuring ASP.NET 4.5 IIS features are enabled ==' -ForegroundColor Cyan
foreach ($f in 'IIS-ASPNET45','IIS-NetFxExtensibility45','IIS-ISAPIExtensions','IIS-ISAPIFilter') {
    try {
        $state = (Get-WindowsOptionalFeature -Online -FeatureName $f).State
        if ($state -ne 'Enabled') {
            Write-Host "   enabling $f ..."
            Enable-WindowsOptionalFeature -Online -FeatureName $f -All -NoRestart | Out-Null
        }
    } catch { Write-Warning "   could not verify/enable $f : $($_.Exception.Message)" }
}

Write-Host '== 2/8  Copying published files to IIS folder ==' -ForegroundColor Cyan
if (-not (Test-Path $Source)) { throw "Publish source not found: $Source" }
New-Item -ItemType Directory -Force -Path $Dest | Out-Null
robocopy $Source $Dest /MIR /NFL /NDL /NJH /NJS /NP | Out-Null
Write-Host "   -> $Dest"

Write-Host '== 3/8  Granting read access to the IIS app-pool identity ==' -ForegroundColor Cyan
icacls $Dest /grant "IIS_IUSRS:(OI)(CI)(RX)" /T | Out-Null

Write-Host '== 4/8  (Re)creating the application pool ==' -ForegroundColor Cyan
if (Test-Path "IIS:\AppPools\$PoolName") { Remove-WebAppPool -Name $PoolName }
New-WebAppPool -Name $PoolName | Out-Null
Set-ItemProperty "IIS:\AppPools\$PoolName" managedRuntimeVersion 'v4.0'
Set-ItemProperty "IIS:\AppPools\$PoolName" managedPipelineMode   'Integrated'
Set-ItemProperty "IIS:\AppPools\$PoolName" enable32BitAppOnWin64 $false

Write-Host '== 5/8  Creating a self-signed certificate for the IP ==' -ForegroundColor Cyan
# Reuse an existing matching cert if present, else create one.
$cert = Get-ChildItem Cert:\LocalMachine\My |
        Where-Object { $_.Subject -eq "CN=$IpForCert" } |
        Sort-Object NotAfter -Descending | Select-Object -First 1
if (-not $cert) {
    $cert = New-SelfSignedCertificate -CertStoreLocation Cert:\LocalMachine\My `
            -Subject "CN=$IpForCert" -DnsName $IpForCert `
            -FriendlyName "SimpleStripeApp $Port" -NotAfter (Get-Date).AddYears(3) `
            -KeyExportPolicy Exportable -KeyLength 2048 -KeyAlgorithm RSA
}
$hash = $cert.Thumbprint
Write-Host "   cert thumbprint: $hash"
# Trust it locally so the server itself doesn't warn (optional, browsers elsewhere still will).
$root = New-Object System.Security.Cryptography.X509Certificates.X509Store('Root','LocalMachine')
$root.Open('ReadWrite'); $root.Add($cert); $root.Close()

Write-Host '== 6/8  (Re)creating the IIS site with an HTTPS binding on 8066 ==' -ForegroundColor Cyan
if (Get-Website -Name $SiteName -ErrorAction SilentlyContinue) { Remove-Website -Name $SiteName }
New-Website -Name $SiteName -PhysicalPath $Dest -ApplicationPool $PoolName `
            -Port $Port -IPAddress '*' -Ssl -SslFlags 0 -Force | Out-Null

# Attach the certificate to 0.0.0.0:8066 (IP-based, no SNI - correct for a bare IP).
netsh http delete sslcert ipport=0.0.0.0:$Port 2>$null | Out-Null
$add = netsh http add sslcert ipport=0.0.0.0:$Port certhash=$hash "appid=$AppId" certstorename=MY
Write-Host "   $add"

Write-Host '== 7/8  Opening the Windows Firewall for TCP 8066 ==' -ForegroundColor Cyan
if (Get-NetFirewallRule -DisplayName "SimpleStripeApp HTTPS $Port" -ErrorAction SilentlyContinue) {
    Remove-NetFirewallRule -DisplayName "SimpleStripeApp HTTPS $Port"
}
New-NetFirewallRule -DisplayName "SimpleStripeApp HTTPS $Port" -Direction Inbound `
                    -Protocol TCP -LocalPort $Port -Action Allow -Profile Any | Out-Null

Write-Host '== 8/8  Starting the site and testing locally ==' -ForegroundColor Cyan
Start-WebAppPool -Name $PoolName
Start-Website    -Name $SiteName
Start-Sleep -Seconds 2

try {
    # PowerShell 5.1: ignore the self-signed cert warning for the local test.
    add-type @"
using System.Net; using System.Security.Cryptography.X509Certificates;
public class TrustAll : ICertificatePolicy {
  public bool CheckValidationResult(ServicePoint sp, X509Certificate c, WebRequest r, int p){ return true; }
}
"@
    [System.Net.ServicePointManager]::CertificatePolicy = New-Object TrustAll
    [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.SecurityProtocolType]::Tls12
    $resp = Invoke-WebRequest -Uri "https://localhost:$Port/Default.aspx" -UseBasicParsing -TimeoutSec 20
    Write-Host "   Local test HTTP status: $($resp.StatusCode)" -ForegroundColor Green
} catch {
    Write-Warning "   Local test failed: $($_.Exception.Message)"
    Write-Warning "   (If this is an ASP.NET 500/404, a reboot may be needed after enabling IIS-ASPNET45.)"
}

Write-Host ''
Write-Host '============================================================' -ForegroundColor Green
Write-Host "  Published.  URL:  https://$IpForCert`:$Port/" -ForegroundColor Green
Write-Host '============================================================' -ForegroundColor Green
Write-Host 'Notes:'
Write-Host '  * Self-signed cert -> browsers will show a security warning (Proceed/Advanced). Expected.'
Write-Host '  * For real logins/payments, set the SQL connection string and Stripe keys in:'
Write-Host "      $Dest\Web.config"
Write-Host '  * Ensure your cloud/host firewall (NSG/security group) also allows inbound TCP 8066.'
