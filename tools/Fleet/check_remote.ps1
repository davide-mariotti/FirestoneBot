# The same for Steam-0..16, run on DESKTOP-ADMIN:
#   Invoke-Command -ComputerName 192.168.1.11 -Credential (Import-Clixml $HOME\desktop-admin.cred) -FilePath tools\Fleet\check_remote.ps1
foreach ($n in 0..16) {
    $p = if ($n -eq 0) { "C:\Program Files (x86)\Steam-0\steamapps\common\Firestone\MelonLoader\Latest.log" } else { "C:\Sandbox\Admin\SteamB$n\drive\C\Program Files (x86)\Steam-$n\steamapps\common\Firestone\MelonLoader\Latest.log" }
    $fs = [IO.File]::Open($p, 'Open', 'Read', 'ReadWrite'); $sr = New-Object IO.StreamReader($fs); $l = $sr.ReadToEnd() -split "`r?`n"; $sr.Close()
    $t = $l | Where-Object { $_ -notmatch '\] \| ' }
    $tasks = @($t | Where-Object { $_ -match '\[Task\] .* finished' }).Count
    $visit = $t | Where-Object { $_ -match 'From the game at this visit' } | Select-Object -Last 1
    $ch = if ($visit -match 'challenges (.*)\.$') { $Matches[1] } else { '-' }
    $kill = ($t | Where-Object { $_ -match 'Mini-event kill challenge' } | Select-Object -Last 1) -replace '.*\[INFO\] Mini-event kill challenge for ', 'kill '
    $form = ($t | Where-Object { $_ -match 'Formation: (swapped|mini-event hero)|not as planned' } | ForEach-Object { $_ -replace '.*\[INFO\] Formation: ', '' }) -join '; '
    $rar = ($t | Where-Object { $_ -match 'GuardianRarityTask.*(rarity from|: rarity)' } | ForEach-Object { $_ -replace '.*\[INFO\] ', '' }) -join ' / '
    $push = ($t | Where-Object { $_ -match 'DailyPush\] Done|Daily push: ' } | Select-Object -Last 1) -replace '.*\] ', ''
    $bad = @($t | Where-Object { $_ -match '\[FAILED\] Task|GameState\] (mismatch|fallback)|Still on the loading|Watchdog\] Still open' -and $_ -notmatch 'research state|weekly quests renew|hall of heroes seals|arena opponent power' } |
        ForEach-Object { ($_ -replace '^\[[\d:.]+\] \[Firebot\] ', '') } | ForEach-Object { $_.Substring(0, [Math]::Min(130, $_.Length)) } | Select-Object -Unique)
    "== $n | tasks $tasks | $ch | $kill | form: $form"
    if ($rar) { "   rarity: $($rar.Substring(0, [Math]::Min(260, $rar.Length)))" }
    if ($push) { "   push: $push" }
    $bad | ForEach-Object { "   ! $_" }
}
