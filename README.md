# File Explorer

Dual-pane file manager plugin for MediaPortal 1.39 with Titan skin support.

## Package

`dist/FileExplorer-1.7.0.999.mpe1` (1,299,194 bytes; 21 files for the active platform) installs:

- `File Explorer.dll` and `Compression.dll` (x64 or x86 selected by platform condition) to `Plugins\Windows`
- `File Explorer.xml` to the MediaPortal config folder (`%Config%`)
- Titan skin XML/media to `Skin\Titan`
- Default/DefaultWide skin files and language strings to `Skin\...` and `Language\File Explorer`

Install from MediaPortal Configuration via *Extensions -> File -> Install package*.

## Status

- Built against MediaPortal 1.39 with MSBuild: 0 errors; AnyCPU assembly version 1.7.0.999.
- `CompatibleVersion("1.39.0.0")`; `.NET Framework 4.7.2`; Compression DLLs for x86 and x64 are included and selected by `PlatformTarget_x86`/`PlatformTarget_x64`.
- MPE1 static preflight: PASS (21 files for x64 after applying platform conditions).
- Portable x64 client smoke: PASS; plugin loaded as 1.7.0.999, localised strings loaded, process/window loaded without errors.
- x64 Titan window test: `FileExplorer.FileExplorer` initializes and renders the dual-pane `Files` view with left/right menu buttons, `C:\` folder listings, path footers and page counters (`1/4`); no error dialog or initialization exception.
- x64 uses the native x64 `Compression.dll` (411,648 bytes); the x86 variant is conditioned for 32-bit clients.
- Not tested: exhaustive copy/move/delete/compression operations and 32-bit runtime (x86 client smoke not completed).

## Building

Open `File Explorer.sln` with .NET Framework 4.7.2 and MediaPortal 1.39 references. The compressor project is under `Compression/`.

## Licence

GPL-2.0; see `COPYING.txt`. Origin: MediaPortal plugins SVN `mp-plugins/trunk/plugins/File Explorer`.
