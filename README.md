# File Explorer

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/File%20Explorer/
- Original author(s): Andreas Groß
- Licence: GNU General Public License v2.0 (see COPYING.txt).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Dual-pane file manager plugin for MediaPortal 1.39.

## Package

`dist/FileExplorer-1.7.2.0.mpe1` installs:

- `File Explorer.dll` and `Compression.dll` (x64 or x86 selected by platform condition) to `Plugins\Windows`
- `File Explorer.xml` to the MediaPortal config folder (`%Config%`)
- language strings to `Language\File Explorer`

Window layouts are maintained by the MediaPortal 1.39 skin projects; the package ships no skin files.

Install from MediaPortal Configuration via *Extensions -> File -> Install package*.

## Status

- Built against MediaPortal 1.39 with MSBuild: 0 errors; AnyCPU assembly version 1.7.0.999.
- `CompatibleVersion("1.39.0.0")`; `.NET Framework 4.7.2`; Compression DLLs for x86 and x64 are included and selected by `PlatformTarget_x86`/`PlatformTarget_x64`.
- MPE1 preflight: 21 files per architecture. On a stock 1.39 client 3 errors per architecture remain: `File Explorer.dll` references the optional plugin assemblies MP-TVSeries 4.5.1.764, MovingPictures 1.9.7.249 and Cornerstone 1.9.0.0. With those plugins installed the preflight passes; the references are weak-named, so the version differences resolve by simple name (MP-TVSeries 4.5.1.999, MovingPictures 1.9.0.x, Cornerstone 1.9.0.0).
- P1+P2 pass on clean x64 and x86 clients: `File Explorer.dll` 1.7.0.999 loads, localised strings are loaded, window 557311 renders on Titan (dual-pane `My Files` view, `Menu left`/`Menu right`, path footers, file sizes). Log errors: x64 0, x86 1 baseline (`FilterChecker` TsReader.ax).
- P3 pass on x64 and x86: fixture folder with two files; the first file is selected in the left pane, deleted through `Menu left` -> `Delete` and both Yes/No confirmations (`Trashbin=no`), while the second file remains. Final screenshots show only the remaining file.
- P4 pass on x64 and x86: installed in the full 1.39 integration clients (all P3-pass packages); all 9 selectable skin roots render Basic Home at 1952x1148 without skin render exceptions.
- x64 uses the native x64 `Compression.dll` (411,648 bytes); the x86 variant is conditioned for 32-bit clients.
- Not tested: exhaustive copy/move/rename/compress operations, drive-space labels and network share paths.

## Building

Open `File Explorer.sln` with .NET Framework 4.7.2 and MediaPortal 1.39 references. The compressor project is under `Compression/`.

## Licence

GPL-2.0; see `COPYING.txt`. Origin: MediaPortal plugins SVN `mp-plugins/trunk/plugins/File Explorer`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (FileExplorer, x64, 1920x1080):

| Skin | View | Screenshot |
| --- | --- | --- |
| Titan | Main window | ![FileExplorer - Titan - Main window](docs/screenshots/x64-Titan-main-01.png) |
| Titan | Interaction state | ![FileExplorer - Titan - Interaction state](docs/screenshots/x64-Titan-interact-02.png) |
