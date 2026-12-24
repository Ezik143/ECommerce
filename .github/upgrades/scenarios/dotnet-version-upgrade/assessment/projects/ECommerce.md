# ECommerce\ECommerce.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 110
- **Number of Files with Incidents**: 2
- **Lines of Code**: 7745
- **Estimated LOC to modify**: 10+ (at least 0.1% of the project)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["ECommerce.csproj"]
        MAIN["<b>📦&nbsp;ECommerce.csproj</b><br/><small>net9.0</small>"]
        click MAIN "../projects/ECommerce.md"
    end

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 1 | High - Require code changes |
| 🟡 Source Incompatible | 7 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 2 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 12234 |  |
| ***Total APIs Analyzed*** | ***12244*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Authentication.JwtBearer | 9.0.0 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.OpenApi | 9.0.16 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Design | 9.0.16 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Tools | 9.0.16 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| Npgsql.EntityFrameworkCore.PostgreSQL | 9.0.4 | 10.0.4 | 🟡 Potential | NuGet package upgrade is recommended. Moves with Microsoft.EntityFrameworkCore 10.x. |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

