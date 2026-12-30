[CmdletBinding()]
param([string]$AppRoot = (Join-Path $PSScriptRoot '..\dist\AgentPet'))
$ErrorActionPreference = 'Stop'
$AppRoot = (Resolve-Path -LiteralPath $AppRoot).Path
$exe = Join-Path $AppRoot 'AgentPet.exe'
$connector = Join-Path $AppRoot 'Connect.ps1'
$testDir = [IO.Directory]::CreateDirectory((Join-Path (Get-Location) "artifacts\hook-$([guid]::NewGuid())")).FullName
$before = $env:AGENTPET_DATA_DIR
try {
    $env:AGENTPET_DATA_DIR = $testDir
    foreach ($tool in 'Claude','Codex') {
        $file = if ($tool -eq 'Claude') { 'settings.json' } else { 'hooks.json' }
        $path = Join-Path $testDir $file
        [IO.File]::WriteAllText($path, '{"hooks":{"Stop":[{"hooks":[{"type":"command","command":"existing-hook"}]}]}}')
        & $connector -Tool $tool -ConfigDirectory $testDir
        & $connector -Tool $tool -ConfigDirectory $testDir
        $config = Get-Content -Raw -LiteralPath $path | ConvertFrom-Json
        if ($config.hooks.Stop.Count -ne 2 -or $config.hooks.Stop[0].hooks[0].command -ne 'existing-hook') { throw 'Hook merge failed' }
        if ($config.hooks.SessionEnd[0].hooks[0].timeout -gt 3) {throw 'Invalid timeout'}
        $inputFile = Join-Path $testDir 'fixture.json'
        [IO.File]::WriteAllText($inputFile, '{"session_id":"example","hook_event_name":"PreToolUse","cwd":"D:/demo/fixture","tool_name":"Read","tool_input":"never-record-me"}')
        $p = Start-Process -FilePath $exe -ArgumentList '--hook',$tool -WindowStyle Hidden -Wait -PassThru -RedirectStandardInput $inputFile
        if ($p.ExitCode) {throw 'Hook failed'}
        & $connector -Tool $tool -ConfigDirectory $testDir -Remove
        $cfg = Get-Content -Raw -LiteralPath $path | ConvertFrom-Json
        if ($cfg.hooks.Stop.Count -ne 1 -or $cfg.hooks.Stop[0].hooks[0].command -ne 'existing-hook' -or $cfg.hooks.SessionStart) {throw 'Uninstall failed'}
    }
    $signals = @(Get-ChildItem -LiteralPath (Join-Path $testDir inbox) -Filter '*.json')
    if ($signals.Count -ne 2) {throw 'Expected both hooks'}
    foreach ($file in $signals) {
        $raw=Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8
        if ($raw.Contains('never-record-me') -or ($raw|ConvertFrom-Json).Project -ne 'fixture') {throw 'Incorrect event filter'}
    }
    $p = Start-Process -FilePath $exe -WindowStyle Hidden -ArgumentList '--check' -Wait -PassThru
    if ($p.ExitCode) {throw 'App test failed. See check-error.txt'}
    Write-Output 'PASS: hook merge, removal, process input, event filtering, state, rewards, local persistence and WPF rendering'
} finally {
    $env:AGENTPET_DATA_DIR=$before
}
