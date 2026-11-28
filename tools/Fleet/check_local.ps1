# Today's state of Steam-17..31 (this PC): mini-event challenges, claims, the kill-with-a-hero challenge, formation changes,
# last lit badges and the error lines worth a look. powershell -File tools\Fleet\check_local.ps1
foreach ($n in 17..31) {
  $p = "C:\Sandbox\dmari\SteamB$n\drive\C\Program Files (x86)\Steam-$n\steamapps\common\Firestone\MelonLoader\Latest.log"
  $fs = [IO.File]::Open($p, 'Open', 'Read', 'ReadWrite'); $sr = New-Object IO.StreamReader($fs); $l = $sr.ReadToEnd() -split "`r?`n"; $sr.Close()
  $t = $l | Where-Object { $_ -notmatch '\] \| ' }
  $visit = $t | Where-Object { $_ -match 'From the game at this visit' } | Select-Object -Last 1
  $ch = if ($visit -match 'challenges (.*)\.$') { $Matches[1] } else { '-' }
  $kill = ($t | Where-Object { $_ -match 'Mini-event kill challenge' } | Select-Object -Last 1) -replace '.*\[INFO\] ', ''
  $form = ($t | Where-Object { $_ -match 'Formation: (swapped|mini-event hero)|not as planned' } | ForEach-Object { $_ -replace '.*\[INFO\] Formation: ', '' }) -join '; '
  $claimed = ($t | Where-Object { $_ -match 'ClaimAllChallenges: claimed' } | Select-Object -Last 1) -replace '.*claimed ', 'claimed '
  $bad = @($t | Where-Object { $_ -match '\[FAILED\] Task|GameState\] (mismatch|fallback)' -and $_ -notmatch 'research state|weekly quests renew|hall of heroes seals' } | ForEach-Object { ($_ -replace '^\[[\d:.]+\] \[Firebot\] ', '').Substring(0, [Math]::Min(110, ($_ -replace '^\[[\d:.]+\] \[Firebot\] ', '').Length)) })
  $rail = ($t | Where-Object { $_ -match '\[Rail\] Lit' } | Select-Object -Last 1) -replace '.*Lit: ', ''
  "== $n | $ch | $claimed | $kill | form: $form | rail: $rail"
  $bad | Select-Object -Unique | ForEach-Object { "   ! $_" }
}
