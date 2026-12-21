# Run from a local copy of this repository. Requires a writable, closed Windows Mono build.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$GameDir,
    [switch]$Uninstall
)
$ErrorActionPreference = 'Stop'
$game = (Resolve-Path -LiteralPath $GameDir).Path
$data = Join-Path $game 'SimplePlanes_Data'
$managed = Join-Path $data 'Managed'
$assembly = 'Takeoff.FlightSchool'
$dll = Join-Path $managed "$assembly.dll"
$source = Join-Path $PSScriptRoot "dist/$assembly.dll"
$scripts = Join-Path $data 'ScriptingAssemblies.json'
$runtime = Join-Path $data 'RuntimeInitializeOnLoads.json'
$backup = Join-Path $game 'TakeoffBackup'
if (Get-Process -Name SimplePlanes -ErrorAction SilentlyContinue) { throw 'Close SimplePlanes before changing the plugin.' }
foreach ($file in @($scripts, $runtime, (Join-Path $managed 'Jundroo.SimplePlanes.ModTools.dll'), (Join-Path $managed 'Assembly-CSharp.dll'))) {
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Expected Windows Mono installation. Missing $file" }
}
$encoding = New-Object System.Text.UTF8Encoding($false)
$scriptBytes = [IO.File]::ReadAllBytes($scripts)
$runtimeBytes = [IO.File]::ReadAllBytes($runtime)
$index = Get-Content -LiteralPath $scripts -Raw -Encoding UTF8 | ConvertFrom-Json
$initializers = Get-Content -LiteralPath $runtime -Raw -Encoding UTF8 | ConvertFrom-Json
if (!$index.names -or !$initializers.root -or $index.names.Count -ne $index.types.Count) {
    throw 'Unity registry format is not supported.'
}
$registered = [array]::IndexOf($index.names, "$assembly.dll")
$hooks = @($initializers.root | Where-Object { $_.assemblyName -eq $assembly })
if (($registered -ge 0) -ne ($hooks.Count -eq 1) -or $hooks.Count -gt 1) { throw 'Inconsistent takeoff-educational-game registration. Check the registry files.' }
if ($Uninstall -and $registered -lt 0) { Write-Output 'takeoff-educational-game is not installed.'; return }
if (!$Uninstall -and $registered -lt 0 -and (Test-Path -LiteralPath $dll)) { throw 'A DLL with this name already exists without a registration.' }
$old = if (Test-Path -LiteralPath $dll) { [IO.File]::ReadAllBytes($dll) }
if (!$Uninstall) {
    if (!(Test-Path -LiteralPath $source -PathType Leaf)) { throw 'Missing dist/Takeoff.FlightSchool.dll. Build the project first.' }
    if ([Reflection.AssemblyName]::GetAssemblyName($source).Name -ne $assembly) { throw 'Unexpected plugin assembly name.' }
}
$snapshot = Join-Path $backup ([guid]::NewGuid().ToString('N'))
New-Item -Path $snapshot -ItemType Directory -Force | Out-Null
Copy-Item -LiteralPath $scripts,$runtime -Destination $snapshot
if ($old) { Copy-Item -LiteralPath $dll -Destination $snapshot }
if ($Uninstall) {
    $keep = @(0..($index.names.Count-1) | Where-Object { $_ -ne $registered })
    $index.names = @($index.names[$keep])
    $index.types = @($index.types[$keep])
    $initializers.root = @($initializers.root | Where-Object { $_.assemblyName -ne $assembly })
} elseif ($registered -lt 0) {
    $index.names += "$assembly.dll"
    $index.types += 16
    $initializers.root += [PSCustomObject]@{ assemblyName=$assembly; nameSpace='Takeoff'; className='SchoolHost'; methodName='Initialize'; loadTypes=0; isUnityClass=$false }
}
try {
    if (!$Uninstall) { Copy-Item -LiteralPath $source -Destination $dll -Force }
    if ($Uninstall -or $registered -lt 0) {
        [IO.File]::WriteAllText($scripts, ($index | ConvertTo-Json -Depth 50 -Compress), $encoding)
        [IO.File]::WriteAllText($runtime, ($initializers | ConvertTo-Json -Depth 50 -Compress), $encoding)
    }
    if ($Uninstall -and $old) { Remove-Item -LiteralPath $dll }
} catch {
    [IO.File]::WriteAllBytes($scripts, $scriptBytes)
    [IO.File]::WriteAllBytes($runtime, $runtimeBytes)
    if ($old) { [IO.File]::WriteAllBytes($dll, [byte[]]$old) }
    elseif (Test-Path -LiteralPath $dll) { Remove-Item -LiteralPath $dll }
    throw
}
if ($Uninstall) { Write-Output 'takeoff-educational-game removed.' } else { Write-Output 'Installed. Open takeoff-educational-game from the main menu.' }
Write-Output "Backup saved at $snapshot"
