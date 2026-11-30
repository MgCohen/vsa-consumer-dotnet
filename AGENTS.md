# AGENTS.md

This repo holds independent sample apps of the Umpire VSA framework. Each folder `NN-<name>/` is one sample.

- Treat each sample as a separate repo. Open the sample folder, and run each command in it.
- Do not share a file between two samples. Do not add build files (`Directory.Build.props`, `nuget.config`, `global.json`) to the repo root.
- If a change is necessary in more than one sample, make it in each sample.
- Read the `AGENTS.md` and the `README.md` of the sample before you change it.
- If you add a sample, add a row to the table in `README.md` and an entry to the matrix in `.github/workflows/ci.yml`.
