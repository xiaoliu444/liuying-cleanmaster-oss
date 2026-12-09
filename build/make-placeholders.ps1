# 生成占位资源（不包含第三方美术/音频素材），用于编译与 CI
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$assets = Join-Path $root "assets"
New-Item -ItemType Directory -Force -Path $assets, (Join-Path $assets "res"), (Join-Path $assets "mb_frames") | Out-Null
Add-Type -AssemblyName System.Drawing

function New-BoxedImage([string]$path, [int]$w, [int]$h, [string]$text) {
    $bmp = New-Object System.Drawing.Bitmap($w, $h)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::FromArgb(18, 26, 48))
    $br = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(56, 96, 170))
    $g.FillEllipse($br, [int]($w*0.3), [int]($h*0.3), [int]($w*0.4), [int]($h*0.4))
    $f = New-Object System.Drawing.Font("Microsoft YaHei", 20, [System.Drawing.FontStyle]::Bold)
    $g.DrawString($text, $f, [System.Drawing.Brushes]::White, 20, 20)
    $g.Dispose()
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Jpeg)
    $bmp.Dispose()
}
New-BoxedImage (Join-Path $assets "bg.jpg") 1920 1080 "PLACEHOLDER BACKGROUND"
New-BoxedImage (Join-Path $assets "chibi.png") 420 520 "PLACEHOLDER CHIBI" 
New-BoxedImage (Join-Path $assets "fb_qr.jpg") 300 300 "PLACEHOLDER QR"
for ($i=0; $i -lt 12; $i++) {
    $n = "{0:D2}" -f $i
    New-BoxedImage (Join-Path $assets "mb_frames\asm_$n.jpg") 1280 800 "BOARD FRAME $n"
    New-BoxedImage (Join-Path $assets "mb_frames\exp_$n.jpg") 1280 800 "BOARD EXPLODE $n"
}
# 静音 WAV（1 秒，8kHz 16bit 单声道）
function New-SilentWav([string]$path, [int]$seconds = 1) {
    $sampleRate = 8000; $channels = 1; $bits = 16
    $dataLen = $sampleRate * $seconds * ($bits / 8)
    $fs = [System.IO.File]::Create($path)
    $bw = New-Object System.IO.BinaryWriter($fs)
    $bw.Write([Text.Encoding]::ASCII.GetBytes("RIFF")); $bw.Write([int](36 + $dataLen))
    $bw.Write([Text.Encoding]::ASCII.GetBytes("WAVEfmt ")); $bw.Write([int]16)
    $bw.Write([int16]1); $bw.Write([int16]$channels); $bw.Write([int]$sampleRate)
    $bw.Write([int]($sampleRate*$channels*$bits/8)); $bw.Write([int16]($channels*$bits/8)); $bw.Write([int16]$bits)
    $bw.Write([Text.Encoding]::ASCII.GetBytes("data")); $bw.Write([int]$dataLen)
    $bw.Write((New-Object byte[] $dataLen)); $bw.Close(); $fs.Close()
}
New-SilentWav (Join-Path $assets "res\sfx.wav")
New-SilentWav (Join-Path $assets "res\line1.wav")
New-SilentWav (Join-Path $assets "res\line2.wav")
New-SilentWav (Join-Path $assets "res\line3.wav")
New-SilentWav (Join-Path $assets "res\line4.wav")
# 主板锚点占位
'{"asm":[],"exp":[]}' | Out-File -Encoding utf8 (Join-Path $assets "mb_anchors.json")
Write-Host "占位资源已生成：$assets"
