param(
    [string]$RevitApiDir = (Join-Path ${env:ProgramW6432} 'Autodesk\Revit 2026')
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$projectDir = Join-Path $root 'src\RoiModel.Revit'
$project = Join-Path $projectDir 'RoiModel.Revit.csproj'
$artifacts = Join-Path $root 'artifacts'
$staging = Join-Path $artifacts 'Revit-2026'
$payload = Join-Path $staging 'RoiModel'

& dotnet build $project -c Release -o $payload "-p:RevitApiDir=$RevitApiDir"
if ($LASTEXITCODE -ne 0) { throw 'RoiModel build failed.' }

$manifest = Join-Path $staging 'RoiModel.addin'
Copy-Item -LiteralPath (Join-Path $projectDir 'RoiModel.addin') -Destination $manifest -Force

# Package only the add-in assemblies and dependency manifest.
$package = Join-Path $artifacts 'RoiModel-Revit-2026.zip'
$payloadZip = Join-Path $artifacts "RoiModel-$([Guid]::NewGuid().ToString('N')).zip"
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::Open($payloadZip, [IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in @('RoiModel.Revit.dll', 'RoiModel.Revit.deps.json', 'RoiModel.Core.dll')) {
        $entry = "RoiModel/$file"
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, (Join-Path $payload $file), $entry) | Out-Null
    }
    [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $manifest, 'RoiModel.addin') | Out-Null
} finally {
    $archive.Dispose()
}
Move-Item -LiteralPath $payloadZip -Destination $package -Force
Write-Output $package
