RID ?= osx-arm64
ALIAS ?= tell-miniapps-manager

ensure-path:
	dotnet tool install --global NiceShell.UserPathVariable.Cli
	nice-shell-user-path-variable --help

ensure-shims:
	dotnet tool install --global NiceShell.Shims.Cli
	nice-shell-shims --help

ensure-local-tool:
	dotnet tool install --global Copaster.Folders.LocalTools.Cli
	copaster-folders-local-tools --help

on-install: ensure-path ensure-shims ensure-local-tool

init:
	nice-shell-user-path-variable ensure `copaster-folders-local-tools tell/miniapps/shims`

bundle-executable:
	cp ../app/bin/Release/net11.0/$(RID)/publish/tell-miniapp `copaster-folders-local-tools tell/miniapps/bundles/$(ALIAS)`/tell-miniapp

generate-shim:
	nice-shell-shims generate $(ALIAS)-buffer `copaster-folders-local-tools tell/miniapps/bundles/$(ALIAS)`/tell-miniapp

activate-shim:
	cp $(ALIAS)-buffer `copaster-folders-local-tools tell/miniapps/shims`/$(ALIAS)

bundle-makefile:
	cp cli.Makefile `copaster-folders-local-tools tell/miniapps/bundles/$(ALIAS)`/Makefile
