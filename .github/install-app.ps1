# Builds the package of the app, signs it with a new certificate that only this computer trusts, and installs it.
$ErrorActionPreference = 'Stop'

[xml]$manifest = Get-Content src/Sudoku.Teacher/Package.appxmanifest
$identity = $manifest.Package.Identity

$certificate = New-SelfSignedCertificate -Type CodeSigningCert -Subject $identity.Publisher -CertStoreLocation Cert:\CurrentUser\My
Export-Certificate -Cert $certificate -FilePath app.cer | Out-Null
Import-Certificate -FilePath app.cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople | Out-Null

dotnet publish src/Sudoku.Teacher -c Release -p:Platform=x64 -r win-x64 --self-contained -p:GenerateAppxPackageOnBuild=true `
    -p:AppxPackageDir="$PWD\package\" -p:AppxBundle=Never -p:AppxPackageSigningEnabled=true -p:PackageCertificateThumbprint=$($certificate.Thumbprint)
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$files = Get-ChildItem package -Recurse -Include *.msix, *.appx
$files | ForEach-Object { "$($_.FullName) $($_.Length)" }
$package = $files | Where-Object { $_.FullName -notmatch 'Dependencies' } | Select-Object -First 1
$dependencies = @($files | Where-Object { $_.FullName -match 'Dependencies\\x64' } | ForEach-Object FullName)
if ($dependencies) { Add-AppxPackage $package.FullName -DependencyPath $dependencies } else { Add-AppxPackage $package.FullName }

$installed = Get-AppxPackage $identity.Name
"Installed $($installed.PackageFullName)"
"SUDOKU_TEACHER_APP=$($installed.PackageFamilyName)!App" >> $env:GITHUB_ENV
