<#
.SYNOPSIS
  编译流萤PC清理优化助手（Windows / .NET Framework）
.NOTES
  仅依赖 Windows 自带 .NET Framework 4.x 的 csc.exe。
#>
param(
    [string]$OutDir = (Join-Path $PSScriptRoot "out"),
    [string]$Configuration = "Release"
)
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$src = Join-Path $root "src\CleanMaster.cs"
$assets = Join-Path $root "assets"
$out = $OutDir
New-Item -ItemType Directory -Force -Path $out | Out-Null

# 资源目录：优先使用 assets/，否则生成占位资源
if (-not (Test-Path (Join-Path $assets "bg.jpg"))) {
    Write-Host "assets/ 不完整，生成占位资源..."
    & (Join-Path $PSScriptRoot "make-placeholders.ps1")
}

$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe" }
if (-not (Test-Path $csc)) { throw "找不到 csc.exe，请安装 .NET Framework 4.x" }

$refs = @(
    "/r:System.dll", "/r:System.Core.dll", "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll", "/r:System.Management.dll",
    "/r:Microsoft.VisualBasic.dll"
)
$res = @(
    "/resource:$assets\bg.jpg,bg.jpg",
    "/resource:$assets\chibi.png,chibi.png",
    "/resource:$assets\res\sfx.wav,sfx.wav",
    "/resource:$assets\res\line1.wav,line1.wav",
    "/resource:$assets\res\line2.wav,line2.wav",
    "/resource:$assets\res\line3.wav,line3.wav",
    "/resource:$assets\res\line4.wav,line4.wav",
    "/resource:$assets\fb_qr.jpg,fb_qr.jpg",
    "/resource:$assets\mb_anchors.json,mb_anchors.json"
)
for ($i = 0; $i -lt 12; $i++) {
    $n = "{0:D2}" -f $i
    $res += "/resource:$assets\mb_frames\asm_$n.jpg,mb_asm_$n.jpg"
    $res += "/resource:$assets\mb_frames\exp_$n.jpg,mb_exp_$n.jpg"
}
$exe = Join-Path $out "LiuyingCleanMaster.exe"
$icon = Join-Path $PSScriptRoot "app.ico"
$cscArgs = @("/nologo", "/target:winexe", "/out:$exe") + $refs + $res + $src
if (Test-Path $icon) { $cscArgs = @("/nologo", "/target:winexe", "/out:$exe", "/win32icon:$icon") + $refs + $res + $src }
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "编译失败 (exit $LASTEXITCODE)" }

# 写入管理员清单（需要 Windows SDK 的 mt.exe；没有则跳过）
$mt = Get-ChildItem "C:\Program Files (x86)\Microsoft SDKs\Windows" -Recurse -Filter mt.exe -ErrorAction SilentlyContinue | Select-Object -First 1
$manifest = Join-Path $PSScriptRoot "native.manifest"
if ($mt -and (Test-Path $manifest)) {
    & $mt.FullName -nologo -manifest $manifest -outputresource:"$exe;#1"
    Write-Host "已写入管理员清单"
} else {
    Write-Warning "未找到 mt.exe，跳过清单写入（正式发行版请安装 Windows SDK）"
}
Write-Host "构建完成：$exe"

