$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
$AssetsDir = Join-Path $Root "assets"
$DistDir = Join-Path $Root "dist"
$IconPath = Join-Path $AssetsDir "app.ico"
$BgImagePath = Join-Path $AssetsDir "tajmahal_bg.jpg"
$TakbirAudioPath = Join-Path $AssetsDir "takbir.mp3"
$ExePath = Join-Path $DistDir "AlarmSholat.exe"
$SetupExePath = Join-Path $DistDir "AlarmSholat-Setup.exe"
$ManifestPath = Join-Path $Root "src\app.manifest"
$CscPath = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (-not (Test-Path $CscPath)) {
    Write-Error "Compiler .NET Framework csc.exe tidak ditemukan di: $CscPath"
    exit 1
}

if (-not (Test-Path $AssetsDir)) { New-Item -ItemType Directory -Path $AssetsDir | Out-Null }
if (-not (Test-Path $DistDir)) { New-Item -ItemType Directory -Path $DistDir | Out-Null }

Write-Host "Membuat ikon aplikasi ($IconPath)..." -ForegroundColor Cyan
Add-Type -AssemblyName System.Drawing

function New-RoundedRectPath([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $d = $r * 2.0
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}

$size = 64
$bmp = New-Object System.Drawing.Bitmap($size, $size)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.Clear([System.Drawing.Color]::Transparent)

$pad = 2.5
$dim = $size - ($pad * 2.0)
$bgPath = New-RoundedRectPath $pad $pad $dim $dim 15.0
$bgRect = New-Object System.Drawing.RectangleF(0, 0, $size, $size)
$bgBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
    $bgRect,
    [System.Drawing.Color]::FromArgb(16, 185, 129),
    [System.Drawing.Color]::FromArgb(6, 78, 59),
    [System.Drawing.Drawing2D.LinearGradientMode]::ForwardDiagonal
)
$g.FillPath($bgBrush, $bgPath)

$borderPath = New-RoundedRectPath ($pad + 0.5) ($pad + 0.5) ($dim - 1.0) ($dim - 1.0) 14.5
$borderPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(120, 245, 158, 11), 2.5)
$g.DrawPath($borderPen, $borderPath)

$moonSize = $size * 0.58
$moonX = $size * 0.19
$moonY = $size * 0.21
$outerPath = New-Object System.Drawing.Drawing2D.GraphicsPath
$outerPath.AddEllipse([float]$moonX, [float]$moonY, [float]$moonSize, [float]$moonSize)
$innerPath = New-Object System.Drawing.Drawing2D.GraphicsPath
$innerPath.AddEllipse([float]($moonX + $moonSize * 0.28), [float]($moonY - $moonSize * 0.08), [float]($moonSize * 0.88), [float]($moonSize * 0.90))
$moonRegion = New-Object System.Drawing.Region($outerPath)
$moonRegion.Exclude($innerPath)
$goldBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(251, 191, 36))
$g.FillRegion($goldBrush, $moonRegion)

$cx = $size * 0.67
$cy = $size * 0.34
$rOuter = $size * 0.12
$rInner = $size * 0.042
$pts = New-Object 'System.Drawing.PointF[]' 8
for ($i = 0; $i -lt 8; $i++) {
    $angle = ($i * [Math]::PI / 4.0) - ([Math]::PI / 2.0)
    if (($i % 2) -eq 0) { $r = $rOuter } else { $r = $rInner }
    $pts[$i] = New-Object System.Drawing.PointF([float]($cx + [Math]::Cos($angle) * $r), [float]($cy + [Math]::Sin($angle) * $r))
}
$starBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(254, 243, 199))
$g.FillPolygon($starBrush, $pts)

$pngMs = New-Object System.IO.MemoryStream
$bmp.Save($pngMs, [System.Drawing.Imaging.ImageFormat]::Png)
$pngBytes = $pngMs.ToArray()

