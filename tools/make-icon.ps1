# Generates app.ico (multi-size PNG-compressed icon) — Concept A: 鼠标机身 + 译
$ErrorActionPreference = 'Stop'
[System.Reflection.Assembly]::LoadWithPartialName('System.Drawing') | Out-Null

$outIco = Join-Path $PSScriptRoot '..\app.ico'
$FONT = 'Microsoft YaHei'

function New-RoundedRectPath([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $r * 2
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}

function Draw-Icon([System.Drawing.Graphics]$g, [int]$size) {
    $s = $size / 256.0
    $lineW = [Math]::Max(1.0, 3.0 * $s)

    # 背景：圆角方块 + 蓝紫渐变
    $rect = New-Object System.Drawing.RectangleF(0, 0, $size, $size)
    $bp = New-RoundedRectPath 0 0 $size $size ($size * 0.22)
    $bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush($rect, [System.Drawing.Color]::FromArgb(255, 77, 107, 254), [System.Drawing.Color]::FromArgb(255, 43, 88, 235), 45.0)
    $g.FillPath($bg, $bp)
    $bg.Dispose(); $bp.Dispose()

    # 鼠标机身（俯视）：椭圆 + 左右键分隔线 + 滚轮
    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 201, 205, 212), $lineW)
    $g.FillEllipse([System.Drawing.Brushes]::White, (82 * $s), (62 * $s), (92 * $s), (132 * $s))
    $g.DrawEllipse($pen, (82 * $s), (62 * $s), (92 * $s), (132 * $s))
    $g.DrawLine($pen, (128 * $s), (70 * $s), (128 * $s), (118 * $s))
    $wb = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 217, 220, 225))
    $wp = New-RoundedRectPath (104 * $s) (78 * $s) (48 * $s) (18 * $s) ([Math]::Max(1.0, 8 * $s))
    $g.FillPath($wb, $wp)
    $g.DrawPath($pen, $wp)
    $wb.Dispose(); $wp.Dispose(); $pen.Dispose()

    # 中央「译」字
    $font = New-Object System.Drawing.Font($FONT, [float](42 * $s), [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
    $sf = New-Object System.Drawing.StringFormat
    $sf.Alignment = [System.Drawing.StringAlignment]::Center
    $sf.LineAlignment = [System.Drawing.StringAlignment]::Center
    $tr = New-Object System.Drawing.RectangleF((82 * $s), (122 * $s), (92 * $s), (66 * $s))
    $tb = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 43, 63, 191))
    $g.DrawString([string][char]0x8BD1, $font, $tb, $tr, $sf)
    $font.Dispose(); $sf.Dispose(); $tb.Dispose()
}

$sizes = @(16, 24, 32, 48, 64, 128, 256)
$pngs = @()
foreach ($sz in $sizes) {
    $bmp = New-Object System.Drawing.Bitmap($sz, $sz, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    Draw-Icon $g $sz
    $g.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngs += ,([byte[]]$ms.ToArray())
    $ms.Dispose(); $bmp.Dispose()
}

$fs = [System.IO.File]::Create($outIco)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $sz = $sizes[$i]; $len = $pngs[$i].Length
    $w = if ($sz -ge 256) { 0 } else { $sz }
    $h = if ($sz -ge 256) { 0 } else { $sz }
    $bw.Write([byte]$w); $bw.Write([byte]$h); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([uint16]1); $bw.Write([uint16]32); $bw.Write([uint32]$len); $bw.Write([uint32]$offset)
    $offset += $len
}
foreach ($p in $pngs) { $bw.Write($p) }
$bw.Flush(); $bw.Dispose(); $fs.Dispose()
Write-Output "Wrote $outIco ($((Get-Item $outIco).Length) bytes, $($sizes.Count) sizes)"
