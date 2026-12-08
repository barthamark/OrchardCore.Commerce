# The `pomi` branch

This fork builds OrchardCore.Commerce (OCC) against the Pomi build of Orchard Core 4 (`4.0.0-pomi-mb.N`, published on
`https://nuget.markbartha.com/v3/index.json`), while upstream still targets Orchard Core 3.0.1.

- `main` mirrors `upstream/main` and is only ever fast-forwarded.
- `pomi` is `upstream/main` plus the small patch stack below. It is rebased onto newer upstream commits, so it is
  force-pushed; every published package set has a tag `v4.0.1-pomi-mb.N` that keeps its exact source.
- Packages keep their upstream IDs (`OrchardCore.Commerce`, `OrchardCore.Commerce.Abstractions`, …) and get the
  version `4.0.1-pomi-mb.N`.

## Patch stack

In this order, one commit per topic:

1. **Pomi build configuration** (stays in the fork):
   - `OrchardCoreVersion` `4.0.0-pomi-mb.1` in `Directory.Packages.props` and in
     `src/OrchardCore.Commerce.Web/OrchardCore.Commerce.Web.csproj`.
   - `NuGet.config`: the `markbartha` source, mapped to `OrchardCore`, `OrchardCore.*` and the Orchard Core theme
     packages. `OrchardCore.Translations.*` and `OrchardCore.Commerce.Translations` stay on nuget.org (the longer
     pattern wins).
   - `Lombiq.HelpfulLibraries.*` at `12.6.1-alpha.10.osoe-925`, the version the consuming host pins, so the packages
     don't force it onto another one. The sample host uses `Lombiq.Tests.UI.*` `14.2.2-alpha.19.osoe-925`, the
     build that depends on exactly that version. Only `test/OrchardCore.Commerce.Tests.UI` keeps upstream's
     versions (HelpfulLibraries 13.1, Lombiq.Tests.UI 16), because its code is written for Lombiq.Tests.UI 16; it is
     not part of the Pomi build and is not run. All of this is set through the `LombiqHelpfulLibrariesVersion` and
     `LombiqTestsUIVersion` properties in `Directory.Packages.props`. Upstream's HelpfulLibraries 13.1 cannot be used
     with Orchard Core 4 at all: its YesSql helpers fail at runtime (see commit 4).
   - Refit: `Lombiq.HelpfulLibraries.Refit` 12.x brings `Refit.HttpClientFactory` 11.x, which fails at runtime next
     to upstream's Refit 17 (`MissingMethodException` for `AddRefitClient` when the Exactly feature starts). So
     `Refit.HttpClientFactory` is pinned to 17.0.0 and the Exactly module references
     `Refit.HttpClientFactory.Reflection` (where `AddRefitClient` lives in Refit 17) directly; upstream gets both
     through `Lombiq.HelpfulLibraries.Refit` 13.
   - `Directory.Build.props`: `RunAnalyzersDuringBuild` on (the Lombiq analyzers run in every `dotnet build`) and
     `Version` `4.0.1-pomi-mb.N` (raised by the "Publish" commit at the top of the stack, see below).
   - `OrchardCore.Commerce.Pomi.slnf`: the `src` libraries and modules and `test/OrchardCore.Commerce.Tests`. The
     sample host and the UI test projects are left out (the sample host is built and run on its own, see below).
   - This file.
2. **Orchard Core 4: `Permission` descriptions** (can go upstream once OCC targets Orchard Core 4): the obsolete
   `Permission(string, string, bool)` constructor is replaced by the overload that takes a `LocalizationSource`,
   declared with `LocalizationSource.Create<TPermissions>(...)` as Orchard Core 4 does.
3. **Orchard Core 4: localization analyzers** (same): Orchard Core 4 ships analyzers that require constant localizer
   keys (`OCLOC104`). The helpers that only forward keys are marked `[SkipLocalizationExtraction]`; the calls whose
   keys come from data (currency and region names, the configurable cart header names) disable the rule locally,
   with a comment saying where the keys come from.
4. **Orchard Core 4: YesSql 6** (same): the two calls to Lombiq.HelpfulLibraries' YesSql helpers (`ListReadOnlyAsync`
   in SKU validation, `PaginateAsync` in the product list) call YesSql's own `ListAsync`, because the helpers fail at
   runtime with YesSql 6.
5. **Orchard Core 4: Vue 3** (same; could go upstream even now, because Orchard Core 3.0.1 ships Vue 3 next to Vue 2):
   the order line-item editor (`OrderPart_Edit`), the price tier editor (`TieredPricePart.Edit`) and the tax rate
   editor (`TaxRateSettings_Edit`, `tax-rate-editor.js`) depended on `vuejs:2` and `new Vue`. Orchard Core 4 ships
   only Vue 3, so those admin pages returned 500. They now use `vuejs:3` and `Vue.createApp(...).mount(...)`.

