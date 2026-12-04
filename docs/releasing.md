# Release process

Releases are made by a maintainer. Nothing is published automatically from a push.

1. Make sure `main` is green: build, tests, format, examples, package validation, vulnerability scan.
2. Update `CHANGELOG.md`: move "Unreleased" entries under the new version with today's date.
3. Set `VersionPrefix` and `VersionSuffix` in `Directory.Build.props` (empty suffix for a stable release).
4. Open a pull request titled `Release x.y.z`; merge after review.
5. Run the **release** workflow manually from `main` (Actions → release → Run workflow) with the tag `vx.y.z`. It checks the tag matches the version in `Directory.Build.props`, creates the tag on that commit, rebuilds, retests, packs and attaches the `.nupkg`/`.snupkg` files to a draft GitHub release. Publishing to NuGet requires the `publish` input set to `true` and runs in the protected `nuget` environment, which requires a maintainer's approval. It authenticates with NuGet Trusted Publishing (the `NUGET_USER` repository variable plus a trusted publishing policy on nuget.org), so no long-lived key is stored; an environment secret `NUGET_API_KEY` is accepted as a fallback.
6. Review the draft release notes and publish the GitHub release.
7. Once 1.0 is out, set `PackageValidationBaselineVersion` to the released version.

If you use the API-key fallback, scope the key to the `Tickwright.*` package glob, with push rights only and an expiry, and store it only as an environment secret.
