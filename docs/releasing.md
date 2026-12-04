# Release process

Releases are made by a maintainer. Nothing is published automatically from a push.

1. Make sure `main` is green: build, tests, format, examples, package validation, vulnerability scan.
2. Update `CHANGELOG.md`: move "Unreleased" entries under the new version with today's date.
3. Set `VersionPrefix` and `VersionSuffix` in `Directory.Build.props` (empty suffix for a stable release).
4. Open a pull request titled `Release x.y.z`; merge after review.
5. Run the **release** workflow from `main` (Actions → release → Run workflow) with tag `vx.y.z` and `publish` unticked. It checks that the tag matches `Directory.Build.props` and that `CHANGELOG.md` has the version, then builds, tests, runs the examples, packs, validates the packages (`scripts/validate-packages.sh`), creates the tag once, and creates or updates a **draft** GitHub release with the packages attached. Running it again is safe: it rebuilds the tagged commit and replaces the draft's files.
6. Run it again with `publish` ticked. After you approve the protected `nuget` environment, it pushes to nuget.org with Trusted Publishing (no stored key), waits until nuget.org serves all four packages, and only then publishes the GitHub release. `--skip-duplicate` makes a repeated push harmless, and a version whose GitHub release is already published is refused.
7. Once 1.0 is out, set `PackageValidationBaselineVersion` to the released version.

## One-time setup for NuGet Trusted Publishing

1. On nuget.org: your user name → **Trusted Publishing** → add a policy: repository owner `charliebrock2004`, repository `tickwright`, workflow file `release.yml` (file name only), environment `nuget`. Its package scope must allow **pushing new packages** (the first release creates the four IDs), limited to the glob `Tickwright.*`. A policy created while the repository is private is only temporarily active for 7 days, so create it after the repository is public.
2. In GitHub: Settings → Secrets and variables → Actions → **Variables** → `NUGET_USER` = the nuget.org profile name (not your email address).
3. In GitHub: Settings → Environments → `nuget` with yourself as required reviewer and deployments limited to `main`.

No NuGet API key is stored in the repository, its secrets or the workflow.
