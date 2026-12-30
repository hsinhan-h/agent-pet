$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    dotnet publish .\AgentPet.csproj -c Release -o .\dist\AgentPet --nologo -p:DebugType=None
    if ($LASTEXITCODE) {throw 'Publish failed'}
    & .\tests\Test-App.ps1
    $manual = (Get-Content -LiteralPath README.md -Raw -Encoding UTF8) -split '(?m)^## '
    $sections = $manual[1..($manual.Count-2)] -join '## '
    $sections = $sections.Replace('dist\AgentPet\AgentPet.exe','AgentPet.exe')
    $version = ([xml](Get-Content -LiteralPath .\AgentPet.csproj -Raw)).Project.PropertyGroup.Version
    Set-Content -LiteralPath .\dist\AgentPet\README.md -Value ("# Agent Pet $version`r`n`r`n## " + $sections) -Encoding UTF8
    $zip = ".\dist\AgentPet-$version-win-x64.zip"
    Compress-Archive -LiteralPath .\dist\AgentPet -DestinationPath $zip -Force
    Get-Item -LiteralPath $zip | Select-Object FullName,Length
} finally {
    Pop-Location
}
