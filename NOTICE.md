# Origin and licence

This repository contains a MediaPortal 1.39 port of **File Explorer** by Andreas Groß, originally hosted in the MediaPortal plugins SVN at https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/File%20Explorer/.

The original project is licensed under the GNU General Public License version 2 (see `COPYING.txt`); these port changes are distributed under the same licence.

Changes for this port:
- target framework .NET Framework 4.7.2 and MediaPortal 1.39 references
- `CompatibleVersion` updated to 1.39.0.0; assembly/file version 1.7.0.999
- platform-conditioned Compression.dll entries (x86 native and x64 native) added to the clean MPE1 manifest
- Titan skin and language files included; manifest built with `InstallFiles` Sections
