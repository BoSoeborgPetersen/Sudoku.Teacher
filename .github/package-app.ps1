# Builds the package that is uploaded to the Microsoft Store. It is not signed, because the store does that.
$ErrorActionPreference = 'Stop'

[xml]$manifest = Get-Content src/Sudoku.Teacher/Package.appxmanifest
$version = $manifest.Package.Identity.Version

New-Item package/platforms -ItemType Directory -Force | Out-Null
foreach ($platform in 'x64', 'arm64') {
    dotnet publish src/Sudoku.Teacher -c Release -p:Platform=$platform -r win-$platform --self-contained -p:GenerateAppxPackageOnBuild=true `
        -p:AppxPackageDir="$PWD\package\$platform\" -p:AppxBundle=Never -p:AppxPackageSigningEnabled=false
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    $package = Get-ChildItem "package/$platform" -Recurse -Include *.msix | Where-Object { $_.FullName -notmatch 'Dependencies' } | Select-Object -First 1
    Copy-Item $package.FullName "package/platforms/Sudoku.Teacher_$platform.msix"
}

$makeAppx = Get-ChildItem "$HOME/.nuget/packages/microsoft.windows.sdk.buildtools/*/bin/*/x64/makeappx.exe" | Select-Object -Last 1
& $makeAppx.FullName bundle /d package/platforms /p "package/Sudoku.Teacher_$version.msixbundle" /bv $version /o
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
Get-ChildItem package -Recurse -File | ForEach-Object { "$($_.FullName) $($_.Length)" }
