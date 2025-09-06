# Selenium C# Demo (xUnit)

## Run locally
dotnet restore
dotnet build -c Release
dotnet test -c Release

## What this shows
- Selenium WebDriver + Chrome (headless) with explicit waits
- xUnit (Theory + InlineData)
- Page Object Model example
- GitHub Actions CI (Ubuntu, headless Chrome)

## CI Proof

![GitHub Actions passing run](./ci-success.png)