Generic fixes that should go upstream are made on their own branch cut from `upstream/main` and cherry-picked onto
`pomi` after the stack:

| Fix | Topic branch (in this fork) | Upstream | On `pomi` since |
|---|---|---|---|
| `checkout/free` decides on the server whether a cart may be checked out without payment, instead of trusting the `mustBeFree` query parameter | `fix/server-side-free-checkout-validation` | issue #766; no pull request yet | `4.0.1-pomi-mb.2` |
| The core feature registers `IPromotionService`, so orders display and edit without the Promotion feature | `fix/promotion-service-without-promotion-feature` | no issue or pull request yet | `4.0.1-pomi-mb.3` |
| The `mvc-title` tag helper gives its transient content item an ID, so content handlers that read its metadata (e.g. Autoroute) don't throw and log errors | `fix/mvc-title-content-item-id` | no issue or pull request yet | `4.0.1-pomi-mb.3` |
| `ContentLocalizationProductService` returns one product per SKU even when the number of products found equals the number of SKUs asked for (a deleted SKU plus two localizations sharing a SKU broke the cart); `ShoppingCartSerializer.ParseCartAsync` drops lines whose product is missing (two commits) | `fix/localized-duplicate-sku` | no issue or pull request yet | `4.0.1-pomi-mb.4` |

When upstream merges a fix, the cherry-picked commit becomes empty or conflicts at the next rebase; drop it.

The version bump of a package set is its own commit on top ("Publish 4.0.1-pomi-mb.N"). Between rebases `pomi` is
only fast-forwarded, so new commits are appended after the last publish commit even when they belong further down
(since `mb.3`: commit 5 and the generic fixes after #766 come after the `mb.2` publish commit; since `mb.4`, the
localized duplicate SKU fix comes after the `mb.3` publish commit). The next rebase onto
upstream puts them back into the order above and folds the publish commits into one; the tags keep the exact source of
every published set.

## Published package sets

| Version | Tag | Contents |
|---|---|---|
| `4.0.1-pomi-mb.1` | `v4.0.1-pomi-mb.1` | Commits 1–4 on `upstream/main` `c5f071dc` |
| `4.0.1-pomi-mb.2` | `v4.0.1-pomi-mb.2` | `mb.1` plus the `checkout/free` fix |
| `4.0.1-pomi-mb.3` | `v4.0.1-pomi-mb.3` | Commits 1–5 and the first three generic fixes above |
| `4.0.1-pomi-mb.4` | `v4.0.1-pomi-mb.4` | `mb.3` plus the localized duplicate SKU fix |

## Build and test

```bash
dotnet build OrchardCore.Commerce.Pomi.slnf -c Release -warnaserror
dotnet test --project test/OrchardCore.Commerce.Tests/OrchardCore.Commerce.Tests.csproj -c Release
```

The sample host runs over HTTPS only (the antiforgery cookies are not sent over HTTP):

```bash
cd src/OrchardCore.Commerce.Web
ASPNETCORE_ENVIRONMENT=Development dotnet run -c Release --no-launch-profile --urls https://localhost:5101
```

It sets itself up from `appsettings.Development.json` on the first start; delete `App_Data` to start again.

## Rebase onto a newer upstream

```bash
git fetch upstream
git switch main && git merge --ff-only upstream/main && git push origin main
git switch pomi && git rebase upstream/main
```

Resolve conflicts commit by commit, then run the build and the tests above. Commit 1 usually conflicts only in
`Directory.Packages.props` (upstream's Lombiq versions); keep upstream's new versions for the UI projects and the
host's pinned version for the rest. If upstream starts targeting Orchard Core 4, commits 2 and 3 may become empty or
conflict; drop what upstream already did. Then `git push --force-with-lease origin pomi`.

## Publish a package set

1. Raise `Version` in `Directory.Build.props` to the next `4.0.1-pomi-mb.N` (and `OrchardCoreVersion` if the
   Orchard Core build changed) and commit.
2. Build and test as above.
3. Pack into the folder feed, then tag and push:

   ```bash
   dotnet pack OrchardCore.Commerce.Pomi.slnf -c Release -o ~/.local/share/nuget-local/occ-pomi
   git tag v4.0.1-pomi-mb.N
   git push origin pomi v4.0.1-pomi-mb.N
   ```

   A version that was packed once is never repacked with different content: consumers cache it in
   `~/.nuget/packages`. To publish to `nuget.markbartha.com` instead, push the same `.nupkg` files with
   `dotnet nuget push <file> -s https://nuget.markbartha.com/v3/index.json -k <key>`.

A consuming solution maps `OrchardCore.Commerce` and `OrchardCore.Commerce.*` to the folder feed (or to the
markbartha feed) in its `NuGet.config`; those patterns are longer than `OrchardCore.*`, so they win.
