# qaas-runner-quickstart

This branch contains the code-configured QaaS.Runner quick start used by the docs.

## Run

```bash
dotnet restore DummyAppTests.sln --configfile NuGet.config
dotnet run --project DummyAppTests/DummyAppTests.csproj -- run test.qaas.yaml
```

## Included

- `DummyAppTests/Program.cs` for the code-first test definition
- `DummyAppTests/test.qaas.yaml` as the minimal bootstrap file the runner still expects
- `DummyAppTests/TestData/sample.json` for the filesystem-backed input data
