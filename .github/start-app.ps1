# Starts the app, checks that it keeps running with a window, and takes a screenshot of it.
param([Parameter(Mandatory)] [string] $App, [Parameter(Mandatory)] [string] $Screenshot)
$ErrorActionPreference = 'Stop'

$process = Start-Process $App -PassThru
try {
    for ($i = 0; $i -lt 30 -and -not $process.HasExited -and $process.MainWindowHandle -eq 0; $i++) { Start-Sleep 1; $process.Refresh() }
    Start-Sleep 5

    Add-Type -AssemblyName System.Windows.Forms, System.Drawing
    $bounds = [System.Windows.Forms.SystemInformation]::VirtualScreen
    $bitmap = [System.Drawing.Bitmap]::new($bounds.Width, $bounds.Height)
    [System.Drawing.Graphics]::FromImage($bitmap).CopyFromScreen($bounds.Location, [System.Drawing.Point]::Empty, $bounds.Size)
    $bitmap.Save($Screenshot)

    $process.Refresh()
    if ($process.HasExited) {
        Get-WinEvent -FilterHashtable @{ LogName = 'Application'; Level = 2 } -MaxEvents 5 -ErrorAction SilentlyContinue | Format-List ProviderName, Message | Out-String | Write-Host
        throw "The app stopped with exit code $($process.ExitCode)."
    }
    if ($process.MainWindowTitle -ne 'Sudoku Teacher') { throw "The app does not show its window, but '$($process.MainWindowTitle)'." }
    Write-Host "The app shows the window '$($process.MainWindowTitle)'."
}
finally {
    if (-not $process.HasExited) { $process.Kill() }
}
