# NuGet Package Upgrade

## Strategy
Update only the vulnerable direct package to the newest compatible stable version selected by assessment, preserve behavior, validate restore/build/tests, and leave changes uncommitted for review.

## Preferences
- **Flow Mode**: Automatic
- **Scope**: Solution `Clinic-Appoinment And Patient-Record System.slnx`
- **Package**: `MySqlConnector`
- **Version Policy**: Newest compatible stable version selected by assessment
- **Assessment Scan**: Quick by default; use full scan only if exact breaking-change locations are explicitly needed
- **Commit Strategy**: Manual
- **Existing Changes**: Preserve pending changes exactly; do not commit, stash, or undo
- **Push**: Never push

## Source Control
- **Source Branch**: main
- **Working Branch**: main
- **Commit Strategy**: Manual
- **Branch Sync**: Disabled

## Decisions
- Remediate only the package reported by NU1902: `MySqlConnector` 2.4.0 (GHSA-473q-m89c-ghf8).
- Assessment selected unified stable version `MySqlConnector` 3.0.0 across the single project.
- Central Package Management is not in use; update the project-level `PackageReference`.
- The 2.4.0 → 3.0.0 API diff reports no source-breaking public API changes; accept the assessment and let build validation surface any issue.
- Leave all code and workflow artifact edits uncommitted for user review.
- User subsequently requested committing and pushing changes; confirm whether the commit should include all current pending files or only the remediation artifacts before proceeding.

## Build Tool Decisions
- **Clinic-Appoinment And Patient-Record System.csproj**: Visual Studio MSBuild (`MSBuild.exe`) because the WinForms project contains many `.resx` resources.
