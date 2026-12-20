# testing-repo

Pilot repository for Software Factory. A small .NET library, `TextTools`, with xUnit tests.

## Commands

```bash
dotnet build TextTools.slnx                              # warnings are errors
dotnet test TextTools.slnx
dotnet format TextTools.slnx --verify-no-changes
```

These are the checks in `.factory/checks.json`. A change is done when all three pass.

## Rules

- Everything in code is English: identifiers, comments, tests, commit messages.
- Every public behavior has a test. Name tests after the behavior, e.g. `Makes_a_lowercase_slug_with_single_dashes`.
- No new packages without saying why in the pull request.
- Never change `.factory/`, `.github/`, `global.json` or `Directory.*.props`.
- Keep changes small and focused on the issue.
