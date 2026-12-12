# Crops a region of a capture and scales it, to look at details:
#   powershell -NoProfile -ExecutionPolicy Bypass -File crop.ps1 <src.png> <dst.png> <x> <y> <w> <h> <scale>
# Coordinates are in the source image's pixels (the captures are 3840 x 2160).
param([string]$src, [string]$dst, [int]$x, [int]$y, [int]$w, [int]$h, [int]$scale)
Add-Type -AssemblyName System.Drawing
$img = [System.Drawing.Bitmap]::FromFile($src)
$out = New-Object System.Drawing.Bitmap ($w * $scale), ($h * $scale)
$g = [System.Drawing.Graphics]::FromImage($out)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.DrawImage($img, (New-Object System.Drawing.Rectangle 0, 0, ($w * $scale), ($h * $scale)), (New-Object System.Drawing.Rectangle $x, $y, $w, $h), [System.Drawing.GraphicsUnit]::Pixel)
$out.Save($dst)
$g.Dispose(); $out.Dispose(); $img.Dispose()
