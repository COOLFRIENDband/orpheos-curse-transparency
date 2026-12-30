# Local, read-only inspection of the Windows 1.0.15 game. No network, no game launch.
[CmdletBinding()]
param(
    [Parameter(Mandatory, Position=0)] [string] $Game,
    [switch] $CompareLauncher,
    [string] $ExportPages
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$sha = [Security.Cryptography.SHA256]::Create()

function Test-Bytes([byte[]] $Bytes, [string] $Expected, [string] $Label) {
    $actual = [BitConverter]::ToString($sha.ComputeHash($Bytes)).Replace('-','').ToLowerInvariant()
    if ($actual -cne $Expected) { throw "$Label SHA-256 mismatch. Got $actual" }
}
function Read-Block([long] $Offset, [int] $Count) {
    $reader.BaseStream.Position = $Offset
    $data = $reader.ReadBytes($Count)
    if ($data.Length -ne $Count) { throw "Short read at $Offset" }
    return ,$data
}
function Write-PrivateFile([string] $Path, [byte[]] $Data) {
    $out = [IO.File]::Open($Path, 'CreateNew', 'Write', 'None')
    try { $out.Write($Data, 0, $Data.Length) } finally { $out.Dispose() }
}

$exe = (Get-Item -LiteralPath $Game -ErrorAction Stop).FullName
$reader = [IO.BinaryReader]::new([IO.File]::Open($exe,'Open','Read','Read'))
try {
    $inputFile = $reader.BaseStream
    if ($inputFile.Length -ne 3938461503L) { throw 'Expected the extracted 1.0.15 Windows game (3,938,461,503 bytes). Check the version and file type.' }
    $actual = [BitConverter]::ToString($sha.ComputeHash($inputFile)).Replace('-','').ToLowerInvariant()
    if ($actual -cne 'a977591f77d9495e25e403c1524c449b0dec664eeee521ea487079a00079239a') {
        throw "The file differs from the 1.0.15 release. SHA-256 is $actual"
    }
    Write-Output "Game matches Windows 1.0.15. SHA-256 $actual"
    $footer = Read-Block ($inputFile.Length - 24) 24
    $bytes = [BitConverter]::ToInt64($footer,8)
    $table = [BitConverter]::ToInt64($footer,16)
    $head = $inputFile.Length - 24 - $table - $bytes
    if ([Text.Encoding]::ASCII.GetString($footer,0,8) -cne 'ORPHPAK1' -or $head -ne 1510912 -or $table -ne 473105) {
        throw 'Unexpected game package layout.'
    }
    $shell = Read-Block 0 $head
    Test-Bytes $shell '0a888475186a0002549d25cad4f2916c4f7775cb5be94b5f069d6835f4440524' 'Launcher'
    $directory = [Text.Encoding]::ASCII.GetString((Read-Block ($head + $bytes) $table))
    $entries = [Collections.Hashtable]::new([StringComparer]::Ordinal)
    $next = 0L
    foreach ($row in $directory.TrimEnd([char]10).Split([char]10)) {
        $fields = $row.Split([char]9)
        if ($fields.Count -ne 3 -or $entries.ContainsKey($fields[2]) -or [long]$fields[0] -ne $next -or [long]$fields[1] -lt 1) { throw "Invalid index row at $next." }
        $entries[$fields[2]] = @(($head + $next), [int]$fields[1])
        $next += [long]$fields[1]
    }
    if ($next -ne $bytes -or $entries.Count -ne 10965) { throw 'Unexpected package size or entry count.' }
    Write-Output "Launcher matches. Found $($entries.Count) packed entries."
    # Only the two fixed, known HTML pages are eligible for export. Never use an archive name as a filesystem path.
    $pages = @(
        @('Orpheos-Curse-0.9.11.html','game.html.txt','4e343196e232c8d9c9ca495b3c80642b5d788ab3a3c9cd288ffef2de1acd7ece'),
        @('Music/index.html','listening-room.html.txt','f6193ad8cd4513aa81ba09395b0f98376514e7a455247455c6285082c09d0040')
    )
    if ($ExportPages) {
        if (Test-Path -LiteralPath $ExportPages) { throw 'Choose a new local directory for the two private review copies.' }
        $outDir = (New-Item -ItemType Directory -Path $ExportPages).FullName
    }
    foreach ($page in $pages) {
        $entry = $entries[$page[0]]
        $raw = Read-Block $entry[0] $entry[1]
        Test-Bytes $raw $page[2] $page[0]
        Write-Output "$($page[0]) matches. SHA-256 $($page[2])"
        if ($ExportPages) { Write-PrivateFile (Join-Path $outDir $page[1]) $raw }
    }
    if ($ExportPages) { Write-Output 'Both pages include media. Keep these text copies private.' }
} finally {
    $reader.Dispose()
    $sha.Dispose()
}

if ($CompareLauncher) {
    & (Join-Path $PSScriptRoot 'Compare-Launcher.ps1') -Reference $shell
}
