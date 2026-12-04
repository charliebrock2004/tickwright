---
title: Contributing
---

# Contributing

Contributions of every size are welcome: bug reports, documentation fixes, tests, examples and features. Tickwright has one maintainer, so small, focused pull requests are reviewed fastest.

## Good places to start

- [Good first issues](https://github.com/charliebrock2004/tickwright/labels/good%20first%20issue): small, well-defined tasks with acceptance criteria.
- [Help wanted](https://github.com/charliebrock2004/tickwright/labels/help%20wanted): larger pieces of work where outside experience helps, such as verifying Unity or Godot.
- Anything on this site that is unclear or wrong: every page has a "Suggest a change to this page" link at the bottom.

Before starting something large, open an issue or a [discussion](https://github.com/charliebrock2004/tickwright/discussions) so we can agree the approach first.

## Build and test

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/charliebrock2004/tickwright.git
cd tickwright
dotnet build -c Release
dotnet test -c Release
dotnet format --verify-no-changes
```

To work on this website you also need Node.js 20 or later:

```bash
cd website
npm ci
npm run docs:dev
```

If you change a public API or its XML documentation, regenerate the API pages and commit them:

```bash
dotnet run --project tools/ApiDocGen -c Release -- website/api
```

## Rules of the road

- Library code stays C# 9 and `netstandard2.1`-compatible, so Unity can compile it, and takes no third-party dependencies.
- Every public member has an XML documentation comment.
- Behaviour changes come with tests; anything that affects determinism (such as the random sequence) is a breaking change.
- Code samples on this site are imported from projects CI runs. Add new samples to [`examples/DocSnippets`](https://github.com/charliebrock2004/tickwright/blob/main/examples/DocSnippets/Program.cs) rather than writing code directly into a page.

The full guide, including commit and review conventions, is [CONTRIBUTING.md](https://github.com/charliebrock2004/tickwright/blob/main/CONTRIBUTING.md). By taking part you agree to the [Code of Conduct](https://github.com/charliebrock2004/tickwright/blob/main/CODE_OF_CONDUCT.md). Contributions are accepted under the Apache License 2.0.
