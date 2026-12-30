# Orpheo's Curse | Check your Windows download

**COOL FRIEND | Windows x64 | Fan restoration 1.0.15**

**The 1.0.15 game EXE is unsigned.** Windows may show "Unknown publisher" or an [unrecognized app warning](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation). This page lets you check your copy before deciding whether to open it. It covers the main game EXE only. The separate updater is outside this review.

## Check your copy without opening the game

1. Extract the Windows ZIP. Leave the EXE closed.
2. Right-click the EXE and choose **Show more options** > **Scan with Microsoft Defender**, or scan it with your antivirus. [Microsoft's instructions](https://support.microsoft.com/en-gb/windows/experience/scan-an-item-with-windows-security) explain how to scan a single file. If your antivirus flags the file, stop and keep it closed. Leave your security protections on.
3. Open PowerShell in the extracted folder and run the built-in command below. You don't need to download any scripts from this repository.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Orpheos-Curse-1.0.15.exe
```

Compare the full hash with the EXE row below. Capitalization doesn't matter. To check the original ZIP instead, use its filename in the same command.

| Windows 1.0.15 file | Bytes | SHA-256 |
| --- | ---: | --- |
| `Orpheos-Curse-1.0.15.exe` | 3,938,461,503 | `a977591f77d9495e25e403c1524c449b0dec664eeee521ea487079a00079239a` |
| `Orpheos-Curse-1.0.15-Windows.zip` | 3,870,459,287 | `bdb7f9c9ae7154f4e042be61d71ae3532c62bdd84b2c6c09bb7cca547b50acf1` |

If the checksums differ, leave the file closed. Check the version, file type and whether the download finished. A matching hash tells you that your file matches the release recorded here. It cannot establish that a file is safe or verify who wrote it.

## What we checked on December 30, 2026

| Check | Result for the release above |
| --- | --- |
| Antivirus | Microsoft Defender reported no threats in a custom scan of the extracted EXE. Separate scans of the two exported pages and the three embedded WebView2 DLLs also reported no threats. |
| Windows signatures | PowerShell reported `NotSigned` for the game. It reported `Valid` with Microsoft Corporation as the signer for the embedded WebView2 Core, WinForms and Loader DLLs, version 1.0.2903.40. Those signatures cover only those DLLs. |
| Launcher source | We recompiled the launcher from the files here and compared it with the first 1,510,912 bytes of the game. The only differences were the compiler timestamp and module ID. |

These are checks we ran on our own release. A scanner can miss threats, especially in packed files. We haven't independently audited every part of the game. If you're unsure, leave it closed. To report a problem, include the filename, checksum and exact warning. Remove personal details and local paths from screenshots. Please keep game files out of public reports.

## What's in the EXE?

[Browse all 10,965 packaged files and their sizes](Package-index.txt) without downloading or opening the game. This is the exact directory stored inside the EXE. Each row gives a byte offset relative to the start of the data, the length in bytes and the internal filename. To find a file's starting byte in the EXE, add 1,510,912 to the first column.

| Part of the EXE | Size in bytes |
| --- | ---: |
| Windows launcher, embedded libraries and startup resources | 1,510,912 |
| Packed files, including the two HTML pages | 3,936,477,462 |
| File directory | 473,105 |
| Package footer | 24 |
| **Total** | **3,938,461,503** |

The directory lists the top-level entries in the package. It does not list code and assets embedded inside other files. Some entries have generic `.bin` names. File extensions alone can't tell you what a file contains.

## What runs on Windows

The EXE starts with a C# Windows Forms launcher. A package with 10,965 entries follows it. The launcher uses Microsoft Edge WebView2 to display two local HTML pages. The main page contains the JavaScript that implements gameplay. The other runs the Listening Room. You can inspect both from your copy with the steps below.

| File | What to look for |
| --- | --- |
| [Boot.cs](Boot.cs) | Single-instance handling, the local profile directory, and loading the bundled WebView2 components |
| [Disk.cs](Disk.cs) | Reading the appended package and handling local media requests, including partial reads |
| [Palace.cs](Palace.cs) | Navigation rules, WebView2 permissions, fullscreen controls, gallery image saves and the test harness |
| [Loading.cs](Loading.cs) | The progress bar and procedural medallion drawing shown while WebView2 starts |
| [game.manifest](game.manifest) | Windows compatibility, display scaling and the request to run with the current user’s privileges |
| [self-test.js](self-test.js) | The exact test script embedded in the launcher, used in self-test mode |

The launcher uses `%LOCALAPPDATA%\OrpheosPalace` for its WebView2 profile and loader. Its internal `https://palace.orpheo.invalid/` address maps to data inside the game. The request handler serves known local entries and rejects unknown paths. The gallery asks where to save a PNG. The optional self-test uses a temporary profile and writes a diagnostic log. Review logs for personal paths before sharing them.

## Inspect the packaged code

The HTML pages include inline media, fonts and game data. To read both pages exactly as shipped, use your own local copy of the 1.0.15 game. Review [Verify.ps1](Verify.ps1) first. Run the following from this repository’s root, adjusting the game path. Choose a new folder outside the repository for the private review copies.

```powershell
$game = 'C:\Games\Orpheos-Curse-1.0.15.exe'
.\Verify.ps1 -Game $game -ExportPages "$env:TEMP\Orpheo-1.0.15-review"
```

The script checks the entire file, package layout, launcher and both pages. It saves the original page bytes as `game.html.txt` and `listening-room.html.txt` for inspection in a text editor. It never starts the game. Omit `-ExportPages` to check the file without exporting anything. The internal name `Orpheos-Curse-0.9.11.html` is a legacy path. The page carries the 1.0.15 build number.

## Compare the launcher with a fresh compilation

On 64-bit Windows with the .NET Framework 4.x C# compiler, review [Compare-Launcher.ps1](Compare-Launcher.ps1), then run the following using the same game path.

```powershell
.\Verify.ps1 -Game $game -CompareLauncher
```

This recompiles the four C# files with the checked-in manifest and test script. It reuses the verified local game’s WebView2 1.0.2903.40 components, icon and background image as build inputs. It works in a temporary folder and removes its own scratch files. It does not execute the rebuilt launcher, download dependencies or modify the supplied game.

The release used the x64 .NET Framework compiler, version 14.8.10001.0. That compiler generates a fresh PE timestamp and module identifier on every build. The comparison checks the module ID against its generated type name, then ignores just the timestamp and the two representations of that ID in memory. All other launcher bytes must match. A different compiler or framework can change the result.

| Launcher check | SHA-256 |
| --- | --- |
| Original launcher prefix | `0a888475186a0002549d25cad4f2916c4f7775cb5be94b5f069d6835f4440524` |
| After normalizing compiler metadata | `137675d52ed0fbf6ea8b2f2535b4d53d7629c1b80ca4c8f5f789dac5de1976ef` |

This check covers the launcher. It reuses the packaged dependencies and does not rebuild the game data or independently audit WebView2. The repository alone cannot produce a playable game.

## Scope and rights

This is an unofficial, noncommercial fan project. It has no affiliation with or endorsement from Nickelodeon, Paramount or the original developers. The original game, characters, artwork, recordings, video, music and trademarks remain with their respective rights holders.

The source is available for inspection. No open-source license is granted. No additional permission to redistribute game content or third-party components is offered here. GitHub’s platform terms and rights provided by law still apply.
