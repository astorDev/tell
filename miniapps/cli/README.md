# Tell Miniapps Cli

> 💀 Skeleton - the README describes target state, not current. Source code serves as a template, not implementation.

CLI for converting a `Makefile` into a global CLI command.

1. Ensure `<APPS_FOLDER>/tell/miniapps/shims` is present in `PATH`:

```sh
tell-miniapp init
```

`init` adds the shims directory to the detected user-level `PATH` configuration only if it is not already present. If it adds the directory, restart the shell to apply the change.

2. Create or update a miniapp from a `Makefile`:

```sh
tell-miniapp install <PATH_TO_MAKEFILE> <MINIAPP_ALIAS>
```

- Copies the `Makefile` and the self-contained Native AOT [app template](../app/README.md) executable into `<APPS_FOLDER>/tell/miniapps/bundles/<MINIAPP_ALIAS>`.
- Creates a shim named `<MINIAPP_ALIAS>` in `<APPS_FOLDER>/tell/miniapps/shims` that invokes the executable in that bundle and forwards its arguments. On Windows, the shim is named `<MINIAPP_ALIAS>.cmd`.

## Distribution packaging

The CLI is a .NET 11 RID-specific Native AOT tool. Its package for each supported RID includes the matching self-contained app template executable under `app-template/`. The .NET CLI selects the matching RID-specific tool package automatically when installing the top-level package.

The supported RIDs are `osx-arm64`, `osx-x64`, `win-x64`, `linux-x64`, and `linux-arm64`. Native AOT requires publishing on the target OS; cross-architecture publishing requires the target toolchain.

Build and install the local macOS ARM64 package with one command:

```sh
make install
```

This publishes the app template for `osx-arm64`, packs the RID-specific CLI package and the top-level pointer package, then installs from the local package directory. Pass `RID=<RID>` to build and install a different RID package on a compatible host.

For distribution, run `dotnet pack -c Release -r <RID>` on a compatible host for each RID, then run `make pack-pointer` once. All RID-specific packages must use the same version and be available before publishing the pointer package. A local macOS install only needs the `osx-arm64` package; CI or developers on other operating systems can build the remaining packages.

## APPS_FOLDER

`APPS_FOLDER` is the per-user root for installed application files, including executables and their supporting files.

| OS      | Path                      | Reasoning                                          |
| ------- | ------------------------- | -------------------------------------------------- |
| macOS   | `~/Applications`          | User-specific location for installed applications. |
| Windows | `%LOCALAPPDATA%\Programs` | User-specific location for installed programs.     |
| Linux   | `~/.local`                | User-specific application prefix.                  |

## User-level `PATH`

Only Windows has a real persistent per-user environment variable store. On macOS and Linux a process can't change its parent shell's environment, so `PATH` is assembled by each shell from its startup files.

| Platform + Shell | How user-defined env variables work | SHELL_REFRESH and how it works |
| ---------------- | ----------------------------------- | ------------------------------ |
| Windows | Stored in the registry (`HKCU\Environment`). A process copies them when it starts, so running processes stay stale. | `powershell -NoProfile -Command "$$env:Path=[Environment]::GetEnvironmentVariable('Path','User')+';'+$$env:Path;"` rereads the user `Path` from the registry, so commands that follow it see the update. |
| Windows + bash | Bash takes variables from the Windows environment of the process that launched it, so it is as stale as its parent. | Same PowerShell prefix, ending with `bash -c`, so bash inherits the refreshed `Path`. `bash -lc` alone does not refresh. |
| macOS + zsh | No persistent variable store. `export PATH=...` lines in `~/.zprofile` (login shells) and `~/.zshrc` (interactive shells), plus `/etc/paths.d/*` for all users. | `zsh -lic` starts a new login interactive shell, which rereads both files. |
| macOS + bash | Same, with `~/.bash_profile` (login shells; macOS terminals start login shells) and `~/.bashrc` (interactive shells, read only if `~/.bash_profile` sources it). | `bash -lic` starts a new login interactive shell, which rereads the startup files. |

Notes:

- Shell startup files are not read by non-interactive processes, so terminals opened before the change, GUI apps and editor-spawned tools may not see it.
- `init` writes `export PATH="<SHIMS>:$PATH"` to `~/.zshrc` when `$SHELL` ends with `zsh`, otherwise to `~/.bashrc`, on macOS and Linux. On Windows it appends to the user `Path` variable.