# Build the various pieces
dotnet build CodeInjection\Momo4Injection.csproj -c Release # Built in place
dotnet build Randomizer\Momo4Randomizer.csproj -c Release # Built in place
dotnet build Livesplit\Momo4Livesplit.csproj -c Release -o build/Livesplit
dotnet build Standalone\Momo4Standalone.csproj -c Release -o build/Standalone

# Todo: invoke the python build here

Write-Host "Done!"
