# NuGet Package Upgrade Plan

## Overview

**Target**: Remediate the `MySqlConnector` NU1902 vulnerability in the .NET 10 WinForms solution.
**Scope**: One WinForms project with one affected direct package reference.

## Tasks

### 01-upgrade-mysqlconnector: Upgrade the vulnerable MySqlConnector reference

Update the direct `MySqlConnector` package reference in the WinForms project from 2.4.0 to the assessed stable version 3.0.0. The package is not centrally managed, and the assessment API diff reports no source-breaking public API changes; preserve existing application behavior and make no unrelated package or source changes.

**Done when**: The project references `MySqlConnector` 3.0.0; restore succeeds; the solution builds with no errors or warnings; applicable tests pass; vulnerability inspection no longer reports the known `MySqlConnector` warning; all upgrade edits remain uncommitted.
