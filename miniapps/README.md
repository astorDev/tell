## Tell MiniApps

> 🚧 Under construction

This module is dedicated to using tell util for converting a Makefile into a persistent script. For example:

```sh
tell-miniapp install gitflow.Makefile gf
```

Would convert recipes from the `gitflow.Makefile` into a `gf` util with rules as subcommands, which could be used like this:

```sh
gf pr
```

```sh
gf feature-branch
```

## `on-install` Target

> 🚧 Under construction

When the target Makefile have an `on-install` target, the target is run while the miniapp is being installed. Unless the `--clean-on-install` flag is set to false (true by default) the target is removed from the resulting miniapp.


The target can be used by a miniapp to:

- Ensure dependencies are installed.
- Pack dependent files and folders alongside the installed app. For that, the variable `$(BUNDLE_FOLDER)` gets set by the `tell-miniapp` installer. The variable points too the absolute path of the folder where the `Makefile` of the installed miniapp will reside.

> Note: The target will be run from the current shell location by default. Can be overriden with `--on-install-run-folder` option.