# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.8] - 2026-12-13

### Changed

- Stamp Core.UI pack version from Desktop in GHA so MaksIT.Core.UI publishes on the 0.1.x line with Core.Desktop.


## [0.1.7] - 2026-12-13

### Changed

- Republish Core.UI/Desktop after Core 1.6.19; restore nuget.org package visibility for the 0.1.x line.


## [0.1.6] - 2026-12-09

### Changed

- Single version carrier layout; strip secondary Version stamps and keep Chart/.env placeholders.


## [0.1.5] - 2026-12-09

### Changed

- Single version carrier layout; strip secondary Version stamps and keep Chart/.env placeholders.


## [0.1.4] - 2026-12-08

### Changed

- Sync RepoUtils 2.0 catalog schema (secretProviders, registry catalogs, BGP subnet+hostOctet).


## [0.1.3] - 2026-12-05

### Changed

- Align MaksIT.Core.UI Version with Desktop; bump both packages after multi-csproj version fix.


## [0.1.2] - 2026-12-05

### Changed

- Patch release after RepoUtils sync; keep Desktop/UI packages aligned.


## [0.1.1] - 2026-10-27

### Changed

- **MaksIT.Core.UI:** Avalonia and Avalonia.Desktop 12.1.2 -> 12.1.4.
- Release packs both libraries for the GitHub release; nuget.org publish uses GitHub Actions Trusted Publishing instead of local `DotNetNuGet`.

### Fixed

- Sync RepoUtils release engine (`-InstallOnly` / Helm install helpers) and bump test packages (xunit.v3, coverlet.MTP).

## [0.1.0] - 2026-10-10

### Added

- **MaksIT.Core.Desktop:** crash-report text and log files, What's New markdown parsing, and screenshot-tour command-line flags (`--screenshots`, `--views`, `--settle-ms`).
- **MaksIT.Core.UI:** Avalonia windows for About, What's New, logs, and the crash dialog, plus screenshot capture. Depends on MaksIT.Core.Desktop at the same version.
- Release uses RepoUtils: pack and push each library, then attach both packages to the GitHub release.







