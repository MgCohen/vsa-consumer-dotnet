# vsa-consumer-dotnet

A set of sample apps for the Umpire VSA framework of [vsa-template](https://github.com/MgCohen/vsa-template). Each sample is a separate .NET app that uses only the published Umpire packages. CI builds and tests each sample, so the repo is also the release check of Umpire for .NET.

## Samples

| Folder | App | Shows |
|---|---|---|
| [`01-minimal`](01-minimal) | `Minimal` | The smallest web app: 1 feature, 1 plugin, 1 view |
| [`02-tests`](02-tests) | `Tested` | The app of 01 with custom tests |
| [`03-custom-rules`](03-custom-rules) | `Ruled` | Rule values and one custom architecture rule |
| [`04-console`](04-console) | `Terminal` | The feature of 01 in a console host |
| [`05-pack-variant`](05-pack-variant) | `Variant` | A full custom architecture: a pack variant |

Each sample has the same `Counter` feature. A diff between two samples shows only the topic of the sample.

## Use a sample

Each sample is independent. It has its own `nuget.config`, `Directory.Build.props`, `.umpireconfig`, `.gitignore` and solution. The repo root has no build files.

1. Set the token for GitHub Packages. The feed needs a token, also for public packages:
   ```bash
   export GITHUB_TOKEN=$(gh auth token)
   ```
2. Go to the sample folder, for example `cd 01-minimal`.
3. Build the sample. Each build runs the architecture check:
   ```bash
   dotnet build Minimal.slnx
   ```
4. Read the `README.md` of the sample for its run and test steps.

To start your own app from a sample, copy its folder. Do not copy the repo root.

## Umpire version

All samples use Umpire `0.2.0-preview.25`. To change the version of one sample, run `dotnet tool exec Umpire.Cli@<version> -y -- update` in its folder.
