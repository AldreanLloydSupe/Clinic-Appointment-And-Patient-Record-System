# 01-upgrade-mysqlconnector: Upgrade the vulnerable MySqlConnector reference

Update the direct `MySqlConnector` package reference in the WinForms project from 2.4.0 to the assessed stable version 3.0.0. The package is not centrally managed, and the assessment API diff reports no source-breaking public API changes; preserve existing application behavior and make no unrelated package or source changes.

## Research Findings

- **Project**: `Clinic-Appoinment And Patient-Record System/Clinic-Appoinment And Patient-Record System.csproj`
- **Target framework**: `net10.0-windows`; SDK-style WinForms project.
- **Package definition**: the only package reference is the project-level `MySqlConnector` 2.4.0 entry in the `.csproj`; `get_project_dependencies` found no Central Package Management or imported package version file.
- **Assessment**: `MySqlConnector` 3.0.0 is the unified newest compatible stable version; the 2.4.0 → 3.0.0 API diff reports no source-breaking public API changes and no version divergence.
- **Current vulnerability**: restore/build reports NU1902 for `MySqlConnector` 2.4.0, GHSA-473q-m89c-ghf8.
- **Existing workspace state**: unrelated deletions and an untracked `Database` directory are already present; preserve them exactly and leave all remediation edits uncommitted.
- **Validation**: the project contains many WinForms `.resx` resources, so use Visual Studio MSBuild for restore/build if required by the build tooling guidance. No test project was discovered.

**Done when**: The project references `MySqlConnector` 3.0.0; restore succeeds; the solution builds with no errors or warnings; applicable tests pass; vulnerability inspection no longer reports the known `MySqlConnector` warning; all upgrade edits remain uncommitted.
