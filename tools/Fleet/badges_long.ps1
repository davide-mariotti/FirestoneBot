# Badges lit without a break for 45+ minutes in each Latest.log. Here: -File tools\Fleet\badges_long.ps1;
# DESKTOP-ADMIN: Invoke-Command ... -FilePath tools\Fleet\badges_long.ps1 -ArgumentList 0, 16, 'C:\Sandbox\Admin'
# Badges lit without a break for 45+ minutes in the current Latest.log, per instance (skips the accepted ones).
param([int]$From = 17, [int]$To = 31, [string]$Root = 'C:\Sandbox\dmari')
$skip = 'WarMachines|WarmachineUnlocked|TemplePrestige'
foreach ($n in $From..$To) {
    $p = if ($n -eq 0) { "C:\Program Files (x86)\Steam-0\steamapps\common\Firestone\MelonLoader\Latest.log" } else { "$Root\SteamB$n\drive\C\Program Files (x86)\Steam-$n\steamapps\common\Firestone\MelonLoader\Latest.log" }
    $fs = [IO.File]::Open($p, 'Open', 'Read', 'ReadWrite'); $sr = New-Object IO.StreamReader($fs); $t = $sr.ReadToEnd(); $sr.Close()
    $since = @{}; $long = @{}
    foreach ($m in [regex]::Matches($t, '\[(\d\d:\d\d:\d\d)\.\d+\] \[Firebot\] \[Rail\] Lit: ([^\r\n]*)')) {
        $time = [TimeSpan]::Parse($m.Groups[1].Value)
        $lit = @($m.Groups[2].Value -split ', ' | Where-Object { $_ -and $_ -notmatch $skip })
        foreach ($b in @($since.Keys)) { if ($lit -notcontains $b) { $since.Remove($b) } }
        foreach ($b in $lit) { if (-not $since.ContainsKey($b)) { $since[$b] = $time } elseif (($time - $since[$b]).TotalMinutes -ge 45) { $long[$b] = "$($since[$b].ToString('hh\:mm'))-$($time.ToString('hh\:mm'))" } }
    }
    if ($long.Count) { "$n " + (($long.GetEnumerator() | ForEach-Object { "$($_.Key) $($_.Value)" }) -join ', ') }
}
