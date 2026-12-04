---
title: Installation
---

# Installation

Tickwright is four NuGet packages. Install only what you use: each package brings in the ones it depends on.

| Package | Install | Brings in |
| --- | --- | --- |
| [Tickwright.Core](https://www.nuget.org/packages/Tickwright.Core) | `dotnet add package Tickwright.Core --prerelease` | nothing |
| [Tickwright.Authority](https://www.nuget.org/packages/Tickwright.Authority) | `dotnet add package Tickwright.Authority --prerelease` | Core |
| [Tickwright.Networking](https://www.nuget.org/packages/Tickwright.Networking) | `dotnet add package Tickwright.Networking --prerelease` | Authority, Core |
| [Tickwright.Diagnostics](https://www.nuget.org/packages/Tickwright.Diagnostics) | `dotnet add package Tickwright.Diagnostics --prerelease` | Authority, Core |

`--prerelease` is needed while the version is a `0.1.0-preview`.

::: warning Release status
Version `0.1.0-preview.1` has been built, tested and validated by the release workflow, but it is **not on nuget.org yet**: the package links above work once it is published. Until then, build the packages from source as shown below. The [changelog](https://github.com/charliebrock2004/tickwright/blob/main/CHANGELOG.md) and the [releases page](https://github.com/charliebrock2004/tickwright/releases) say when it ships.
:::

## Build the packages from source

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/charliebrock2004/tickwright.git
cd tickwright
dotnet pack -c Release -o ./packages
```

Then, in your project:

```bash
dotnet add package Tickwright.Networking --prerelease --source /path/to/tickwright/packages
```

## Requirements

| You are using | Supported |
| --- | --- |
| .NET 8 or later | Yes (`net8.0` build), tested in CI on Linux, Windows and macOS |
| .NET Core 3.0+, .NET 5–7 | Through the `netstandard2.1` build; not tested separately |
| Unity 2021.2+ / Unity 6 | Designed for it (`netstandard2.1`, C# 9); not yet verified in an editor. See [Unity](/docs/unity). |
| .NET Framework | No: it does not implement .NET Standard 2.1 |

More detail: [compatibility and versioning](/docs/compatibility).
