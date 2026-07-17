# AGENTS.md

## Cursor Cloud specific instructions

### What this repo is
`Mes` is a single C#/.NET 7 **class library** (no executable entry point, no runtime
services, no database). It parses a lightweight Japanese-scenario markup (`.mes`) into
structured objects (`MesHeader`/`MesBody`/`MesSection`/`MesPiece`) and offers
export/analysis extensions. See `README.md` for the markup format and usage.

### Toolchain
- Build/run everything with the `dotnet` CLI (.NET 7 SDK). It is installed under
  `~/.dotnet` and symlinked to `/usr/local/bin/dotnet`, so `dotnet` is available in
  both interactive and non-interactive shells. The update script runs `dotnet restore`.

### Build / lint / test / run
- Build: `dotnet build` (from repo root). This is also the closest thing to a lint —
  there is no separate linter; rely on compiler warnings.
- Test: there is **no test project** in this repo, so `dotnet test` finds nothing.
- Run: this is a library, so there is **nothing to `dotnet run` inside the repo**.

### Gotcha: `Mes.csproj` globs all `.cs` files under the repo
`Mes.csproj` uses the default SDK glob, so it compiles **every** `.cs` file anywhere
under `/workspace`. Do **not** drop a sample/console `.cs` (e.g. one with a `Main`)
into the repo tree — it will be pulled into the library build and can break it. To
exercise the library end to end, create a separate console project **outside**
`/workspace` (e.g. under `/tmp`) that references it via
`<ProjectReference Include="/workspace/Mes.csproj" />`, then `dotnet run` that project.
