# 生成《鼠标翻译》5 款候选图标预览（256px PNG）+ 一张对比图
[System.Reflection.Assembly]::LoadWithPartialName('System.Drawing') | Out-Null
$ErrorActionPreference = 'Stop'

$outDir = Join-Path $PSScriptRoot '..\icon-previews'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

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

function Fill-RoundedRect([System.Drawing.Graphics]$g, [System.Drawing.Brush]$brush, [float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $p = New-RoundedRectPath $x $y $w $h $r
    $g.FillPath($brush, $p)
    $p.Dispose()
}

function Fill-Background([System.Drawing.Graphics]$g, [int]$size, [System.Drawing.Color]$c1, [System.Drawing.Color]$c2) {
    $rect = New-Object System.Drawing.RectangleF(0, 0, $size, $size)
    $p = New-RoundedRectPath 0 0 $size $size ($size * 0.22)
    $b = New-Object System.Drawing.Drawing2D.LinearGradientBrush($rect, $c1, $c2, 45.0)
    $g.FillPath($b, $p)
    $b.Dispose(); $p.Dispose()
}

function Draw-Text([System.Drawing.Graphics]$g, [string]$t, [float]$px, [System.Drawing.Brush]$brush, [float]$x, [float]$y, [float]$w, [float]$h) {
    $f = New-Object System.Drawing.Font($FONT, $px, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
    $sf = New-Object System.Drawing.StringFormat
    $sf.Alignment = [System.Drawing.StringAlignment]::Center
    $sf.LineAlignment = [System.Drawing.StringAlignment]::Center
    $rect = New-Object System.Drawing.RectangleF($x, $y, $w, $h)
    $g.DrawString($t, $f, $brush, $rect, $sf)
    $f.Dispose(); $sf.Dispose()
}

function Draw-MouseBody([System.Drawing.Graphics]$g, [System.Drawing.Color]$line, [bool]$withWheel = $true) {
    $white = [System.Drawing.Brushes]::White
    $pen = New-Object System.Drawing.Pen($line, 3)
    $g.FillEllipse($white, 82, 62, 92, 132)
    $g.DrawEllipse($pen, 82, 62, 92, 132)
    $g.DrawLine($pen, 128, 70, 128, 118)
    if ($withWheel) {
        $wb = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 217, 220, 225))
        Fill-RoundedRect $g $wb 104 78 48 18 8
        $wp = New-RoundedRectPath 104 78 48 18 8
        $g.DrawPath($pen, $wp)
        $wp.Dispose(); $wb.Dispose()
    }
    $pen.Dispose()
}

function Draw-Cursor([System.Drawing.Graphics]$g, [float]$ox, [float]$oy, [float]$s, [System.Drawing.Brush]$brush) {
    $cx = @(0, 0, 4, 6, 8, 6, 16)
    $cy = @(0, 17, 13, 19, 18, 12, 12)
    $poly = New-Object System.Drawing.PointF[] ($cx.Count)
    for ($i = 0; $i -lt $cx.Count; $i++) {
        $poly[$i] = New-Object System.Drawing.PointF (($ox + $cx[$i] * $s), ($oy + $cy[$i] * $s))
    }
    $g.FillPolygon($brush, $poly)
}

function Draw-Globe([System.Drawing.Graphics]$g, [float]$cx, [float]$cy, [float]$r, [System.Drawing.Color]$c) {
    $brush = New-Object System.Drawing.SolidBrush($c)
    $x = $cx - $r; $y = $cy - $r; $d = $r * 2
    $g.FillEllipse($brush, $x, $y, $d, $d)
    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, 2)
    $g.DrawLine($pen, $x, $cy, $x + $d, $cy)
    $hw = $r * 0.866
    $g.DrawLine($pen, $cx - $hw, $cy - $r * 0.5, $cx + $hw, $cy - $r * 0.5)
    $g.DrawLine($pen, $cx - $hw, $cy + $r * 0.5, $cx + $hw, $cy + $r * 0.5)
    $g.DrawEllipse($pen, $cx - $r * 0.66, $y, $r * 1.32, $d)
    $g.DrawEllipse($pen, $cx - $r * 0.33, $y, $r * 0.66, $d)
    $g.DrawLine($pen, $cx, $y, $cx, $y + $d)
    $pen.Dispose(); $brush.Dispose()
}

# ---- 5 款候选 ----
function Draw-A([System.Drawing.Graphics]$g) {
    Fill-Background $g 256 ([System.Drawing.Color]::FromArgb(255, 77, 107, 254)) ([System.Drawing.Color]::FromArgb(255, 43, 88, 235))
    Draw-MouseBody $g ([System.Drawing.Color]::FromArgb(255, 201, 205, 212))
    $b = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 43, 63, 191))
    Draw-Text $g ([string][char]0x8BD1) 42 $b 82 122 92 66
    $b.Dispose()
}