# Write PNG-in-ICO header + payload
$icoFs = [System.IO.File]::Create($IconPath)
$bw = New-Object System.IO.BinaryWriter($icoFs)
$bw.Write([uint16]0)   # Reserved
$bw.Write([uint16]1)   # Type: Icon
$bw.Write([uint16]1)   # Count: 1 image
$bw.Write([byte]64)    # Width
$bw.Write([byte]64)    # Height
$bw.Write([byte]0)     # Color count
$bw.Write([byte]0)     # Reserved
$bw.Write([uint16]1)   # Planes
$bw.Write([uint16]32)  # Bit count
$bw.Write([uint32]$pngBytes.Length) # Image size
$bw.Write([uint32]22)  # Image offset (6 + 16)
$bw.Write($pngBytes)
$bw.Close()
$icoFs.Close()

$pngMs.Dispose()
$starBrush.Dispose()
$goldBrush.Dispose()
$moonRegion.Dispose()
$innerPath.Dispose()
$outerPath.Dispose()
$borderPen.Dispose()
$borderPath.Dispose()
$bgBrush.Dispose()
$bgPath.Dispose()
$g.Dispose()
$bmp.Dispose()

Write-Host "Mengompilasi AlarmSholat.exe dengan csc.exe..." -ForegroundColor Cyan
$sourceFiles = Get-ChildItem -Path (Join-Path $Root "src") -Filter "*.cs" -Recurse | ForEach-Object { $_.FullName }

$cscArgs = @(
    "/target:winexe",
    "/optimize+",
    "/nologo",
    "/codepage:65001",
    "/out:$ExePath",
    "/win32icon:$IconPath",
    "/win32manifest:$ManifestPath",
    "/r:System.dll",
    "/r:System.Core.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "/r:System.Runtime.Serialization.dll",
    "/r:System.Xml.dll"
)
if (Test-Path $BgImagePath) {
    $cscArgs += "/resource:$BgImagePath,AlarmSholat.tajmahal_bg.jpg"
}
if (Test-Path $TakbirAudioPath) {
    $cscArgs += "/resource:$TakbirAudioPath,AlarmSholat.takbir.mp3"
}
$cscArgs += $sourceFiles

& $CscPath $cscArgs
if ($LASTEXITCODE -ne 0) {
    Write-Error "Kompilasi gagal dengan kode keluar $LASTEXITCODE"
    exit $LASTEXITCODE
}

Write-Host "Mengompilasi installer AlarmSholat-Setup.exe..." -ForegroundColor Cyan
$setupSources = @(
    (Join-Path $Root "installer\SetupProgram.cs"),
    (Join-Path $Root "src\UI\UiScale.cs"),
    (Join-Path $Root "src\Services\DwmHelper.cs"),
    (Join-Path $Root "src\Services\IconHelper.cs")
)
$setupArgs = @(
    "/target:winexe",
    "/optimize+",
    "/nologo",
    "/codepage:65001",
    "/out:$SetupExePath",
    "/win32icon:$IconPath",
    "/win32manifest:$ManifestPath",
    "/resource:$ExePath,AlarmSholatSetup.AlarmSholat.exe",
    "/r:System.dll",
    "/r:System.Core.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll"
) + $setupSources

& $CscPath $setupArgs
if ($LASTEXITCODE -ne 0) {
    Write-Error "Kompilasi installer gagal dengan kode keluar $LASTEXITCODE"
    exit $LASTEXITCODE
}

$fileInfo = Get-Item $ExePath
$sizeKb = [Math]::Round($fileInfo.Length / 1024.0, 1)
$setupInfo = Get-Item $SetupExePath
$setupSizeKb = [Math]::Round($setupInfo.Length / 1024.0, 1)
Write-Host ""
Write-Host "Build BERHASIL!" -ForegroundColor Green
Write-Host "Aplikasi : $($fileInfo.FullName) ($sizeKb KB)"
Write-Host "Installer: $($setupInfo.FullName) ($setupSizeKb KB)"
