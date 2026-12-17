# .NET Version Upgrade

## Confirmed Parameters

- Project: `C:\Users\manut\Desktop\WordLetter\WordLetter\WordLetter.csproj`
- Scope: `C:\Users\manut\Desktop\WordLetter\WordLetter`
- Current target framework: `net8.0`
- Target framework: `net10.0` (.NET 10 LTS)
- Flow mode: automatic

## Source Control

- Current branch: `main`
- Create a working branch: no (confirmed)
- Commit strategy: do not commit (confirmed)
- Preserve all pre-existing worktree changes. In particular, do not overwrite the modified `Program.cs` or remove untracked files and folders.
- The unpublished commit was reset to `origin/main` as requested; do not commit or push without separate confirmation.
- `oracleJdk-27` is excluded by `.gitignore`; moving it outside the repository was attempted but blocked because a file is in use.

## Execution Constraints

- Upgrade only the `WordLetter.csproj` target framework as required.
- Do not alter unrelated source code, generated output, or user files.
- Build and run the smallest relevant validation after the change.
