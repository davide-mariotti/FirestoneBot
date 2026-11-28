# A watch for Claude's Monitor tool (powershell -File tools\Fleet\watch_fleet.ps1): every 2 minutes, the new error lines of all 32 instances' Latest.log (17-31 here, 0-16 on DESKTOP-ADMIN).
# One stdout line per new problem; known, harmless lines are left out.
$bad = '\[FAILED\] Task|\[GameState\] (mismatch|fallback)|Exception|Still on the loading|\[Watchdog\] Still open|not as planned|didn''t open|\[FAILED\] (Guardian|Formation|Daily|Mini)|nothing decided'
$known = 'research state|weekly quests renew|hall of heroes seals|arena opponent power|Unable to get process modules|SetAsLastSibling|Melon Events might run|ICall with signature|abilities: ERR'
$local = @{}
$remote = @{}
$cred = Import-Clixml $HOME\desktop-admin.cred
$scan = {
    param($paths, $offsets, $bad, $known)
    $out = @(); $next = @{}
    foreach ($k in $paths.Keys) {
        $p = $paths[$k]
        if (-not (Test-Path $p)) { continue }
        try {
            $fs = [IO.File]::Open($p, 'Open', 'Read', 'ReadWrite')
            $start = if ($offsets.ContainsKey($k) -and $offsets[$k] -le $fs.Length) { $offsets[$k] } else { if ($offsets.ContainsKey($k)) { 0 } else { $fs.Length } }
            $fs.Seek($start, 'Begin') | Out-Null
            $sr = New-Object IO.StreamReader($fs); $text = $sr.ReadToEnd(); $next[$k] = $fs.Length; $sr.Close()
            foreach ($line in $text -split "`r?`n") {
                # Only the log's own lines (a stack trace's lines have no timestamp).
                if ($line -match '^\[\d\d:\d\d' -and $line -match $bad -and $line -notmatch $known -and $line -notmatch '\] \| ') { $out += "$k $($line.Substring(0, [Math]::Min(260, $line.Length)))" }
            }
        } catch { $out += "$k read error: $($_.Exception.Message)" }
    }
    , @($out, $next)
}
$lp = @{}; foreach ($n in 17..31) { $lp["-$n"] = "C:\Sandbox\dmari\SteamB$n\drive\C\Program Files (x86)\Steam-$n\steamapps\common\Firestone\MelonLoader\Latest.log" }
$rp = @{}; foreach ($n in 0..16) { $rp["-$n"] = if ($n -eq 0) { "C:\Program Files (x86)\Steam-0\steamapps\common\Firestone\MelonLoader\Latest.log" } else { "C:\Sandbox\Admin\SteamB$n\drive\C\Program Files (x86)\Steam-$n\steamapps\common\Firestone\MelonLoader\Latest.log" } }
$remoteDown = $false
while ($true) {
    $r = & $scan $lp $local $bad $known; $r[0] | ForEach-Object { $_ }; $local = $r[1]
    try {
        $r = Invoke-Command -ComputerName 192.168.1.11 -Credential $cred -ScriptBlock $scan -ArgumentList $rp, $remote, $bad, $known -ErrorAction Stop
        $r[0] | ForEach-Object { $_ }; $remote = $r[1]
        if ($remoteDown) { "DESKTOP-ADMIN reachable again"; $remoteDown = $false }
    } catch { if (-not $remoteDown) { "DESKTOP-ADMIN unreachable: $($_.Exception.Message)" }; $remoteDown = $true }
    [Console]::Out.Flush()
    Start-Sleep 120
}
