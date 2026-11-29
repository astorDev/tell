- cwd-less apps. [Details](#cwd-less)
- Search for ways to redefine command name. [Example problem](#cwd-less)
- Search for ways to provide a better description. [Example problem](#cwd-less)

### CWD-less

Some command does not work on any workDir. For them leaving default `workDir` environment is wrong. For example `path` miniapp would still propose `<workDir>` although it doesn't make any sense for it.

```text
path --help
Description:
  Executes commands defined in the bundled Makefile

Usage:
  tell-miniapp [<workDir>] [command] [options]

Arguments:
  <workDir>  The working directory.

Options:
  -v, --verbose                                 Set Minimum Log Level to Trace
  --quiet                                       Sets Minimum Log Level to Error
  --log-level                                   Sets Minimum Log Level to the Specified Level
  <None|Trace|Debug|Information|Warning|Error|
  Critical>
  -?, -h, --help                                Show help and usage information
  --version                                     Show version information

Commands:
  lines            Executes: echo $PATH | tr ':' '\n'
  search <search>  Executes: echo $PATH | tr ':' '\n' | grep '$(SEARCH)' [default: ""]
```