function Draw-B([System.Drawing.Graphics]$g) {
    Fill-Background $g 256 ([System.Drawing.Color]::FromArgb(255, 62, 123, 250)) ([System.Drawing.Color]::FromArgb(255, 29, 91, 224))
    $white = [System.Drawing.Brushes]::White
    Draw-Cursor $g 54 76 3.0 $white
    Fill-RoundedRect $g $white 150 96 88 60 16
    $tail = New-Object System.Drawing.PointF[] 3
    $tail[0] = New-Object System.Drawing.PointF(150, 112)
    $tail[1] = New-Object System.Drawing.PointF(150, 136)
    $tail[2] = New-Object System.Drawing.PointF(136, 124)
    $g.FillPolygon($white, $tail)
    $b = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 29, 91, 224))
    Draw-Text $g ('A' + [char]0x2192 + [char]0x6587) 20 $b 150 96 88 60
    $b.Dispose()
}

function Draw-C([System.Drawing.Graphics]$g) {
    Fill-Background $g 256 ([System.Drawing.Color]::FromArgb(255, 47, 191, 191)) ([System.Drawing.Color]::FromArgb(255, 26, 143, 160))
    Draw-MouseBody $g ([System.Drawing.Color]::FromArgb(255, 201, 205, 212))
    $b = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 26, 143, 160))
    Draw-Text $g 'A' 26 $b 82 92 46 40
    Draw-Text $g ([string][char]0x6587) 26 $b 128 92 46 40
    $b.Dispose()
}

function Draw-D([System.Drawing.Graphics]$g) {
    Fill-Background $g 256 ([System.Drawing.Color]::FromArgb(255, 30, 58, 138)) ([System.Drawing.Color]::FromArgb(255, 15, 35, 87))
    Draw-MouseBody $g ([System.Drawing.Color]::FromArgb(255, 201, 205, 212)) $false
    Draw-Globe $g 128 96 30 ([System.Drawing.Color]::FromArgb(255, 47, 111, 237))
}

function Draw-E([System.Drawing.Graphics]$g) {
    $solid = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 77, 107, 254))
    Fill-RoundedRect $g $solid 0 0 256 256 56
    $solid.Dispose()
    Draw-Text $g 'M' 130 ([System.Drawing.Brushes]::White) 24 36 180 150
    Draw-Cursor $g 214 36 1.4 ([System.Drawing.Brushes]::White)
}

# ---- 渲染 ----
$concepts = @(
    @{ key = 'A'; name = 'A  鼠标机身·译';   fn = ${function:Draw-A} },
    @{ key = 'B'; name = 'B  光标·气泡';     fn = ${function:Draw-B} },
    @{ key = 'C'; name = 'C  双键 A/文';     fn = ${function:Draw-C} },
    @{ key = 'D'; name = 'D  鼠标·地球';     fn = ${function:Draw-D} },
    @{ key = 'E'; name = 'E  M·光标';        fn = ${function:Draw-E} }
)

$previews = @()
foreach ($c in $concepts) {
    $bmp = New-Object System.Drawing.Bitmap(256, 256)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    & $c.fn $g
    $g.Dispose()
    $file = Join-Path $outDir ("preview-" + $c.key + ".png")
    $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    $previews += @{ key = $c.key; file = $file; name = $c.name }
    Write-Output "generated $file"
}

# ---- 对比图（3x2 网格 + 标签）----
$cell = 256; $labelH = 46; $pad = 24
$cols = 3; $rows = 2
$W = $cols * $cell + ($cols + 1) * $pad
$H = $rows * ($cell + $labelH) + ($rows + 1) * $pad
$sheet = New-Object System.Drawing.Bitmap($W, $H)
$sg = [System.Drawing.Graphics]::FromImage($sheet)
$sg.Clear([System.Drawing.Color]::White)
$labelBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 51, 51, 51))
for ($i = 0; $i -lt $concepts.Count; $i++) {
    $col = $i % $cols
    $row = [int][math]::Floor($i / $cols)
    $ix = $pad + $col * ($cell + $pad)
    $iy = $pad + $row * ($cell + $labelH + $pad)
    $icon = [System.Drawing.Image]::FromFile($previews[$i].file)
    $sg.DrawImage($icon, $ix, $iy, $cell, $cell)
    $icon.Dispose()
    Draw-Text $sg $previews[$i].name 22 $labelBrush $ix ($iy + $cell + 2) $cell $labelH
}
$labelBrush.Dispose(); $sg.Dispose()
$sheetFile = Join-Path $outDir 'preview-all.png'
$sheet.Save($sheetFile, [System.Drawing.Imaging.ImageFormat]::Png)
$sheet.Dispose()
Write-Output "generated $sheetFile"
Write-Output "DONE"
