# Called by Verify.ps1. Valid for one specific release layout only.
[CmdletBinding()]
param([Parameter(Mandatory)] [byte[]] $Reference)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Get-Digest([byte[]] $Bytes) {
    $hash = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($hash.ComputeHash($Bytes)).Replace('-','').ToLowerInvariant() }
    finally { $hash.Dispose() }
}
if ($Reference.Length -ne 1510912 -or (Get-Digest $Reference) -cne '340f3929837337f0e267e62ec7fb10084c6c0517c70b63626aed180d4a8e34c1') {
    throw 'Expected the original 1.0.16 launcher bytes.'
}
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'Windows x64 .NET Framework C# compiler missing.' }
$src = $PSScriptRoot
$work = Join-Path ([IO.Path]::GetTempPath()) ('orpheo-review-' + [Guid]::NewGuid().ToString('N'))
[void](New-Item -ItemType Directory -Path $work)

function Copy-Resource([string] $Name, [int] $Start, [int] $Length, [string] $Hash) {
    $data = [byte[]]::new($Length)
    [Array]::Copy($Reference,$Start,$data,0,$Length)
    if ((Get-Digest $data) -cne $Hash) { throw "Resource mismatch in $Name" }
    [IO.File]::WriteAllBytes((Join-Path $work $Name),$data)
}

# The historical .NET Framework compiler generates a timestamp, a fresh
# module ID and an ASCII rendering of that same ID in a generated type name.
# Check that the two ID representations agree before excluding their values.
function Get-ComparableDigest([byte[]] $Image) {
    $copy = [byte[]]$Image.Clone()
    if ($copy.Length -ne 1510912 -or [BitConverter]::ToInt32($copy,60) -ne 128 -or
        [BitConverter]::ToUInt32($copy,128) -ne 0x4550 -or
        [Text.Encoding]::ASCII.GetString($copy,1306732,4) -cne 'BSJB' -or
        [Text.Encoding]::ASCII.GetString($copy,1306816,5) -cne '#GUID' -or
        [BitConverter]::ToInt32($copy,1306808) + 1306732 -ne 1330368 -or
        [BitConverter]::ToInt32($copy,1306812) -ne 16) { throw 'Compiler output has a different layout.' }
    $id = [Guid]::new([byte[]]$copy[1330368..1330383])
    $name = '<PrivateImplementationDetails>{' + $id.ToString('D').ToUpperInvariant() + '}'
    if ([Text.Encoding]::ASCII.GetString($copy,1317139,$name.Length) -cne $name) { throw 'Generated class and module IDs do not agree.' }
    [Array]::Clear($copy,136,4)
    [Array]::Clear($copy,1330368,16)
    [Array]::Clear($copy,1317170,36)
    return Get-Digest $copy
}

try {
    # Read fixed resources as data. Do not load the game assembly or invoke the game.
    Copy-Resource 'Microsoft.Web.WebView2.Core.dll' 19916 603712 '88a3b62f45225a811cdb85df6dfd95c2bff9a0e43e3b04f813b125eaca56cc9f'
    Copy-Resource 'Microsoft.Web.WebView2.WinForms.dll' 623636 38488 '29fc954c3fde1749817d158f3dd5ebe9efd3b3ce9708d86092fb1e9f023a1cb0'
    Copy-Resource 'WebView2Loader.dll' 662132 165968 '462b36fd1be6ca9f7563466a89e57c41ef4a4def3e0a84fa885d203aea4a3aaf'
    Copy-Resource 'wood.jpg' 849156 457575 'd498dc94904dec42a1036729c54550e537fabdb0f8900ad0a6bfd687153131ca'
    # Recreate the .ico directory from the seven image dimensions and resource sizes.
    $icons = @(@(16,1335688,879),@(24,1336568,1681),@(32,1338256,2762),@(48,1341024,5541),
               @(64,1346568,9507),@(128,1356080,34041),@(0,1390128,119413))
    $mem = [IO.MemoryStream]::new()
    $writer = [IO.BinaryWriter]::new($mem)
    try {
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]$icons.Count)
        $offset = 6 + 16 * $icons.Count
        foreach ($icon in $icons) {
            $writer.Write([byte]$icon[0])
            $writer.Write([byte]$icon[0])
            $writer.Write([uint16]0)
            $writer.Write([uint16]1)
            $writer.Write([uint16]32)
            $writer.Write([int]$icon[2])
            $writer.Write([int]$offset)
            $offset += $icon[2]
        }
        foreach ($icon in $icons) { $writer.Write($Reference,[int]$icon[1],[int]$icon[2]) }
        $writer.Flush()
        $ico = $mem.ToArray()
    } finally { $writer.Dispose(); $mem.Dispose() }
    if ((Get-Digest $ico) -cne '4ec4f5c4116960a4bad08f1bff1c94af4477871f966015c8d8ea6cfacfeb46da') { throw 'Icon mismatch.' }
    [IO.File]::WriteAllBytes((Join-Path $work 'palace.ico'),$ico)
    Push-Location -LiteralPath $work
    try {
        $options = @('/nologo','/noconfig','/codepage:65001','/optimize+','/target:winexe','/platform:x64',
            '/out:Palace.exe',"/win32manifest:$src\game.manifest",'/win32icon:palace.ico',
            '/r:System.dll','/r:System.Core.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll',
            '/r:Microsoft.Web.WebView2.Core.dll','/r:Microsoft.Web.WebView2.WinForms.dll',
            '/resource:Microsoft.Web.WebView2.Core.dll,WebCore','/resource:Microsoft.Web.WebView2.WinForms.dll,WebForms',
            '/resource:WebView2Loader.dll,Loader',"/resource:$src\self-test.js,test",'/resource:wood.jpg,wood',
            "$src\Boot.cs","$src\Disk.cs","$src\Palace.cs","$src\Loading.cs")
        & $compiler @options
        if ($LASTEXITCODE -ne 0) { throw 'Launcher compilation failed.' }
        $built = [IO.File]::ReadAllBytes((Join-Path $work 'Palace.exe'))
    } finally { Pop-Location }
    $expected = Get-ComparableDigest $Reference
    if ((Get-ComparableDigest $built) -cne $expected) { throw 'Rebuilt launcher differs. Check source files, compiler and framework version.' }
    Write-Output "Recompiled launcher matches except for compiler timestamp and module ID. Normalized SHA-256 $expected"
} finally {
    # Remove only scratch files created in this invocation's new, private folder.
    foreach ($file in 'Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll','WebView2Loader.dll','wood.jpg','palace.ico','Palace.exe') {
        [IO.File]::Delete((Join-Path $work $file))
    }
    [IO.Directory]::Delete($work,$false)
}
