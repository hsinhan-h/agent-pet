# User opt-in only. Run next to the published AgentPet.exe.
[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory)][ValidateSet('Codex','Claude')][string]$Tool,
    [switch]$Remove,
    [string]$ConfigDirectory
)
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'AgentPet.exe'
if (-not (Test-Path -LiteralPath $exe)) { throw "Missing app: $exe" }
$events = @('SessionStart','UserPromptSubmit','PreToolUse','PermissionRequest','PostToolUse','Stop','SessionEnd')
if ($Tool -eq 'Claude') {
    $events += 'PostToolUseFailure'
    if (!$ConfigDirectory) { $ConfigDirectory = if ($env:CLAUDE_CONFIG_DIR) {$env:CLAUDE_CONFIG_DIR} else {Join-Path $HOME '.claude'} }
    $file = Join-Path $ConfigDirectory 'settings.json'
} else {
    $events += 'Interrupt'
    if (!$ConfigDirectory) { $ConfigDirectory = if ($env:CODEX_HOME) {$env:CODEX_HOME} else {Join-Path $HOME '.codex'} }
    $file = Join-Path $ConfigDirectory 'hooks.json'
}
if ($exe -match '[\x22\x24\x60%!\r\n]') {throw 'Move the program to a simple local folder first.'}
$command = '"' + $exe.Replace('\','/') + '" --hook ' + $Tool
$exists = Test-Path -LiteralPath $file
if (!$exists -and $Remove) {return}
$config = if ($exists) {Get-Content -LiteralPath $file -Raw -Encoding UTF8 | ConvertFrom-Json} else {[pscustomobject]@{}}
if ($config -isnot [pscustomobject]) {throw 'Expected JSON object. No changes made.'}
if (!$config.PSObject.Properties['hooks']) { $config | Add-Member -NotePropertyName hooks -NotePropertyValue ([pscustomobject]@{}) }
if ($config.hooks -isnot [pscustomobject]) {throw 'Invalid hooks structure.'}
foreach ($evt in $events) {
    $groups = @($config.hooks.$evt | Where-Object { $_ -and !($_.hooks.Count -eq 1 -and $_.hooks[0].command -eq $command) })
    if (!$Remove) { $groups += [pscustomobject]@{hooks=@([pscustomobject]@{type='command';command=$command;timeout=3})} }
    if ($groups.Count) {$config.hooks | Add-Member -NotePropertyName $evt -NotePropertyValue $groups -Force}
    else { $config.hooks.PSObject.Properties.Remove($evt) }
}
$json = ConvertTo-Json -InputObject $config -Depth 100 -WarningAction Stop
if ($PSCmdlet.ShouldProcess($file, "Update Agent Pet hooks for $Tool")) {
    [IO.Directory]::CreateDirectory($ConfigDirectory) | Out-Null
    $temp = "$file.$([guid]::NewGuid()).tmp"
    [IO.File]::WriteAllText($temp,$json,[Text.UTF8Encoding]::new($false))
    if ($exists) { [IO.File]::Replace($temp,$file,"$file.agentpet-$([guid]::NewGuid()).bak") }
    else { [IO.File]::Move($temp,$file) }
    Write-Output "Updated $file. Restart the tool and review its hook settings."
}
