install: bundle-executable bundle-makefile generate-shim move-shim

bundle-makefile:
	cp $(MAKEFILE) `copaster-folders-local-tools tell/miniapps/bundles/$(ALIAS)`/Makefile

bundle-executable:
	cp `copaster-folders-local-tools tell/miniapps/bundles/tell-miniapps-manager`/tell-miniapp `copaster-folders-local-tools tell/miniapps/bundles/$(ALIAS)`/tell-miniapp

generate-shim:
	nice-shell-shims generate $(ALIAS)-buffer `copaster-folders-local-tools tell/miniapps/bundles/$(ALIAS)`/tell-miniapp

move-shim:
	cp $(ALIAS)-buffer `copaster-folders-local-tools tell/miniapps/shims`/$(ALIAS)
	rm -f $(ALIAS)-buffer