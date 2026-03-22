# qaas-runner-quickstart

This branch contains the YAML-configured QaaS.Runner quick start used by the docs.

## Run

```bash
dotnet restore DummyAppTests.sln --configfile NuGet.config
dotnet run --project DummyAppTests/DummyAppTests.csproj -- template test.qaas.yaml
dotnet run --project DummyAppTests/DummyAppTests.csproj -- run test.qaas.yaml
```

## Included

- `DummyAppTests/test.qaas.yaml` for the test definition
- `DummyAppTests/TestData/sample.json` for the filesystem-backed input data
- `DummyAppTests/Variables/` placeholders referenced by the quick-start project layout
