# Repository agent guidance

- Read the README and inspect existing files before making changes.
- Preserve source code and Git history; make small, reviewable commits.
- Never commit credentials, private keys, personal records or local environment files.
- Use synthetic or approved test data. Do not execute unknown binaries or production database operations.
- Inspect dependency manifests and use compatible tooling. Run relevant tests or builds in an isolated environment when available; report failures and unverified assumptions.
- Do not invent features, test results or deployment status.
- Obtain explicit authorization before changing visibility, rewriting history, deploying, spending money or deleting data.
- Keep documentation aligned with verified behavior.
