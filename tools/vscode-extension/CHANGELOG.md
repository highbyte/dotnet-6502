# Changelog

All notable changes to the **6502 Debugger for dotnet-6502** VSCode extension will be documented here.

## [Unreleased]

## [0.4.3] - 2026-12-21
Add the missing Marketplace changelog entry for 0.4.2.

## [0.4.2] - 2026-12-21
Verify Trusted Publishing for the VS Code Marketplace without changing debugger behavior.

## [0.4.1] - 2026-11-30
Find locally built .NET 11 emulators when launching a debug session.
Fix dependency security advisories and require Node.js 22 or later to build and package the extension.

## [0.4.0] - 2026-09-28
Show the emulated system's own values next to the CPU registers: on a C64 the VIC-II raster position (`RASTER`, `CYCLE`, `FRAMECYCLE`, `FRAME`) in a Variables scope, on hover and in breakpoint conditions. New Debug Console commands `run until <condition>` and, on a C64, `run raster <line> [cycle]` continue execution to a condition or raster position regardless of address.

## [0.3.3] - 2026-07-03
Bump Node module dependencies to fix security advisories (undici CVE-2026-6734, CVE-2026-9697, CVE-2026-9679, CVE-2026-9678; form-data CVE-2026-12143; markdown-it CVE-2026-48988).

## [0.3.2] - 2026-06-10
Bump Node module dependencies to fix security advisories.

## [0.3.1] - 2026-06-10
Update documentation links to the reorganized documentation site.

## [0.3.0] - 2026-05-23
Grouped all commands under a `DotNet 6502 Debugger` category in the Command Palette, and disambiguated the two previously identical `Generate Launch Config for C64 emulator` entries into `… from .asm source` and `… from .prg binary` variants.

## [0.2.4] - 2026-05-13
Bump Node module dependencies.

## [0.2.3] - 2026-05-02
Update documentation.

## [0.2.1] - 2026-04-30
Fixes remote debugging so it works with source.

## [0.2.0] - 2026-04-24
New setting `debugHost` for attaching to emulator running on other computer. Currently disassembly debug only (without source).

## [0.1.6] - 2026-04-17
Docs link changed.

## [0.1.5] - 2026-04-03
Logo changed.

## [0.1.4] - 2026-03-29
Meta-data changed.

## [0.1.3] - 2026-03-29
Logo changed.

## [0.1.2] - 2026-03-28
No extension change, release workflow updated.

## [0.1.1] - 2026-03-28

### Changed
- First automated release via GitHub workflow
- Tweaks to README.md and extensions .vsix contents.
 
## [0.1.0] - 2026-03-27

### Added
- Initial release of the VSCode extension
- Debug adapter integration for debugging 6502 assembly programs using the dotnet-6502 emulator
- Support for launch (minimal and emulator modes) and attach debug configurations
- Source-level debugging for ca65 `.dbg` files, including multi-component `.dbg` file merging
- Memory viewer panel during debug sessions
- Jump to Line (Set PC) command via editor line number context menu
- Auto-detection of program file from pre-launch task output
- Skip-over-interrupt support when stepping (IRQ/NMI handlers)
- Generate build task and launch config commands via explorer context menu for `.asm` and `.prg` files
- Assembly language configuration for `.asm` files (syntax, breakpoints)
- Dependency checking for cc65 and dotnet-6502 executables in PATH, with install instructions
