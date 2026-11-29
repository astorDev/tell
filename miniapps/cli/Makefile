ARGS ?= . --name John
RID ?= osx-arm64
SHELL_REFRESH ?= zsh -lic

run:
	dotnet run -r $(RID) -- $(ARGS)

pack-pointer:
	dotnet pack -c Release -p:CreateRidSpecificToolPackages=false

install:
	dotnet pack -c Release -r $(RID)
	make pack-pointer
	dotnet tool install --global --add-source ./bin/Release Tell.Miniapps.Cli --allow-downgrade

install-from-nuget:
	dotnet tool install --global Tell.Miniapps.Cli

uninstall:
	dotnet tool uninstall --global Tell.Miniapps.Cli

reinstall:
	make uninstall || true
	make install

smoke:
	make run ARGS="init"
	make run ARGS="install ../app/greet.Makefile greeter"
	$(SHELL_REFRESH) 'greeter'
	$(SHELL_REFRESH) 'greeter ../../../ Servus Egor'

path:
	echo $$PATH | tr ':' '\n'

search-path:
	echo $$PATH | tr ':' '\n' | grep 'miniapps'