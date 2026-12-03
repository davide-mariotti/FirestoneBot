# Test dal vivo

Runbook per una sessione di test **autonoma** di Claude Code sul PC della flotta, sull'istanza
Steam-0: prova tutti i task, trova i bug dai log, li corregge, ricompila, ridistribuisce e riprova
da solo. In fondo: stato di ogni task, problemi noti, lavoro rimandato e come tornare alla versione
precedente. Aggiornato al 2026-10-22 (task Oracle Blessings e Amulet Shop in dry run), prima al 2026-10-18 (task Ancient Artifact; AutoRetreat che risale col bottone avanti e ricorda il retreat ai riavvii; Empower che non si blocca più sul tempo illeggibile di Steam-17..31), prima al 2026-10-17 (Empower solo al muro e senza tetto delle 6 h, Collector che apre tutti i forzieri sopra la riserva, Golden e celestial compresi; prima: riavvio ogni 6 ore, watchdog, snapshot e statistiche nel log, resoconto via mail, bat nuovi sul desktop, milestone dello Scarab oltre la 20: vedi `MULTI_INSTANCE_SETUP.md`, punti 3 e 6.4-6.5), prima al 2026-10-10 (task Oracle su Steam-0, arrivata al livello 200; accesi anche nel template), prima al 2026-10-05 (log di Steam-0..16 dal riavvio delle 14:18-14:27 del 4/10, build aa003a8, alle 10:39 del 5/10, col reset delle 10:00 e il secondo giorno di Stardust), prima al 2026-10-04 (log di Steam-0..16 dal riavvio del 3/10 alle 11:30 del 4/10, col reset delle 10:00 e le prime sfide di Stardust; correzioni di Awakening, Daily Store Offers e Tree of Life, War Machines spento, rollout su Steam-0..16 alle 12:36), prima al 2026-10-03 (log di Steam-0..16 dalle 18:03 del 2/10 alle 11 del 3/10, col
reset delle 10:00; secondo PC: reset del 2/10, Empower di un giorno, rollout di 094b4f6), prima al 2026-10-02 (log di Steam-0..16 dalle 22:00 dell'1/10 alle 16:00 del 2/10,
con il reset delle 10:00), dopo il giro del reset dell'1/10 su Steam-0..16 e l'aggiornamento del
secondo PC (Steam-17..34, account a livello 30-59), e dopo la prima sessione di test dal vivo su Steam-0 (dopo il
riallineamento alla guida F2P, `docs/firestone_guida_F2P.md`, e la pulizia del codice del 28/09),
il rollout di Hall of Heroes su Steam-0..16 e, il 30/09 sera, quello delle sfide degli eventi
(`EVENTS_PLAN.md`) su Steam-0..16.

## Prompt di avvio

Da incollare in Claude Code (VS Code, cartella `C:\Repos\FirestoneBot`). Per lavorare davvero da
solo, Claude Code va avviato con i permessi che gli evitano di chiedere conferma a ogni comando.

```text
Leggi TESTING.md e seguilo dall'inizio alla fine in autonomia, con la skill ponytail attiva
(se non parte da sola: /ponytail). Lavora solo sull'istanza Steam-0. Fai un commit per ogni
correzione verificata dal vivo; a fine sessione fai push e dammi il riepilogo richiesto in
"Fase 3".
```

---

## Per l'agente

Il giro completo (Fase 1) è stato fatto il 29/09: lo stato di ogni task è in "Stato per task" e non
va rifatto per lavorare su un task solo. In quel caso bastano la Preparazione, il task isolato come
nel punto 3 della Fase 2 (acceso solo lui) e la Fase 3; si ricontrollano solo i task toccati.

### Contesto

Firebot è una mod MelonLoader per Firestone Idle RPG: automatizza il gioco cliccando la sua UI
Unity da dentro il processo. Codice in `src/` (C#, net6.0), task in `src/Tasks`, path della UI in
`src/Infrastructure/Paths` (un file per schermata). Il bot gira su 32 istanze in produzione; qui si
testa solo **Steam-0**, un'istanza nativa (senza Sandboxie):

| Cosa | Dove |
|---|---|
| Repo | `C:\Repos\FirestoneBot` |
| Gioco | `C:\Program Files (x86)\Steam-0\steamapps\common\Firestone` |
| Mod | `<gioco>\Mods\firebot.dll` e `<gioco>\Mods\Firebot.TalentEngine.dll` |
| Configurazione | `<gioco>\UserData\FirebotPreferences.cfg` |
| Log | `<gioco>\MelonLoader\Latest.log` (riscritto a ogni avvio; i precedenti in `MelonLoader\Logs`) |

Controlla con `Test-Path` che questi percorsi esistano prima di iniziare. Se Steam-0 non c'è, fermati
e chiedi. Non toccare **mai** le altre istanze (Steam-1..31): né i loro processi né i loro file.

### Regole

- **Mai spendere gemme o soldi veri**, mai cliccare offerte a pagamento, mai comprare Eclipse
  Stones, mai vendere o usare barili, gold istantaneo o meteoriti istantanee (5/10/30 min, 1 h). Se
  una correzione richiede di toccare un bottone del genere, fermati e chiedi.
- La configurazione si modifica **solo a gioco chiuso**: il gioco riscrive il file quando esce.
  Salvala in UTF-8 senza BOM, con gli strumenti di modifica file: `Set-Content -Encoding UTF8` di
  PowerShell 5.1 aggiunge il BOM.
- **Parti dai log, non dalle ipotesi.** Prima di cambiare codice, trova la riga `[FAILED]` che
  nomina il path rotto, o le righe `[DEBUG]` del task che mostrano dove si ferma.
- **Path reali, non dedotti.** Un path si corregge solo dopo averlo visto nel gioco (dump dal vivo,
  vedi sotto) o nel dump degli asset. Ordine di fiducia: path già confermati dal vivo in questo
  codice > dump dal vivo > dump UnityPy degli asset > `docs/screens`. Prima di concludere che un
  bottone o un ingresso "non esiste", guarda l'elenco **completo** dei figli del contenitore, non
  solo quelli già mappati.
- Controlla dove viene usata una costante prima di cambiarla: alcuni path sono suffissi relativi
  (usati come `new GameButton(path, elementoPadre)`) e non vanno resi assoluti.
- Navigazione esplicita: ogni task clicca l'intera catena fino alla sua schermata e i tab che gli
  servono. Il badge di notifica è solo una scorciatoia cliccata prima.
- Convenzione dei path: sono considerati verificati dal vivo salvo un commento che dica il
  contrario. Quando confermi un path segnato come ipotizzato, togli quel commento; quando lo
  correggi, correggi anche i commenti e i documenti che lo descrivevano.
- Correzioni minime, sulla causa. Niente astrazioni nuove, niente refactoring non richiesti dal bug.
- Se la stessa correzione fallisce 3 volte, documenta cosa hai visto in "Problemi noti", rimetti il
  codice com'era e passa al task successivo.

### Comandi

**Fermare Steam-0** (chiude anche il client Steam di quell'istanza):

```powershell
$root = 'C:\Program Files (x86)\Steam-0'
Get-Process | Where-Object { $_.Path -like "$root\*" } | Stop-Process -Force
# Prima di toccare cfg o Mods, controlla che non sia rimasto nessun processo sotto $root.
```

**Build e deploy** (la build si può fare anche a gioco aperto; la copia no, i DLL sono bloccati):

```powershell
$env:COMMON_DIR = 'C:\Program Files (x86)\Steam-0\steamapps\common'
dotnet build C:\Repos\FirestoneBot\src\firebot.csproj -c Release
$out = 'C:\Repos\FirestoneBot\src\bin\Release\net6.0'
$mods = 'C:\Program Files (x86)\Steam-0\steamapps\common\Firestone\Mods'
Copy-Item "$out\firebot.dll", "$out\Firebot.TalentEngine.dll" $mods -Force
```

La build deve dare 0 errori e 0 warning; `dotnet test tests\Firebot.TalentEngine.Tests` deve
passare.

**Avviare Steam-0:**

```powershell
Start-Process 'C:\Program Files (x86)\Steam-0\steam.exe' -ArgumentList '-silent', '-applaunch', '1013320'
```

Con `auto_start = true` il bot parte da solo: è pronto quando `Latest.log` contiene
`Started. Enabled tasks: N of M loaded.` (di solito entro qualche minuto). Aspetta controllando il
log a intervalli, con un'attesa in background, non con pause lunghe in primo piano.

**Leggere il log.** `debug_mode = true` in `[firebot_settings]` è l'unico interruttore che serve:
accende le righe `[DEBUG]` del logger, che è anche dove finiscono i `[FAILED]` dei path. Le righe
da cercare:

| Riga | Significato |
|---|---|
| `Started. Enabled tasks: N of M loaded.` | Bot avviato |
| `[Task] <Gruppo - Nome> finished in Xs \| Next: ...` | Un task ha finito e ha pianificato il prossimo giro |
| `[FAILED] Task <Gruppo - Nome> timed out after Xs.` / `threw: ...` | Il task si è bloccato o è andato in eccezione |
| `[FAILED] Root '...' missing`, `Root Object not found`, `Path broken: ...` | Un path non risolve: rotto |
| `[FAILED] Element is hidden or inactive`, `Click ignored: Button disabled` | Il path esiste, ma l'elemento non è visibile o cliccabile in quel momento |
| `[Bot Status] Task Table` | Tabella di stato, stampata dopo ogni task |

Nel log ogni task si chiama `Gruppo - Nome`, come nella colonna Task della tabella di stato: per
esempio `Quests - Collector Quest`, `Town - Firestone Research`, `Warfront - Daily Missions`. Un
task `Waiting` con `Next Run` già passato è sotto il suo livello di sblocco: non è un errore.

```powershell
$log = 'C:\Program Files (x86)\Steam-0\steamapps\common\Firestone\MelonLoader\Latest.log'
Select-String -Path $log -Pattern '\[FAILED\]|threw:|timed out' | Select-Object -Last 40
Select-String -Path $log -Pattern '\[Task\] ' | Select-Object -Last 40
```

**Vedere lo schermo.** Uno screenshot dello schermo principale, da aprire con il tool di lettura
file; Steam-0 è la finestra in alto a sinistra della griglia:

```powershell
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
$bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
[System.Drawing.Graphics]::FromImage($bmp).CopyFromScreen($b.Location, [System.Drawing.Point]::Empty, $b.Size)
$bmp.Save("$env:TEMP\steam0.png")
```

**Vedere la gerarchia reale di una schermata:**

- **Dal vivo** (la fonte migliore): aggiungi temporaneamente, nel punto del task in cui la schermata
  è aperta, `Logger.Info(Watchdog.DumpChildrenRecursive("<path della radice>", 4));` oppure
  `Logger.Info(Watchdog.DumpActiveScreens());`. Build, deploy, avvio, leggi il log, poi **togli la
  riga** prima del commit.
- **Dagli asset**, senza avviare il gioco: `python tools\unity_ui_mapper.py <NomeRadice>`, con
  `FIRESTONE_DATA` impostata su `<gioco>\Firestone_Data` (serve `python -m pip install UnityPy`). Mostra
  la struttura del prefab, non lo stato a runtime (rami inattivi, cloni).

### Preparazione

1. `git pull`, poi annota `git log -1 --oneline`.
2. Ferma Steam-0. Copia `FirebotPreferences.cfg` e i due DLL di `Mods` in
   `C:\Repos\FirestoneBot-test-backup\` (fuori da `Mods`: MelonLoader carica ogni `.dll` che trova
   lì).
3. Nel cfg, in `[firebot_settings]`: `auto_start = true`, `debug_mode = true`,
   `start_bot_delay = 60.0`. Nelle sezioni dei task: `enabled` come in
   `tools/ConfigTemplate/FirebotPreferences.template.cfg` (tutto acceso tranne War Machines), e `next_run_time_internal = ""` ovunque, così ogni task è subito dovuto.
4. Build, deploy, avvio.

### Fase 1: giro completo

Lascia girare il bot finché ogni task acceso ha avuto il suo turno: uno alla volta, può volerci
un'ora. Man mano, per ogni task, annota l'esito: finito senza errori, `[FAILED]`, mai partito
(livello), oppure comportamento diverso da quello scritto nella colonna "Da verificare" delle
tabelle sotto.

### Fase 2: correzioni

Per ogni problema trovato:

1. Individua dal log il passo esatto che fallisce.
2. Se è un path, trova quello reale (dump dal vivo o degli asset) e correggilo in
   `src/Infrastructure/Paths`.
3. Isola il task: ferma Steam-0, metti `enabled = false` a tutti gli altri task, per questo
   `enabled = true` e `next_run_time_internal = ""`. Build, deploy, avvio, osserva. Ripeti finché
   passa.
4. Riaccendi gli altri task. Aggiorna la riga del task qui sotto (stato ✅ e data) e ogni documento
   che descriveva il path o il comportamento vecchio.
5. Commit, con nel messaggio la prova vista dal vivo (quale riga di log o quale schermata).

### Fase 3: chiusura

1. Ferma Steam-0. Nel cfg rimetti i valori del backup in `[firebot_settings]` e negli `enabled`;
   lascia i valori auto-gestiti che il bot ha scritto.
2. Deploy dell'ultima build buona, riavvia Steam-0 e controlla che parta (`Started.`) senza
   `[FAILED]`.
3. Aggiorna questo file (stati, data, problemi nuovi), commit, e push se il prompt di avvio lo
   chiede.
4. Riepilogo per l'utente: cosa è passato, cosa ha fallito e perché, cosa hai corretto (con i
   commit), cosa resta aperto e cosa richiede una sua decisione.

---

## Configurazione di riferimento (Steam-0, 30/09)

Tutte le istanze, su entrambi i PC, devono avere questi valori in `FirebotPreferences.cfg`. Il
29/09 sera Steam-1..16 sono state allineate a Steam-0 e verificate con un confronto chiave per
chiave; il 30/09 alle 16:10, al riavvio completo, di nuovo tutte e 17 (`start_bot_delay = 60`
ovunque, Map Missions `desc`). I valori auto-gestiti (`next_run_time_internal`, `last_done_date`, contatori del giorno)
non si copiano: il bot li scrive da solo.

Il template `tools/ConfigTemplate/FirebotPreferences.template.cfg` è questa stessa configurazione, e
`tools/ConfigTemplate/apply_template.ps1` la applica a un intervallo di istanze: a gioco chiuso (il
gioco riscrive il file quando esce), in UTF-8 senza BOM, e per le istanze sandboxate sia nel percorso
classico sia in quello del sandbox. Tiene i valori auto-gestiti e le due eccezioni qui sotto, e con
`-Check` mostra solo le differenze. Una chiave che il file non ha ancora viene solo segnalata: si
avvia l'istanza una volta con la DLL nuova (crea le sezioni mancanti), si chiude e si rilancia lo
script.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\ConfigTemplate\apply_template.ps1 -From 0 -To 16 -Check  # questo PC
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\ConfigTemplate\apply_template.ps1 -From 17 -To 31        # secondo PC
```

Un'eccezione, che dipende dalla macchina e non va copiata da Steam-0:

- `window_grid_first_instance`: il numero più basso delle istanze del PC (0 qui, 17 sul PC con
  Steam-17..31).

`[firebot_settings]`: `auto_start = true`, `start_bot_delay = 60.0`, `scan_interval = 5.0`,
`interaction_delay = 1.0`, `max_task_runtime = 120.0`, `debug_mode = true`, `shortcut_key = "F7"`,
`free_speedup_seconds = 170.0`, `low_resource_mode = true`, `target_frame_rate = 10` (dall'1/10; prima 15),
`render_quality_level = 0`, `window_width = 504`, `window_height = 316`,
`window_grid_enabled = true`, `window_grid_columns = 5`.

Task spento (`enabled = false`): dal 4/10 `warmachinestask` (scelta dell'utente: i gettoni
spedizione vanno solo al Personal Tree). Tutti gli altri accesi, compresi `oracleritualstask` e
`oraclesgifttask` (dal 10/10, con Steam-0 a livello 200; sotto il 200 non partono), `hallofheroestask` (dal 30/09), `minieventtask` (dal 30/09, al
posto di `massproductioneventtask` e `sigilsofprophecyeventtask`), `emblemmarkettask` (dall'1/10) e le azioni di background `hero_upgrade`, `auto_retreat`,
`flying_bonus_hunter`.

| Sezione | Impostazioni |
|---|---|
| `collectorquesttask` | `gear_chest_reserve = 10` (dal 17/10, al posto di `min_common_chest_reserve`: riserva per rarità della quest, da Wooden a Legendary) |
| `empowertask` | `min_reset_ratio = 1.0`, `min_adventure_minutes = 60`, `max_adventure_minutes = 0` (dal 17/10; dall'1/10 `360`, prima `2.0` / `60` / `120`) |
| `experimentstask` | `resource_type = "0"` |
| `guardiantrainingtask` | `guardian_index = 0`, `strange_dust_reserve = 10000` |
| `meteoriteresearchtask` | `recheck_interval_minutes = 60`, `min_meteorite_reserve = 3000` |
| `freepickaxestask` | `pickaxe_claim_threshold = 5` |
| `mapmissionstask` | `mission_time_order = "desc"` (dal 30/09; prima `asc`) |
| `pathofglorytask` | `recheck_interval_minutes = 60` |
| `talentstask` | `priority_overrides = ""`, `plan_only = false` |
| `hero_upgrade` | `sweep_interval_seconds = 15.0` (dall'1/10; prima `5.0`), `upgrade_target_slots = ""` |
| `auto_retreat` | `stall_minutes = 3.0`, `retreat_stages = 5`, `retry_minutes = 30.0` (dal 18/10) |
| `flying_bonus_hunter` | `poll_seconds = 2.0` |

Un file nuovo nasce invece con i default del codice, cioè i default F2P della Fase 0, diversi in
un punto: Empower `1.0` / `0` / `0` (il template ha in più il primo controllo a 60 minuti). Per questo su un'istanza nuova lo script va passato dopo il primo avvio.

---

## Stato per task

Legenda: ✅ verificato dal vivo · ⚠️ verificato in parte · ❌ mai girato dal vivo ·
🔄 logica cambiata di recente (28-30/09), da riverificare.

"Liv." è il livello personaggio sotto il quale il task non parte mai. "Default" è `enabled` in un
file di configurazione nuovo.

### Quests

| Task | Sezione | Liv. | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|:-:|---|
| Quests | `[queststask]` | - | on | ✅ | Claim di giornaliere e settimanali, solo i claim pronti (8 s a giro senza niente da reclamare). Le quest di Collector, Gamer, Merchant e Miner le reclamano già i loro task. Dal 30/09 la riga `[INFO] Quests: claimed N daily, M weekly.` dice quanti ne ha presi: il 30/09 alle 11 Steam-1 e -14 hanno reclamato 1 giornaliera a testa. |
| Beer Exchange | `[beerexchangetask]` | 15 | on | ✅ | Usa solo l'offerta pagata in birra, mai le due in gemme. 29/09: senza badge non apriva mai il mercato (lo `stormyButton` della Taverna non lo apre); ora entra da `actionButtons/shop` ("Market"), verificato dal vivo. |
| Collector | `[collectorquesttask]` | - | on | ✅ | Legge il progresso vero della quest ("Open 4 Chests") e apre le chest mancanti dalla più economica (Wooden, Iron, Common, poi Uncommon fino a Legendary se non c'è altro: la quest ha la priorità). Nello stesso giro apre 6 chest extra, solo Wooden/Iron/Common e mai Common sotto `min_common_chest_reserve`, pensate per dare oggetti da vendere al Merchant (l'1/10 si è visto che non ne danno: vedi Merchant). Jewel e celestial sempre tutte. 30/09, al reset: 17 quest su 17 da 0/4 a 4/4, ma ogni rarità apriva una sola chest (la schermata dei risultati cercata in `popups/` invece che in `menus/ChestOpening`), quindi la quest è stata fatta con 1 Wooden, 1 Iron, 1 Common e 1 Uncommon (più una Rare su Steam-11 e -16) e gli extra si sono fermati a 3/6. Corretto e verificato su Steam-2: 6 Wooden di fila in 20 s. **1/10, al reset:** catena corretta su tutte le 8 istanze che hanno fatto la quest (Steam-1: `'/Wooden': done, opened 4/4`, poi 6 extra; `Collector: 4/4 chest(s) for the quest, 6/6 extra`, 50-55 s). Sulle altre 9 il task ha letto le quest di ieri (vedi "Problemi noti", corretto); su Steam-0, con la correzione e la quest rimessa in coda, alle 11:08 `0/4 -> 4/4` con 4 Wooden e 6 extra. **2/10, al reset:** 17 su 17 `0/4 -> 4/4` entro le 10:06; la rilettura è scattata su Steam-12 e -16 (10:00:06 `4/4 right after the reset - read again later`, alle 10:06 `0/4 -> 4/4`), nessun `N/N -> N/N`. Il popup "New items" si chiude dentro l'apertura (1-3 volte per istanza) e ogni rarità arriva al conteggio pieno. **3/10, al reset:** 17 su 17 `0/4 -> 4/4` entro le 10:15; rilettura su 9 istanze (Steam-0, 2, 3, 5, 9, 11..14), ogni volta seguita da `0/4 -> 4/4`. **4/10, al reset (giorno del bot alle 10:02):** 17 su 17 a 4/4, e nessuna rilettura `right after the reset` subito dopo il reset: 13 `0/4 -> 4/4` entro le 10:15, Steam-3 `3/4 -> 4/4` e Steam-16 `2/4 -> 4/4` (i forzieri della sfida di Stardust contano anche per la quest), Steam-9 già a 4/4 alle 10:12 (riletta alle 10:17, `4/4 -> 4/4`), Steam-12 alle 11:03 (alle 10:02 `not on the Daily tab`, poi il gioco si è chiuso: vedi "Problemi noti"). **5/10, al reset:** 17 su 17 `0/4 -> 4/4` al primo giro (10:03-10:18), sempre `4/4 chest(s) for the quest, 6/6 extra`, nessuna rilettura e nessun `not on the Daily tab`. A fine giro restano aperti `popups/Rewards` (17 su 17, già il 4/10) e, su 4 istanze, `menus/ChestOpening`: li chiude il Watchdog un secondo dopo (vedi "Problemi noti"). **17/10, nuova regola (scelta dell'utente):** al posto delle 6 extra apre tutto quello che supera `gear_chest_reserve` (10) per ognuna delle rarità della quest (Wooden..Legendary), e tutti gli altri slot del tab per intero. I figli `jewelChest` e `celestialChest` dell'inventario sono template nascosti (log di Steam-0: `Element is hidden or inactive ... Content/jewelChest`), mai slot veri: gli slot hanno il nome del forziere (`/Wooden`, `/Golden`, ...), quindi prima i Golden e i celestial non si aprivano mai e si accumulavano. **Visto il 17/10 alle 11:45-11:50**, con la quest rimessa in coda su 0-34 (era già fatta) e Collector che dal 17/10 lavora anche su una quest già completa (`WorksWhenComplete`, 0 mancanti): sul secondo PC 69-104 forzieri per istanza al primo giro (Steam-17: Common 65, Uncommon 15, Rare 11, Epic 3, Iron 5, Golden 5), sul principale fino a ~210 (Steam-1: Common 125, Uncommon 36, Rare 28, Epic 23). Steam-0 ha aperto anche i celestial: gli slot si chiamano `/Comet` e `/Lunar` (2 e 1), e 7 Golden. Uno slot `/mysteryBox` compare nel tab e non si apre (0). Il primo giro sull'arretrato supera i 120 s di `max_task_runtime` (Steam-17: 104 forzieri in ~4 min, `timed out after 120s` a lavoro finito, riparte 2 min dopo): dal 17/10 Collector ha 900 s. **5/11, Mystery Box:** lo slot `/mysteryBox` del tab Chests apre `popups/MysteryBoxOpenPreview`, non `ChestOpenPreview`: dal 17/10 ogni giro cercava i bottoni nel popup sbagliato, perdeva 42 s (`giving up`) e le box restavano lì. Corretto: Steam-23 `'/mysteryBox': done, opened 47/47`, poi la catena x10 sulla schermata dei risultati. **5/11, Oracle's Gift:** anche `/oraclesGift` ha il suo popup (`OraclesGiftOpenPreview`): 0 aperture su 21 tentativi, Steam-0 ne teneva 36. Corretto: Steam-1 `opened 37/37`. Dopo un avvio la lista del tab Chests è lenta: il task aspetta che compaia. Gli altri 13 tipi si aprivano già tutti. |
| Gamer | `[gamerquesttask]` | 15 | on | ✅ | Legge il progresso vero ("Play 10 times") e gioca a x1 una carta per ogni giocata mancante, finché ci sono gettoni (li spende solo questa quest). 30/09, al reset: Steam-0 da 0/10 a 10/10 con 20 gettoni (39 s), e così sulle istanze con gettoni; Steam-6 con 5 gettoni si è fermato a 5/10, Steam-11 con 0 gettoni a 0/10, e riprovano ogni ora. 1/10, al reset: 14 su 15 a 10/10, Steam-11 a 3/10 con 3 gettoni. Dal 30/09 le giocate sono in `GamerQuestTask.Play`, usato anche dalle sfide degli eventi (riga `Tavern: N draw(s) to play, T token(s)`). 3/10, al reset: 17 su 17 `0/10 -> 10/10` entro le 10:04. 4/10, al reset: 17 su 17 `0/10 -> 10/10`. 5/10, al reset: 17 su 17 `0/10 -> 10/10` (10:03-10:19). |
| Merchant | `[merchantquesttask]` | 30 | on | ✅ | Legge il progresso vero ("Sell 10 items") e vende quanti oggetti mancano, scelti per nome visibile e in quest'ordine: Midas' Touch, Scroll of Health, Scroll of Damage. Mai Scroll of Speed né altro (oro e meteoriti istantanei, barili). La riga `[INFO] Sell grid:` elenca nomi e quantità veri. 30/09, al reset: 12 istanze a 10/10; le altre 5 si sono fermate a 6-9/10 perché avevano finito proprio quei tre oggetti (es. Steam-1: 5 Damage, 3 Health, 1 Midas = 9), mai venduto altro. Più oggetti arriveranno dalle 6 chest extra di Collector, ora corrette. Dal 30/09 l'Exotic Upgrade del giro si compra solo con l'icona `exoticCoin64` (vista dal vivo su tutti i 12 upgrade) ed è confermato dal contatore delle monete (`Exotic upgrade '<nome>': coins X -> Y`); **1/10, al reset:** upgrade comprato su tutte le 15 istanze che hanno fatto la quest, sempre confermato dal contatore (es. Steam-1 `coins 1736 -> 488`, Steam-3 `941 -> 29`). Quest a 10/10 su 8 istanze; 7 si sono fermate a 3-9/10, ancora per mancanza dei tre oggetti (Steam-3: 2 Damage e 1 Health), anche dopo le 6 chest extra di Collector. I forzieri non li riforniscono: i 90 Wooden/Iron aperti quella mattina su 9 istanze hanno dato un solo Midas' Touch, e gli Scroll vengono dalle missioni avventura (wiki). **Dall'1/10 (scelta dell'utente)**, finiti i tre, la quest si completa con i potenziamenti da battaglia che il bot non usa mai, in quest'ordine: Totem of Annihilation, Totem of Agony, Guardian's Rune, Dragon Armor (decine su ogni account). Mai Drums of War (aumenta il gold dei consumabili tenuti per l'uso a mano), mai Speed, gold istantaneo o barili. Le sfide degli eventi vendono ancora solo i tre. Verificato su Steam-3 alle 12:04: `sold 0/5` dai tre, poi `sold 5/5` dalla riserva, quest `5/10 -> 10/10`, upgrade esotico comprato. **Secondo PC, 1/10 alle 14:53-14:55** (account a livello 30-59, quasi senza i tre oggetti): 12 quest ferme a 2-9/10 tutte a 10/10, 4-7 vendite dalla riserva ciascuna (Steam-27: Midas x1, poi `sold 7/7`, `2/10 -> 10/10`). Le griglie prima della vendita sono in `2026-10-01-fleet\sell-grids-1455.txt`: al giro dopo Scroll of Speed, oro, barili e Drums of War devono avere le stesse quantità. **2/10, al reset:** 17 quest su 17 a 10/10 (Steam-8, -10, -12, -15 con 2-5 vendite dalla riserva), upgrade esotico comprato su tutte e 17, sempre confermato dal contatore. **3/10, al reset:** 17 su 17 a 10/10 (Steam-9, -11, -13 con 4 vendite dalla riserva, Steam-10 con 2); upgrade esotico su 16, confermato dal contatore; su Steam-0 nessun upgrade pagabile (in quel caso il task non scrive niente). **Secondo PC, verificato al reset del 2/10:** sulle 11 istanze con la griglia dell'1/10, nessuna quantità scesa per Scroll of Speed, Pouch/Bucket/Crate/Barrel of gold e Drums of war (Steam-19: Speed da 7 a 13, il resto uguale; vendute 5 Damage e 3 Health, poi 2 dalla riserva). Merchant 10/10 su tutte e 18. **4/10, al reset:** 17 su 17 a 10/10 (Steam-9, -10, -11 con 1, 4 e 6 vendite dalla riserva), upgrade esotico comprato su tutte e 17, sempre confermato dal contatore. **5/10, al reset:** 17 su 17 `0/10 -> 10/10`, tutte e 17 coi soli tre oggetti (nessuna vendita dalla riserva: Steam-8 e -9, con Midas a 0, 6 Damage e 4 Health), upgrade esotico su tutte e 17 confermato dal contatore (es. Steam-0 `2324 -> 116`). |
| Miner | `[minerquesttask]` | 50 | on | ✅ | Legge il progresso vero e colpisce una volta per colpo mancante, a 1 piccone per colpo (`hitButton/costText`; su alcuni account il selettore x1/x5 è nascosto). 30/09, al reset: 17 su 17 a 5/5, ma su 8 la rilettura subito dopo i colpi diceva 0-4/5 (la schermata delle quest resta indietro di qualche secondo): al giro successivo tutte a 5/5 senza altri colpi, quindi costa solo un controllo di 4 s un'ora dopo. Il 29/09 invece Steam-16 aveva perso davvero 2 colpi su 5 (35 picconi, poi 32). Dal 30/09 ogni colpo è confermato dal contatore dei picconi (sceso di 1, altrimenti riclicca, al massimo 3 volte) con una riga `[ArcaneCrystal] click n/3: pickaxes X -> Y`: vista dal vivo il 30/09 sui 10 colpi della sfida di Decorated Heroes (tutti al primo click, 31 → 21), che usa gli stessi passi (`MinerQuestTask.HitCrystal`, riga `Arcane Crystal: N hit(s) to do, P pickaxe(s)`). **1/10, al reset:** 15 quest su 15 da 0/5 a 5/5 con 5 picconi esatti, e la rilettura subito dopo dava già 5/5 (Steam-13 e -16 vedi Collector); il riclick è servito 4 volte (Steam-0, 2, 4, 7: `click 1/3: pickaxes 18 -> 18`, poi `click 2/3: 18 -> 17`). **2/10, al reset:** 15 su 17 a 5/5, ogni colpo al primo click. Steam-0 aveva un solo piccone (`0/5 -> 1/5`, poi `0 pickaxe(s)` ogni ora: vedi Free Pickaxes; alle 16:06 la quest era `5/5` senza colpi del bot, e il badge dei picconi si era spento alle 15:53 senza un suo giro); su Steam-12, con 92 picconi, nessun click è andato a segno (vedi "Problemi noti"). **3/10, al reset:** 17 su 17 a 5/5, 13 subito e 4 al giro delle 11:02. Chi ha colpito tra le 10:01:36 e le 10:01:55 (le 9 istanze con la rilettura di Collector, dove Miner parte prima) ha visto i colpi in ritardo: Steam-12 e -13 3 click a vuoto (`82 -> 82`), Steam-14 3 colpi e poi 3 a vuoto, Steam-0 colpi contati a scatti (`3 -> 0`), e alle 10:01:53 il contatore è sparito su Steam-2, -5, -9, -11 (`101 -> 0`). Alle 11:02 i click "a vuoto" risultavano presi: Steam-12 e -13 picconi scesi di 3 e quest a 3/5 (2 colpi, `3/5 -> 5/5`), Steam-14 già 5/5 (6 colpi in tutto, un piccone in più). Chi ha colpito dalle 10:02:48 (8 istanze) 5/5 al primo click. **4/10, al reset:** 17 su 17 `0/5 -> 5/5` al primo giro (10:05-10:16), 85 colpi tutti al primo click. **5/10, al reset:** di nuovo 17 su 17 `0/5 -> 5/5` al primo giro (10:04-10:20), 85 colpi tutti al primo click. |

### Town

| Task | Sezione | Liv. | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|:-:|---|
| Daily Store Offers | `[dailystoreofferstask]` | - | on | ✅ | Check-in giornaliero e le due mystery box gratuite. Entra solo dai badge CheckIn/MysteryBox: il `storeButton` dell'HUD non apre niente. Una volta reclamato il check-in del giorno (`last_done_date`) aspetta il reset delle 10:00. 30/09: dopo il reset ha reclamato su 17 istanze su 17 (`Next` alle 10:00 del giorno dopo, badge spenti). **4/10:** col giorno del bot alle 10:02, su Steam-2, -11, -13, -14, -15 il badge ha fatto partire il task tra le 10:00:15 e le 10:01:42: check-in reclamato (badge spento subito dopo), ma registrato sul giorno di ieri, e da lì un giro a vuoto da 10 s ogni 30 minuti per tutto il giorno (così anche Steam-12, riavviato alle 10:06 a check-in già fatto). Corretto (7b2214b): un check-in reclamato prende il giro successivo dal countdown del negozio, cioè dal reset di domani. Sul secondo PC (build del 3/10) lo stesso al reset del 4/10: 4-11 giri al giorno per istanza (Steam-23 check-in alle 10:00:46, poi ogni 30 minuti fino alle 14:38); dalle 14:49 ha la correzione. **Verificato il 5/10:** Steam-9 alle 10:00:20 e Steam-16 alle 10:01:00, partiti dal badge prima delle 10:02, hanno reclamato e preso `Next: 10/06/2026 10:02:00`, nessun giro a vuoto dopo. Il loop da 30 minuti delle istanze che avevano reclamato prima del rollout (Steam-2, -11..-15: 40 giri da 10 s ciascuna dal riavvio del 4/10) è finito al claim di oggi (10:14-10:25), anche lì con `Next` a domani alle 10:02. Su Steam-4 e -8 il primo giro (10:07) non ha trovato il negozio aperto, per la disconnessione del gioco (vedi "Problemi noti"), e ha reclamato al giro dopo, 30 minuti più tardi. |
| Ancient Artifact | `[ancientartifacttask]` | 15 | on | ✅ | **18/10.** Badge `AncientArtifact`, altrimenti ogni 6 h. Città → Taverna; se la campanella di `helpCanvas/createArtifactButton` (`/notification`) è accesa, un click crea l'artefatto, senza conferma. Visto su Steam-9: `can create=True`, dopo il click badge e campanella spenti e il gioco apre il menu Achievements (lo chiude il watchdog). Le statistiche all'avvio hanno `AncientArtifactsCrafted`, per contare le creazioni. |
| Engineer | `[engineertask]` | 50 | on | ✅ | Strumenti ogni 6 ore. Verificato dal badge (anche il 29/09); la strada dall'edificio (popup GarageSelection) è corretta ma non riverificata: col badge la schermata è già aperta e il `townButton` è nascosto. Non si può provare dal vivo: il timer del task scade quando gli strumenti sono pronti, cioè quando il badge è già acceso (1/10: 34 giri nella flotta, tutti dal badge). |
| War Machines | `[warmachinestask]` | 50 | on, dopo il Tree a 50 | ⚠️ | **7/11 (scelta dell'utente): prima il Personal Tree.** Finché `ToLPersonalUpgradeHandler.personalTreeLevel` è sotto 50 il task non compra niente e scrive `Waiting for the Personal Tree: level N of 50`; a 50 riparte da solo, quindi `enabled` resta `true`. Il badge `Warmachines` intanto resta acceso, ed è voluto. Navigazione e stop sul popup CurrencyMissing verificati, un livellamento completo no. Consuma gli stessi gettoni spedizione del Personal Tree, che la guida mette prima. **4/10, spento anche sulla flotta e nel template (scelta dell'utente).** Era acceso dal 29/09 su tutte le istanze: il livello di una war machine costa 500 gettoni spedizione per 100 xp (wiki), e il task partiva dal badge ogni 1-6 ore (11-30 s a giro) e li finiva prima di Tree of Life, che trovava sempre `costs more tokens`. Dopo il rollout delle 12:36 nessun giro di War Machines e `Started. Enabled tasks: 39 of 42`. **5/11, riacceso su tutta la flotta e nel template (richiesta dell'utente: rail vuoto).** Il badge vuol dire livello comprabile, e aprire la schermata non basta (15 click, ancora acceso). Steam-17: `4 click(s), out of tokens or components: True` e badge spento. Per tornare a tenere i gettoni per il Tree of Life: `enabled = false`, ma il badge torna acceso. |
| War Machine Blueprints | `[warmachineblueprintstask]` | 50 | on | ✅ | Ogni 12 h. Sceglie dai dati del gioco (`WarMachine.blueprintUpgradesDict`, `ReachedSoftCap()`), clicca la riga del tab blueprint (`WMBlueprintUpgradeInteraction`) e conferma dal livello che sale. Ordine (`BlueprintPlanner`): prima la formazione della campagna, attributo del ruolo prima (tank: armor, health, damage; damage e healer: damage, health, armor), livello più basso prima; poi le macchine fuori formazione, per le milestone. Si ferma quando il prossimo costa più dei blueprint rimasti. Ogni giro scrive `[INFO] Blueprints A -> B, N levels, stop: ...` con l'elenco e le milestone. 19/10 su Steam-28: 78 livelli, 8803 → 33, 244 s, nessun FAILED; le milestone sono bonus dell'account (`AllAttributes`, `RainingGold`, `Prestigious`), da qui il giro sulle macchine fuori formazione (non ancora visto dal vivo: la formazione di Steam-28 non era al cap). **Rollout su 0-31 il 19/10:** primo giro senza FAILED su 1-31 (17-31: 75-80 livelli, ~9.000 blueprint ciascuna, 260-290 s; 1-16: 100-193 livelli, 13.700-25.600 blueprint, 280-684 s; Steam-16 e Steam-31 con tutte le macchine al cap, 2330 e 628 avanzati). Steam-0 (155 blueprint) falliva: `upgradeCostSingle` è giusto solo dopo che il tab ha mostrato la macchina (lo dava sotto 155 per un livello da 170, bottone non cliccabile), ora il costo è `100 + 5 × livello`. Al primo giro la riga della Thunderclap non era comparsa dopo il click sul riquadro; al secondo sì: se ricapita, il task scrive `[INFO] ... not shown: tab on ...` con lo stato dei riquadri e riprova con `InvokeAction()` del riquadro. |
| War Machine Rarity | `[warmachineraritytask]` | 50 | on | ✅ | Badge `WarMachinesRarity`, altrimenti ogni 12 h. Macchina per macchina in ordine di griglia, alza la rarità solo se il costo è in Tools (`toolsIcon64`); conferma dal contatore Tools che scende. Il contatore (`counters/currencyInteraction (Tools)`) esiste solo col tab rarità aperto: letto prima dava -1 (corretto il 30/09). 30/09 dopo il rollout: Steam-2 e Steam-3 hanno alzato `warMachineSquare (1)` per 10.000 Tools (10468 → 468, 10271 → 271); gli altri 13 account non arrivavano al costo. |
| Guardian Training | `[guardiantrainingtask]` | - | on | ✅ | Dal 26/11 (`GuardianPlanner`): ogni guardiano sbloccato all'evoluzione 5 in ordine Vermilion, Grace, Ankaa (si sblocca con Vermilion e Grace a 5), Azhar (Personal Tree 50), poi tutti a 10, poi `guardian_index`. Uno pronto a evolvere non si allena: il training passa al successivo finché Guardian Evolution non lo evolve, e intanto niente illuminazioni. La Strange Dust sopra `strange_dust_reserve` (10.000) va in illuminazioni sullo stesso guardiano, 20 a click, confermate dal contatore della dust. Scelta per nome dai dati del gioco (`GuardianInteractionSquare.guardian`): l'ordine degli slot non è fisso (Steam-17: Grace in `guardian (0)`). `evolutionStage` conta le evoluzioni fatte (0 su Grace mai allenata), il log scrive +1 come la wiki. Steam-17, 26/11 21:30: `Guardians: Vermilion evolution 3 level 7, Grace evolution 2 level 1, Ankaa locked, Azhar locked; training Vermilion`, poi `Enlightened Vermilion 68 times: Strange Dust 12134 -> 10774`, fermo al livello 10 (pronto per l'evoluzione da 600). `GuardianTrainingTask.Enlighten` illumina lo stesso guardiano per le sfide degli eventi. |
| Guardian Evolution | `[guardianevolutiontask]` | - | on | ✅ | Badge `GuardianEvolution`, altrimenti ogni 12 h. Evolve ogni guardiano col bottone cliccabile e il costo in Strange Dust (icona `strangeDust64`); conferma dal bottone che cambia o sparisce. 30/09 dopo il rollout: Steam-13 (13:29) e Steam-14 (13:59, col badge acceso dopo il primo giro) hanno evoluto Vermilion per 300 Strange Dust; il badge apre Magic Quarters già sul guardiano e dopo il click il bottone sparisce. Gli altri 15 account non avevano evoluzioni pronte (Steam-0: serve livello 10, costo 600). **5/11:** un guardiano "Ready to Evolve" accende `GuardianTraining` (campanella sul tab Evolution, Steam-18 e -19), non `GuardianEvolution`: il badge restava acceso fino al controllo delle 12 h. Ora parte anche da quello. |
| Experiments | `[experimentstask]` | 120 | on | ⚠️ | Claim verificato. Default `resource_type = "0"` (solo Dragon blood). |
| Oracle Rituals | `[oracleritualstask]` | 200 | on | ✅ | **10/10, Steam-0 a livello 200 (de76bf1).** Quattro rituali in griglia (Harmony, Serenity, uno bloccato fino all'Oracle livello 6, Concentration), 40 minuti l'uno, uno alla volta: avviato uno, gli altri `startButton` non sono cliccabili. Il task reclama i rituali finiti, avvia il primo avviabile in ordine di griglia e torna quando finisce (timer del rituale, o "New rituals in" se non ce n'è nessuno in corso). Dalla Città l'Oracolo si apre sul tab "Oracle" e `ritualSubmenu` non esiste finché non si clicca `submenuButtons/rituals`; il badge `OracleRituals` lo apre già lì (per questo il primo giro, dal badge, aveva avviato Harmony, e quelli senza badge non leggevano niente e riprovavano ogni 2 minuti). Visto alle 16:13: badge acceso a rituale finito, `Oracle rituals: claimed 1, started 1, next run 10/10/2026 16:53.`, Oracolo richiuso, nessun popup lasciato; alle 16:54 di nuovo `claimed 1, started 1, next run 17:34` (il terzo). Copre anche la nona quest giornaliera del livello 200, "completa 2 rituali": 20 s dopo il claim del secondo rituale si è acceso il badge delle quest e Quests ha scritto `Quests: claimed 1 daily, 0 weekly.` (16:54:32). |
| Oracle's Gift | `[oraclesgifttask]` | 200 | on | ✅ | **10/10, Steam-0 (de76bf1).** Il regalo gratuito sta nello store dell'Oracolo (`menus/OracleStore`, tab Extreme Value Bundle, `items/oraclesGift`), che si apre dal badge `OraclesGift` o da Città → Oracolo → `submenuButtons/store` ("Market"); prima il task aveva solo il badge e un path vecchio (`valueBundles/Scroll View/...`). A 10 fps lo store compare 2-3 s dopo il click, e il countdown `renewText` (visibile solo dopo il claim) si legge vuoto per un attimo: il task li aspetta. Visto dal badge: claim, countdown comparso, `Next: 10/11/2026 10:02:00` (il rinnovo cade alle 10:00); dopo un riavvio il badge era spento e il contatore `currencyInteraction (OraclesGift)` diceva 1 (subito dopo il click ancora 0). Visto dal tab Market a gift già preso: `Oracle's gift: gifts 1 -> 1, renews 10/11/2026 10:02.` I regali restano nel contatore: aprirli non è gestito. **22/10:** dal 22/10 il badge resta acceso a regalo già preso (il 21/10 si spegneva) e apre lo store sul tab che ha il pallino: 11 letture su 13 non trovavano il regalo (`renews 01/01/0001`) e il task riprovava ogni 2 minuti, 23 s a giro. Dal 1d97cae il task clicca da sé il tab `valueBundles`, scrive `Oracle's store: lit tabs [...]` e, se il pallino è sul tab giornaliero, prende l'`oraclesGift` di quel tab quando è libero (`daily tab gift, gifts A -> B`). Da vedere al prossimo badge acceso quale tab lo tiene acceso. |
| Oracle Blessings | `[oracleblessingstask]` | 200 | on | ✅ | **22/10, Steam-0 (af46e90).** Il badge `OracleBlessings` (nel rail della 3.61, nessun task lo leggeva: i glifi dei forzieri celesti si accumulavano) apre l'Oracolo; il task clicca `submenuButtons/blessings`, e su ogni `blessingsSubmenu/blessings/blessing (N)` con `notification` acceso apre il popup `popups/OracleBlessingPreview`, preme `buyUpgradeButton` e lo chiude. Un livello per benedizione a giro: il badge lo fa ripartire. Primo giro, dal badge: 7 pallini accesi su 13, `Oracle blessings: upgraded 7.`, 30 s, Oracolo richiuso. Senza un `NextRunTime` il task ripartiva ogni 2 minuti a badge spento (`upgraded 0`, 17:22-17:40); dal 1d97cae ricontrolla ogni 6 ore e il badge lo riporta prima: visto alle 17:47 `upgraded 0`, `Next: 23:47`. Struttura di Oracle e OracleStore identica tra 3.60 e 3.61 (dump degli asset). |
| Amulet Shop | `[amuletshoptask]` | - | on, `dry_run` | ⚠️ | **26/10, primo acquisto vero su Steam-10**: Conquest, gemme 4.144 -> 2.144, passando dal popup `SpendConfirm` (`bg/confirmButton`); Alle 21:04 `dry_run = false` su Steam-0..31 (0bc2dd5) con lo stato del giorno azzerato: 32 letture su 32, un solo `buy`, Steam-11 Conquest (4.260 -> 2.260); gli altri saltano per tier 0 (golden key), tier 2-3 senza le gemme per tenere coperti Conquest/War, o già posseduto (Steam-10). **22/10, dry run su Steam-0..31 (174a528).** Decisione da `AmuletPlanner` (AMULETS_PLAN.md), dati letti dal gioco (`AmuletDataHandler.TryGetDailyAmuletCode`, `AmuletHandler.amulets`, gemme da `CurrencyHandler`), una riga ogni ora. Primo giro alle 19:37-20:04: letture riuscite su 32 istanze su 32; gli acquisti fatti a mano dall'utente compaiono come posseduti (Steam-2 Conquest e Steam-17 Exploration, gemme -2.000 lo stesso giorno). L'amuleto del giorno può essere uno già posseduto (Steam-1..4 Conquest, Steam-17 Exploration: `already owned`) ed è lo stesso su gruppi di account (Luck su 8 istanze di Steam-19..30, Tinkering su Steam-5..7, Damage su Steam-10..11). Nessun `buy` il 22/10: chi ha più di 2.000 gemme aveva un tier 3 (Steam-5..7 Tinkering, Steam-13 Production: servono 6.000) o un amuleto in golden key (Steam-10..11). Da vedere dal vivo, al primo `buy`: pulsante `store` della Città, tab `amuletsButton`, carta `dailyAmuletStore` (`Amulet card: ...`). Acquisti veri solo con `dry_run = false`, per istanza, con l'ok dell'utente. |
| Formation | `[formationtask]` | - | on, solo log | ⚠️ | **23/10, Steam-0, dry run.** Una volta al giorno (alle 10:02) legge dal `HeroDeck` attributi attuali e di base di ogni eroe sbloccato, mercenari compresi, e i moltiplicatori dell'account; scrive la squadra in battaglia, la migliore (`FormationPlanner`) e l'obiettivo. Formula del danno verificata contro `BattleHero.DPS`; fattore del leader = leadership / team bonus (≈15 su Steam-0). Primo giro alle 15:08: stessi 5 eroi in battaglia, ma il leader migliore è Talia e non Cirilo (x7,01); obiettivo Muriel, Talia, Burt, Cirilo, Astrid (bonus rage ed energy). **Cambio del leader verificato alle 15:23** (`dry_run = false` solo su Steam-0, utente davanti al gioco): Party aperto, tocco sul `battleFormationMover` di Talia (`heroSlot1`), pannello del leader con 'Talia', `setLeader`, chiusura senza popup, `leader now Talia`. **Scambi dal mazzo verificati il 23/10** su Steam-28 (16:01, Boris -> Muriel, leader Burt, x2,73), poi su tutta la flotta 16:06-17:38: 23 istanze su 32 cambiate e rilette "as planned", 9 sotto il 10% lasciate com'erano. Steam-1 non trovava Valerius (ritratto `avatarValerious164`) e Steam-15 leggeva il mazzo vuoto: corretti (2c0e6c7) e rifatti alle 16:55. Controllo giornaliero alle 11:02, `dry_run = false` nel template. **DPS verificato alle 17:49** su 6 istanze (`Formation dps check`): a parità di livello d'oro il DPS del gioco meno il calcolo è la stessa costante per tutti gli schierati, e il leader sta sopra di esattamente `leadership - team bonus`, anche negativo (Steam-2 -0,73, Steam-24 -0,62). Eccezione: Muriel su Steam-28, +0,39 non spiegato. **24/10, obiettivo e investimenti:** l'obiettivo è salvato nel cfg (`target`) e cambia solo col +20%; Hall of Heroes dà enchant di tier 1 a formazione + obiettivo e rarità prima all'obiettivo. Su Steam-0 alle 16:33: `target new` (Talia, Ina, Burt, Cirilo, Astrid), `Invested in (formation + target)`, piano del gear su Ina e Astrid. |
| Firestone Research | `[firestoneresearchtask]` | - | on | ✅ | Priorità in ordine: Raining Gold, Firestone Finder, Firestone Effect, Trainer Skills, Expeditioner; poi il primo nodo mai toccato. Il livello si legge dal numero prima della barra (`'Level 33/50'` → 33). 30/09: `fresh` visto su Steam-5 e -6 (`Selected research #1 ... (priorityRank=none, fresh)`), e le priorità scelte sulle altre (rank 1, 3, 4). 1/10: eccezione dopo l'avvio di una ricerca, corretta (vedi "Problemi noti"). |
| Meteorite Research | `[meteoriteresearchtask]` | - | on | ✅ | Priorità: Raining Gold, Firestone Finder, Firestone Effect; poi il primo nodo sbloccato con un costo. Un livello a giro (costi 200-1.000 meteoriti, niente timer). Mai sotto `min_meteorite_reserve` (3000). Ogni giro scrive `[INFO] Meteorite balance N ('testo'), reserve 3000.` 30/09: col saldo sopra 3.000 (fino a 14.114 dopo gli sblocchi di Hall of Heroes) sceglie Firestone Effect (`priorityRank=2`) su Steam-12..14 e il primo nodo disponibile altrove, dove i nodi prioritari (terzo strato) non sono ancora sbloccati. **Bug corretto l'1/10 (d38ba2d):** il carosello si apre sull'ultimo albero visto e la scansione andava solo avanti, quindi gli alberi precedenti non venivano mai guardati: trovava un nodo solo il primo giro dopo l'avvio del gioco (Steam-0: acquisti in 2 giri su 12; Steam-14 solo al primo giro di ognuna delle sue 4 sessioni) e i meteoriti si accumulavano (9.000-14.000 su Steam-12..16). Ora la scansione torna prima a `tree1`. In più, senza nodi prioritari, sceglieva il primo nodo con un costo e non il più economico (Steam-0: Skip wave a 800 con 450 disponibili, accanto a nodi da 500 e 600). Visto dal vivo su Steam-14: da `Tree II` a `tree1` (tutto al massimo), poi `tree2`, un nodo scelto in 4 giri di fila (prima solo al primo). Un dump dell'1/10 mostra cosa c'è: su Steam-0 e -14 `tree1` è tutto `Level N - Max`, in `tree2` sono sbloccati 4-8 nodi da 500-800 e gli altri chiedono un livello (`Requires: Level 4`). **Secondo bug, corretto l'1/10 (96ef59a):** dopo un acquisto il bot ricliccava il nodo per leggere il costo seguente e chiudeva anteprima e Biblioteca entro 1-3 s; da lì il gioco non apriva più nessuna anteprima fino al riavvio (tutti i click dei giri successivi senza anteprima: era il vero motivo per cui comprava solo il primo giro di ogni sessione). Riprodotto su Steam-16 con un solo livello comprato. Il gioco riabilita le ricerche 5 s dopo un acquisto (`MeteoriteResearchHandler`, `reenableCompleteMeteoriteResearchTime = 5`). Ora i livelli si comprano dall'anteprima aperta una volta, dopo l'ultimo acquisto il bot non tocca niente per 6 s, e un giro fa un nodo solo: se ha comprato, il successivo parte dopo 1 minuto con la Biblioteca riaperta. Visto su Steam-8: acquisto alle 20:32, giri delle 20:34 e 20:37 con tutte le anteprime lette. Per le prove Steam-16 e Steam-8 hanno comprato sotto la riserva (riserva abbassata a mano: 3.200 e 800 meteoriti, nodi scelti dal bot). **Correzione confermata il 2/10:** in 18 h 68 acquisti su 16 istanze (fino a 8 per account), e nessun giro dopo un acquisto senza anteprime; saldi alle 16:00 tra 2.977 e 3.611, Steam-8 e -16 tornati sopra la riserva da soli. **Secondo PC, 3/10 dalle 02:05** (prima volta con le due correzioni): saldi accumulati fino a 14.300; 6 livelli per giro dall'anteprima aperta (`'Expose Weakness' for 250: balance 12151 -> 11901`, poi 11651 ... ogni 1,2 s), un giro ogni ~3 minuti, 12-36 livelli per istanza in 45 minuti, fino a Raining gold. Alle 02:50 tutte e 18 ferme tra 3.043 e 3.986, nessun acquisto sotto 3.000; ogni acquisto confermato dal saldo (4 su ~500 scesi di 1 meteorite in meno: il guadagno durante il click). |
| Empower | `[empowertask]` | - | on | ✅ | Solo a rapporto `min_reset_ratio = 1.0`, cioè il "+100%" della guida; i limiti di tempo sono spenti. Lettura dei Firestone corretta il 29/09: oltre T il gioco scrive due lettere minuscole (aa = 1e15, poi ×1000 per lettera). Su Steam-0 i testi erano `'1,79bl'` e `'65,67bl'`, letti come 0 (416 letture su 416 nei log del 26-29/09); ora escono 1.79E+126 e 6.567E+127, rapporto 0,03. Reset vero visto il 29/09 alle 17:53 (per il limite di 2 h del cfg vecchio): i Firestone del Temple sono passati da `65,67bl` a `98,33bl`, cioè esattamente i `32,62bl` trovati (+50%, rapporto letto 0,5). **Confermato il 3/10 che il rapporto letto è il guadagno vero:** sui 72 empower di Steam-0..16 dalle 18:03 del 2/10, i Firestone del Temple letti dopo sono quelli di prima più i trovati, entro lo 0,3% (l'arrotondamento del testo), con rapporti da 0,55 (empower forzato a 6 h) a 1,58. **1/10, dai log del giorno:** tutta la flotta aveva il cfg di Steam-0 (`min_reset_ratio = 2`, limiti a 60/120 minuti), quindi il +200% non arrivava mai e ogni empower era forzato a 2 h, con rapporti tra 0,21 e 1,84 (in calo nel corso della giornata, es. Steam-1 da 0,88 a 0,37). Dall'1/10 (scelta dell'utente) la flotta è a `1.0` / `60` / `360`: empower a +100% come dice la guida, con un tetto di sicurezza a 6 h. Attenzione: il rapporto rallenta molto al muro degli stage; al ritmo di fine avventura, ad arrivare a +100% servirebbero da 0,4 h in più (Steam-3, -7) a 6-8 h (Steam-5, -10, -16), quindi su quegli account l'empower arriverà al tetto delle 6 h. Primo empower col cfg nuovo su Steam-7 alle 14:31: `Adventure time: 01:55:11 ... Ratio: 1.08 (need 1 after 01:00:00, or force empower after 06:00:00)`, Temple da `16,02ar` a `33,33ar` (= 16,02 + 17,31 trovati). Da rileggere dopo un giorno: a che rapporto e dopo quanto avviene ogni empower (`Adventure time: ...` subito prima di un'avventura che riparte da 0). **Riletto sul secondo PC** (account a livello 30-59, 1/10 14:47 → 2/10 23:29, 18 istanze): 170 empower, 145 a rapporto 1,00-1,18 (mediana 163 minuti di avventura), 25 forzati dal tetto delle 6 h con rapporto 0,41-0,98 (Steam-29: 3 su 5; Steam-18 tre di fila con rapporto in calo 0,96 → 0,73 → 0,53, poi di nuovo +100% in 106 minuti). Rapporti sopra 1,2 solo quando il +100% arriva prima dei 60 minuti minimi (Steam-21: 2,06 e 2,8). Nessun empower sotto il rapporto prima delle 6 h. Dal 30/09 una lettura vuota (Temple non aperto, di solito per i popup d'avvio) riprova dopo 5 minuti invece di aspettare `min_adventure_minutes` da un tempo letto 0: prima costava un'ora (Steam-12, -13, -15 dopo un riavvio). Verificato su Steam-4, -8, -10, -14; Steam-4 (rapporto 14,4) e -8 (oltre 2 h) hanno poi fatto l'empower. 30/09: il Tempio a volte compare qualche secondo dopo il click, e letti subito i tre testi erano vuoti (~20 giri su ~630 nella flotta, `[FAILED] Temple's Firestones read as 0 from ''`); ora aspetta fino a 5 s il testo, altrimenti riprova fra 5 min. Verificato su Steam-10 il giro normale (5 s). **Cadenza col cfg `1.0` / `60` / `360`, dalle 22:00 dell'1/10 alle 16:00 del 2/10** (il primo empower di Steam-2..11 e -14, tra le 00:43 e le 02:51, è al tetto per un'avventura iniziata prima del riavvio): Steam-0 10 empower, uno ogni ~1 h 45 a rapporto 1,1-3,0; Steam-1 14, ogni ~1 h 15, rapporto 1,0-9,2; Steam-2, -3, -7 10-11, ogni 1 h 05-1 h 40, rapporto 1,0-5,0; Steam-4 e -5 8, ogni 1 h 15-2 h, rapporto 1,0-1,8. Gli account al muro degli stage: Steam-11, -13, -15, -16 ogni 1 h 45-5 h 45, sempre a 1,0-1,05 (mai al tetto); Steam-6, -8, -12 un po' a 1,0 (3-5 h) e un po' al tetto a 0,67-0,94; Steam-9, -10, -14 quasi sempre al tetto delle 6 h, a 0,63-0,94. Dove il +100% arriva prima dei 60 minuti (Steam-1: 9,2 a 1 h 15) è `min_adventure_minutes` a decidere. **17/10, Empower solo al muro e senza tetto (scelta dell'utente):** su Steam-0 (record 917) l'empower arrivava a ~1 h 52 mentre la squadra saliva ancora: i Firestone trovati crescono di circa 100 volte ogni 5 minuti vicino alla cima (06:44 `Ratio: 0.01`, 06:49 `0.88`, 06:54 `44.77` → empower; 10:34 `0.12`, 10:39 `29.33` → empower), quindi il primo controllo sopra 1,0 cadeva in piena salita. Ora il rapporto conta solo quando AutoRetreat ha visto lo stallo (`AutoRetreat.HitWall`; con AutoRetreat spento decide solo il rapporto) e `max_adventure_minutes` è 0 nel template. La riga del log finisce con `at the wall: True/False`. Sugli account fermi al muro con il rapporto lento (Steam-9, -10, -14) l'empower ora aspetta il +100% vero invece di essere forzato a 6 h con 0,6-0,9. Da rileggere dopo un giorno: rapporto e stage massimo a ogni empower di Steam-0. **18/10:** su Steam-17..31 il tempo dell'adventure si leggeva sempre `00:00:00` (0 letture buone su ~500 dal 17/10; Steam-32..34 sempre buone, mai oltre 9 h), e `min_adventure_minutes = 60` bloccava ogni empower con rapporti da 10 a 3429. `TimeParser` legge ora anche il formato a unità (`2d 5h`, quello delle statistiche: `TotalTimePlayed=25d 06h 49m 07s`), un tempo illeggibile non blocca più l'empower (`[FAILED] Adventure time read as 0 ...`) e la riga del log riporta il testo grezzo tra apici. |
| Arena of Kings | `[arenaofkingstask]` | 80 | on | ✅ | Scelta dell'avversario più debole e lettura dei gettoni verificate. **2/10, al reset:** 5 gettoni su 5 su tutti gli 8 account a livello 80 (Steam-0..7), giri da 228 a 588 s, nessuna uscita per griglia nascosta. 30/09 dopo il reset, sui 7 account a livello 80: giri da 81 a 467 s chiusi normalmente (6 s a gettoni finiti). 1/10, al reset: una riga `[INFO] Arena: N token(s), look L: my power ..., opponents ... -> slot S.` per combattimento, 5 su 5 gettoni su Steam-0, 1, 4, 5, 6 (7-10 minuti); sugli account deboli ogni gettone usa tutti e 12 gli sguardi e prende il più debole. **Bug corretto l'1/10:** dopo un reroll o una battaglia la griglia degli avversari può restare nascosta e le potenze si leggono 0, cioè "più deboli": il task sceglieva lo slot 0 senza bottone, aspettava 5 minuti la battaglia e ricominciava. Steam-3 e -7 ci hanno perso 5 minuti; su Steam-2 la griglia non è più ricomparsa e il bot è rimasto fermo in Arena per un'ora (10:02-11:05, fino a `MaxRuntimeSeconds`), senza fare nessun altro task. Ora aspetta fino a 20 s che le potenze compaiano, altrimenti chiude l'arena con `opponents not shown ... - left for the next run`. **Visto dal vivo l'1/10 su Steam-2**, due volte con l'ultimo gettone: alle 11:18 dopo due battaglie (giro di 244 s) e alle 12:10 appena aperta l'arena (27 s). Il badge `ArenaTokens` si spegne appena l'arena è stata aperta (dopo le 11:18 non è più ripartito per 50 minuti; si riaccende al riavvio del gioco), quindi il gettone rimasto aspetta il controllo successivo, 6 h dopo (17:18, 18:10): ancora prima del reset delle 10:00, quindi non si perde. **3/10, al reset:** su 6 degli 8 account (Steam-1, -2, -3, -4, -6, -7), tra le 10:07 e le 10:10, durante l'Arena il gioco ha ricaricato la scena (`Stopped.`, 15-30 s dopo `Started.`, senza riavvio del processo): mai visto prima nei log dal 29/09. Dopo il ricaricamento la "my power" letta è salita (Steam-7 da 6.680 a 17.485, Steam-1 da 21.850 a 26.277), quindi la sessione aveva una potenza vecchia. Il bot è ripartito da solo e l'Arena ha ripreso: 5 gettoni su 5 su 7 account; su Steam-6 il giro dopo il ricaricamento (10:11) non ha trovato l'ingresso dell'Arena e i gettoni rimasti aspettano le 16:11, prima del reset. Player.log vuoto: la causa è lato gioco e non si vede da qui. **4/10, al reset:** a livello 80 ora 10 account (Steam-0..9): 5 gettoni su 5 su tutti, giri da 225 a 561 s, nessun ricaricamento della scena e nessun `opponents not shown`. Steam-6: dopo il riavvio del 3/10 i giri delle 21:25, 03:25 e 09:25 non hanno trovato gettoni (6 s), quindi quelli rimasti erano stati usati. **5/10, al reset:** a livello 80 ora 12 account (Steam-0..10 e -13, nuovo). 5 gettoni su 5 su Steam-0, -1, -2, -3, -5, -6, -7, -10, -13 (giri da 241 a 812 s). Su Steam-2, -3, -4, -6 la prima battaglia, partita tra le 10:00:48 e le 10:00:55, non si è risolta (`Battle didn't resolve within the wait bound`, 5 minuti persi, gettone non speso) e il task ha ripreso dallo stesso gettone. Su Steam-4, -8, -9 tra le 10:06 e le 10:09 il gioco ha perso la connessione (`menus/DisconnectedSocket`): avversari non mostrati, `opponents not shown (0 / 0 / 0) - left for the next run` con 4, 1 e 3 gettoni rimasti, recuperati al giro dopo: alle 16:07-16:13 Steam-4 4 battaglie, Steam-8 1, Steam-9 3 (93-249 s), gli altri 9 account `finished in 6s` senza gettoni. Tutti i 60 gettoni del giorno spesi prima del reset. |
| Pirate's Prize | `[piratesprizetask]` | 10 | on | ✅ | Solo la traccia gratuita. 29/09: il gioco scarica il menu PirateShip quando non serve e lo ricostruisce in più di 1 s; prima circa metà dei giri scriveva `Tier list root not found`. Ora il task aspetta la lista (verificato al primo giro dopo l'avvio, il caso che falliva). **5/11:** i premi sono divisi in pagine (`navigator/leftArrow`, `rightArrow`) e la lista ne mostra una. Un account passato alla pagina dopo lasciava premi indietro: il badge restava acceso per sempre e il task girava ogni 30 minuti senza riscattare (Steam-5 almeno dal 3/11, poi -15, -4, -6, -7, -8, -9). Ora segue la campanella delle frecce: Steam-5 `Claimed 1 on 2 page(s)`, badge spento. |
| Emblem Market | `[emblemmarkettask]` | 65 | on | ✅ | Exotic Merchant → Emblem market, solo gear (Emblem of Courage) e jewels (Emblem of Valor): tutti i lotti che gli emblemi pagano del forziere più raro mostrato, mai uno più economico al suo posto, mai celestials, nessuna riserva (scelte dell'utente, 01/10); poi apre esattamente i forzieri comprati. Ogni 6 h. La rarità è il codice che il gioco tiene sulla cella (`chestType` di `ExoticEmblemMarketGearChestInteraction` / `ExoticEmblemMarketJewelChestInteraction`: Common 0 … Epic 3, Wooden 0 … Golden 2, Diamond 3), non il nome; un forziere non ancora sbloccato è una cella nascosta (il Diamond su Steam-0). Ogni click solo con l'icona `emblemOfCourage64` / `emblemOfValor64` e il contatore della categoria (`counters/currencyInteraction (EmblemOfCourage)` / `(EmblemOfValor)`, visibile solo con la categoria aperta) che copre il costo, e conta solo se il contatore scende esattamente del costo. Il click compra subito, senza popup di conferma. Nell'inventario i forzieri jewel hanno uno slot per rarità col nome del codice (`/Wooden`, `/Iron`, `/Golden`; uno slot `jewelChest` non esiste, quindi quella voce di Collector non trova mai niente), e Collector non apriva mai i Golden (dal 17/10 apre ogni slot che il tab elenca: vedi Collector). **1/10 su Steam-0** (livello 166): `gear: 'Epic chest' (rarity 3 Epic), 5000 each, emblems 8878 -> 3878, 1 lot(s)`, `jewels: 'Golden chest' (rarity 2 Golden), 5000 each, emblems 10100 -> 100, 2 lot(s)`, `opened 3/3 '/Epic'`, `opened 10/10 '/Golden'` (36 s, nient'altro toccato); dopo un riavvio i contatori erano 3.878 e 100 e il giro non ha comprato niente (8 s). **Flotta, 1/10 21:42-21:48:** su Steam-1..15 sempre Epic e Golden, ogni lotto confermato dal contatore (Steam-1 Courage `7795 -> 2795`, Valor `37567 -> 2567`, 7 lotti), nessun `[FAILED]`; Epic comprati su 7 account (Courage 5.743-8.435), Golden su tutti e 15 (2-7 lotti, Valor fino a 37.567). Steam-16 sotto il livello 65: il task non parte (non ha mai fatto nemmeno Beasts, livello 60). L'apertura si fermava sul popup "New items": vedi "Problemi noti". **2/10:** tre acquisti nella notte (Steam-2, -8, -10, un lotto Golden ciascuno, es. Steam-10 Valor `5379 -> 379`), aperti `5/5 '/Golden'` con il popup chiuso 2-3 volte durante l'apertura (37-39 s); negli altri giri ogni 6 h nessun lotto pagabile, nessun `[FAILED] Emblem market`. **Dalle 18:03 del 2/10 alle 10:10 del 3/10:** 7 acquisti, sempre del forziere più raro e confermati dal contatore (Steam-0 un lotto Epic `5231 -> 231`, aperti `3/3 '/Epic'`; Steam-1, -4, -5, -6, -7, -11 un lotto Golden ciascuno, aperti `5/5`), nessun `[FAILED]`. Da verificare: un'apertura di più di 10 forzieri con l'attesa di 15 s, e il Diamond (cella visibile con 100 stelle della campagna, slot `/Diamond`), mai visto su nessun account. **Notte 3-4/10:** Steam-16, arrivato a 65, alle 08:59 ha comprato 3 lotti Golden (Valor `19768 -> 4768`) e li ha aperti tutti, `opened 15/15 '/Golden'` (un x10 e 5 x1, con l'attesa di 15 s): **l'apertura di più di 10 forzieri è vista.** Steam-1 2 lotti (`10/10`), altri 7 acquisti da un lotto, nessun `[FAILED]`. Resta da vedere solo il Diamond. **Dal 4/10 alle 14:20 al 5/10:** 14 acquisti da un lotto (10 Golden, 4 Epic), tutti aperti per intero, nessun `[FAILED]`, Diamond mai mostrato. |
| System Mail | `[systemmailtask]` | - | on | ✅ | Il percorso del badge della posta è ipotizzato; senza, gira comunque ogni 6 ore. 1/10, secondo PC: `leftSideUINew/mail/notification` esiste (letto "hidden or inactive", non "Path broken", su tutte e 18), la variante `bottomLeftSideUI` no; mai visto acceso, nessuna posta con ricompense in 54 giri. **4/10:** prima posta con ricompense vista: i giri del mattino durano 38-48 s invece di ~37, e subito dopo il Watchdog chiude `popups/Rewards` (30 volte nella flotta). Il claim funziona; il popup dei premi lo lascia aperto il task. |

### Guild

| Task | Sezione | Liv. | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|:-:|---|
| Expedition | `[expeditiontask]` | 10 | on | ✅ | Parte sempre la prima spedizione in lista. |
| Tree of Life | `[treeoflifetask]` | 10 | on | ✅ | Personal Tree. Priorità: Raining Gold, Firestone Finder, Firestone Effect, Battle Cry, Miner (nuova); poi il nodo al livello più basso. Dal 30/09 logga ogni acquisto (`Tree of Life: Mana Heroes 4 -> 5.`) e il nodo che non si può pagare (`... at 3 costs more tokens than are left.`): alle 14:14-14:20 acquisti su Steam-3, 4, 7, gli altri senza gettoni. Il costo dipende solo dal livello, quindi al primo nodo troppo caro prova solo quelli a livello più basso: prima li provava uno per uno, 4 s l'uno, 40-50 s a giro senza niente da comprare; su Steam-5 ora 9 s. Dal 30/09 gli acquisti sono in `TreeOfLifeTask.Buy`, usato anche dalle sfide dei mini-eventi (un acquisto per quanto chiede la sfida); il giro normale è riverificato su Steam-0 (15:28, due nodi troppo cari, 13 s) e sulla flotta dopo il rollout (Steam-1: 7 acquisti, `Rage Heroes 3 -> 4` e altri, poi stop al primo nodo troppo caro). **4/10:** su Steam-4 e -7 ogni giro dura 5 s e non compra niente, senza nemmeno la riga `costs more tokens` (così dal 3/10, e anche la sfida di Stardust su Steam-7): `FindBestUpgrade` salta i nodi a livello 5 o più (`MaxUpgradeLevel = 5`), mentre per il wiki il massimo di ogni nodo è il livello dell'albero (fino a 600). Vedi "Problemi noti". **Corretto il 4/10 (015c67e).** Il gioco ammette un nodo fino a `ToLPersonalUpgradeHandler.upgradesAllowed`, che sale col livello dell'albero (10 con l'albero a livello 10, Steam-4), e fino al tetto del nodo (`levelCap`: 300, 185 per Hero Level Up Cost); il bot ora legge livello, tetto e tipo dal componente `ToLPersonalUpgradeInteraction` di ogni nodo. Ordine (regola dell'utente, `TreeOfLifePlanner`, con il test): a scaglioni di 5 livelli, prima i rami prioritari (Raining Gold, Firestone Finder - nel gioco `Prestigious` -, Firestone Effect, Battle Cry, Miner) fino al prossimo multiplo di 5, poi tutti gli altri, poi lo scaglione dopo; il livello più basso prima. Se il prossimo nodo in ordine costa più dei gettoni rimasti il giro si ferma, invece di comprarne uno più avanti. **Su Steam-4 alle 12:34:** `RainingGold 5 -> 6` (1.107 gettoni, costo 1.100), poi `FirestoneEffect at 5 costs more tokens than are left`, 13 s. **Flotta dopo il rollout (12:38-12:45):** il ramo prioritario più basso su ogni account, senza gettoni dopo i giorni di War Machines (Steam-2, -5, -6 `Miner at 4`, Steam-7 `RainingGold at 5`, Steam-10..16 `Prestigious at 2-3`), Steam-0 `EnergyHeroes at 0` (rami prioritari già a 5); su Steam-1 e -3 il primo giro dopo l'avvio non ha aperto l'albero (popup d'avvio) e riprova fra 6 ore. **Saldo dei gettoni (dal 4/10, aa003a8):** ogni giro scrive `Tree of Life: tokens A -> B, N bought.`, per misurare quanti gettoni entrano al giorno (stima dalla wiki: ~4.000 dalle 20 spedizioni, più 300 della quest Expeditioner e 1.500 a settimana; il bot fa 19-21 spedizioni in 19 h). Visto su Steam-0 alle 14:20: `tokens 209 -> 209, 0 bought`.  **Secondo PC (3e43d8c, primo giro 16:42-16:48, 11 istanze):** rami prioritari a livello 1-2, ogni livello 700 gettoni confermati dal saldo (Steam-20 `Prestigious 1 -> 2`, `tokens 804 -> 104`; Steam-32 Prestigious e Miner, `1490 -> 90, 2 bought`), poi stop al ramo dopo (`Miner at 1 costs more tokens`); Steam-19, -28, -33 con 252-678 gettoni nessun acquisto. **5/10, dai giri ogni 6 h dal 4/10 alle 18:40** (il primo giro di Steam-1..16 dopo il riavvio delle 14:22): su Steam-1 e -3 l'albero si è aperto (`Miner 4 -> 5` e altri), quindi i giri falliti per i popup d'avvio si recuperano da soli. Ordine giusto su tutte e 17: i rami prioritari fino al multiplo di 5, poi gli altri (Steam-0, -1, -2, -6 sugli altri nodi dello scaglione fino a 5, Steam-0 con quei nodi a 1-2; Steam-3, -4, -5, -7 sui prioritari dello scaglione fino a 10, a livello 6; Steam-8..16 ancora sui prioritari, a 4-5). Ogni giro si ferma sul primo nodo non pagabile. Entrata misurata tra un giro e l'altro (acquisti esclusi): da 3.100 a 4.950 gettoni al giorno, mediana ~3.950, in linea con la stima della wiki; al costo di 1.100-1.500 gettoni per nodo sono 3-4 livelli al giorno. |
| Free Pickaxes | `[freepickaxestask]` | 50 | on | ✅ | Reclama da `pickaxe_claim_threshold` (5) in su. Dal 29/09 gira solo col badge (`NextRunTime = MaxValue`, come Talents); la strada Gilda → Guild Shop è stata tolta perché nei log del 26-29/09 non ha mai raggiunto il timer in 1.015 giri su 1.038. Verificato il 29/09: `Next` = 12/31/9999; alle 17:23 il badge ha aperto lo shop, il task ha reclamato e il badge si è spento; senza badge non è più ripartito. Dal 30/09 il giro scrive `[INFO] Free pickaxes: N ('testo'), threshold 5.`: vista l'1/10 su Steam-6, -7 e -16, `Free pickaxes: 5 ('x5')`, quindi il testo è "xN" e la lettura è giusta. Anche il claim funziona: su tutte e 17 le istanze una lettura ogni 8 ore esatte, sempre a `x5` (senza il claim il badge resterebbe acceso e il numero salirebbe). **Bug trovato il 2/10:** dal passaggio a 10 fps (1/10, 16:41) la maggior parte dei giri legge `0 ('')` (prima, dal 30/09, 32 letture e nessuna vuota): 244 letture vuote su 262 nella flotta in 18 h, Steam-0 e -13 mai un claim (29 e 33 giri), Steam-0 rimasto con 1 piccone e la quest Miner ferma a 1/5. Ogni giro vuoto lasciava lo shop aperto al Watchdog (letture vuote = chiusure del Watchdog, istanza per istanza). Catturata la finestra di Steam-13 alle 16:16: il task ha letto alle 02.360, lo shop è comparso dopo, alle 02.758, con `x15`, "Next free 55:01" e Claim. Il task leggeva 2 s dopo il click sul badge: a 10 fps lo shop ci mette di più, e anche il click di chiusura arrivava durante l'apertura. Ora aspetta fino a 5 s che la quantità compaia. **Verificato su Steam-13 alle 17:12** (riavviato con la build nuova): alle 51.792 la quantità era ancora nascosta, alle 52.295 `Free pickaxes: 16 ('x16')`, claim (la riga mostra "Claimed" e il prossimo tra 01:34:18), shop chiuso dal task, badge spento. **Flotta dalle 18:03-18:08 del 2/10:** nei primi 10 minuti Steam-1, -2, -3, -9, -10, -11 hanno letto e reclamato da `x6` a `x13`, nessuna lettura vuota e nessuno shop chiuso dal Watchdog. **Correzione confermata il 3/10:** dalle 18:03 del 2/10 alle 10:25 del 3/10, 2-3 letture per istanza su tutte e 17 (`x5` ogni 8 h esatte, più le `x6`-`x16` al riavvio), nessuna `0 ('')` e nessun `GuildShop` chiuso dal Watchdog. **Secondo PC, 3/10:** con 094b4f6 (10 fps, senza la correzione) dalle 02:04 alle 13:28, 51 letture vuote e 51 `GuildShop` chiusi dal Watchdog su 14 istanze; Steam-26 e -27 a 0 picconi con la Miner ferma a `0/5` tutto il giorno. Con la build nuova (13:29), alle 13:35 Steam-26 e -27 `Free pickaxes: 30 ('x30')`, claim e Miner `0/5 -> 5/5`; Steam-19 `x5`; nessuna lettura vuota. |
| Awakening | `[awakeningtask]` | 50 | on | ✅ | Spende tutti i cristalli arcani in Awakening. **Corretto il 4/10 (bde9dc3, segnalato dall'utente):** i bottoni dei moltiplicatori restano cliccabili anche senza i cristalli per pagarli, solo il bottone Awaken diventa non cliccabile. Il task sceglieva x5 anche sotto i 2.500 cristalli, trovava Awaken non cliccabile e chiudeva invece di passare a x2; con i cristalli, un risveglio per giro (la notte del 3-4/10 giri da 8,7 s ogni 30 minuti su tutta la flotta), perché il click successivo arrivava durante l'animazione. Ora prova i moltiplicatori dal più alto finché Awaken è cliccabile, mette il toggle `Manual`/`Auto` su Auto (scelta dell'utente; lo stato è `AwakeningMech.autoAwakenOn`) e aspetta che il contatore dei cristalli (`counters/currencyInteraction (ArcaneCrystal)/quantity`) resti fermo 10 s. Il toggle si vede solo quando il moltiplicatore scelto è pagabile; i moltiplicatori si sbloccano per account (Steam-0 x1/x2/x5, Steam-9 x1/x2). **Visto su Steam-9 alle 11:28:** 4.604 cristalli, x2, toggle `Manual` → `Auto`, il gioco ha risvegliato da solo ogni 4-5,3 s e sotto i 1.000 è passato da solo a x1: `Awakening for 1.000 (auto): crystals 4604 -> 104`, giro di 39 s, schermata chiusa dal task. Steam-0 (489 cristalli, x1 costa 500): nessun risveglio, come deve. Il badge resta acceso anche sotto i 500 cristalli, quindi il task riparte ogni 30 minuti (5-6 s). **Flotta dopo il rollout (12:38-12:45):** `Awakening for 500 (auto)` o `1.000 (auto)` su 10 istanze, sempre fino sotto il costo di x1 (Steam-8 `1506 -> 6`, Steam-12 `2800 -> 300`, Steam-10 a x2 `1309 -> 309`); dove c'è solo x1 il bot sceglie x1 anche con più di 2.000 cristalli (Steam-11, -14, -16). Le altre senza riga avevano meno di 500 cristalli. Secondo PC: Steam-26 alle 16:31, x2 non cliccabile, `Awakening for 500 (auto): crystals 2169 -> 169` (35 s). **Dal riavvio del 4/10 alle 14:20 al 5/10:** nessun risveglio su tutta la flotta (cristalli sempre sotto il costo di x1) e il badge non ha più rilanciato il task: 3 giri a istanza, uno ogni 6 h, da 5-8 s. |
| Chaos Rift | `[chaosrifttask]` | 100 | on | ✅ | Solo Tomes of Power, mai Eclipse Stones. Gira solo su Steam-0 (l'unico account a livello 100). 30/09 al reset ha colpito con le 10 Moon Stone ricaricate (poi a 0), a x5, ma il click su Market subito dopo i colpi è stato ignorato e non ha comprato niente; ora il click si ripete finché il negozio non si apre (verificato su un secondo giro, senza colpi: aperto al primo tentativo). Tolto anche il click sull'auto-hit (bottone senza stato leggibile, spento su Steam-0). 1/10 alle 11:02 (24 h dopo il giro precedente): negozio aperto al primo tentativo subito dopo i colpi. Il numero di colpi non era nel log: dall'1/10 c'è la riga `[INFO] Chaos Rift: N hit(s).` Dall'1/10 gira anche su Steam-1 e -4, arrivati a 100: primo giro alle 11:14 e 11:17, 1 e 0 colpi (selettore x1/x5 nascosto), negozio aperto al primo tentativo. **2/10:** a 100 ora anche Steam-2, -3, -5, -7. Ogni giro fa un colpo solo: subito dopo il click il bottone non è cliccabile (l'animazione del colpo) e il ciclo si ferma. Il badge resta acceso finché ci sono Moon Stone, quindi il task riparte ogni 30 minuti (`BadgeCooldown`) e le pietre si spendono comunque tutte: Steam-0 (selettore bulk) alle 11:00 e 11:30 un colpo, alle 12:00 zero, poi badge spento; sugli account senza selettore (x1) 10-18 giri al giorno da 14 s, tutti con un colpo e il negozio aperto al primo tentativo. Nessun popup rimasto aperto. **Corretto il 3/10:** prima di ogni colpo il task aspetta fino a 6 s che il bottone torni cliccabile, come `ArcaneCrystal.Hit`. Le Moon Stone si ricaricano alle 11:00. Su Steam-0 (build nuova dalle 10:25) alle 11:00 `Chaos Rift: 2 hit(s)` in un giro da 31,6 s (10 pietre a x5, prima 14 s), negozio aperto al primo tentativo; alle 11:30 il badge del boss era spento e il giro, partito dal badge `ChaosRiftSupplies`, ha fatto `0 hit(s)`. Nello stesso momento Steam-1..5 e -7, con la build vecchia, un colpo alle 11:00 e uno alle 11:30. Le altre istanze a livello 100 prendono la correzione al prossimo aggiornamento. **4/10:** alle 11:00 un colpo per account (Steam-0..5, -7); alle 11:30 il badge ha rilanciato il task e Steam-2, -3, -5, -7 hanno fatto `9 hit(s)` in un giro da 46-49 s (le 10 pietre, a x1), Steam-1 e -4 di nuovo uno, e alle 12:00 sono ripartiti solo dal badge del negozio (`ChaosRiftSupplies`, 9 s, nessun colpo): due colpi a x5, cioè tutte e 10 le pietre. Perché alle 11:00 il ciclo si fermi dopo il primo colpo il log non lo dice (forse la ricarica delle 11:00 arriva dopo il primo colpo); le pietre si spendono comunque nei giri del badge. **5/10:** a livello 100 ora 8 account (Steam-6 dal 4/10 alle 18:09, primo giro `12 hit(s)`). Il selettore x5 c'è ora anche su Steam-2, -3, -5, -7; Steam-6 è a x1 (`QuantityToggle ... left at ''`). Alle 11:00, dal badge: Steam-0, -2, -5, -7 `2 hit(s)` (tutte e 10 le pietre, 23-27 s, nessun giro alle 11:30); Steam-1, -3, -4, -6 `1 hit(s)` (19-20 s), poi alle 11:30 Steam-1, -3, -4 un altro colpo e Steam-6 `9 hit(s)` (46 s, ~3,7 s a colpo). Lo stop dopo il primo colpo delle 11:00 resta su metà degli account: dopo quel colpo il bottone non torna cliccabile entro i 6 s di attesa (alle 11:30 sì). Costo: le pietre aspettano 30 minuti, sempre spese prima del reset. Negozio aperto al primo tentativo in tutti i giri. |
| Forbidden Knowledge | `[forbiddenknowledgetask]` | 100 | on | ✅ | Schermata verificata; il bottone dell'edificio in Gilda è ipotizzato (parte sempre dal badge, che apre già la schermata). L'1/10 gira anche su Steam-1 e -4: 7 giri nella flotta, sempre 71-73 s, perché apre l'anteprima di ogni nodo delle tre tavole anche se è già al massimo. Nessun errore; non scrive cosa compra. **4-5/10:** gira su Steam-0..7 (Steam-6 arrivato a 100 il 4/10 alle 18:09). Il primo giro di ogni sessione (17:58-18:09) dura 4 s e lascia aperta la schermata al Watchdog (così anche il 3/10), poi riprova dopo 2 minuti e da lì ogni 6 h, 71 s a giro. |
| Guardian Holy Upgrade | `[guardianholyupgradetask]` | 100 | on | ✅ | Chaos Rift → Upgrades → Magic Quarters. 29/09: lasciava aperti LockedGuardian, Chaos Rift e la Gilda (li chiudeva il Watchdog); ora li chiude il task. |

### Map e Warfront

| Task | Sezione | Liv. | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|:-:|---|
| Map Missions | `[mapmissionstask]` | - | on | ✅ | Le più lunghe per prime (`mission_time_order = "desc"`), dal 30/09 16:10 su tutta la flotta (prima `asc`); nessuna preferenza per tipo di missione (decisione dell'utente: il pin non dice il tipo e servirebbe una mappatura nuova). 30/09 dopo il rollout: giri da 17 a 26 s, nessun `[FAILED]`. 1/10: dal commit 7106092 il giro scrive l'ordine con le durate lette dai pin; su Steam-0 `Map missions: started 0 of 14, in order ProtectTheFishermen 01:42, TrainElfArchers 01:32, ... EnemyBorder 00:17` (squadre tutte occupate): l'ordine è quello giusto e la prima squadra libera prende la più lunga. **Bug trovato il 3/10 (segnalato dall'utente):** Steam-0 con 1 squadra libera su 5 ferma da un'ora, badge acceso. Le missioni prendono 1 o più squadre secondo la categoria (`MapMission.squadsReq`): alle 16:04 e alle 16:31 la prima in ordine, FrostfireGorge, ne chiedeva 2, il popup diceva "not enough squads" e il task si fermava lì (`break`), senza provare le più corte da una squadra; il badge lo rilanciava ogni 30 minuti con lo stesso esito. Ora legge le squadre libere (`MissionsHandler.availableSquads`) e quelle di ogni pin, salta ciò che non ci sta e si ferma a 0; la riga scrive `free squads A -> B` e `xN` per missione. **Verificato su Steam-0 alle 17:03:** `started 1 of 15, free squads 1 -> 0, in order FrostfireGorge 02:26 x2, TrainElfArchers 01:31 x1, …`: saltata FrostfireGorge, partita TrainElfArchers. |
| Warfront Campaign Loot | `[warfrontcampaignloottask]` | 50 | on | ✅ | Il 29/09 gira senza errori (3 s); non si è visto niente da reclamare. **3/10:** dalle 18:03 del 2/10, su tutte e 17 parte dal badge `WarfrontCampaign` ogni 6 h esatte (Steam-5: 20:17, 02:17, 08:17), clicca il claim senza `Click ignored` e legge il timer successivo a 6 h; il badge non lo rilancia dopo 30 minuti, quindi si spegne col claim. Su alcune istanze (Steam-15) il timer letto subito dopo il claim dà il giro successivo dopo 2 minuti: quello trova il claim disabilitato e legge le 6 h (5 s in più). Al reset il badge si accende anche per le missioni giornaliere e il task gira a vuoto (claim disabilitato), come previsto. Il task non scrive cosa riceve. **Secondo PC, 3/10:** su un account a 50 senza stelle nella campagna il box del loot è nascosto (`claimButton` e `nextLootTimeLeft` "hidden or inactive"), il timer si legge vuoto e il task riprova ogni 2 minuti (Steam-20..33 dalle 11:40 alle 14:39, ~80 giri da 3,5 s; Steam-32 e -34 fino alle 16:10). Steam-32 e -34 hanno letto il timer di 6 h subito dopo le prime vittorie del task della campagna: con quel task acceso il giro a vuoto dura pochi minuti, quindi nessuna correzione. |
| Warfront Daily Missions | `[warfrontdailymissionstask]` | 50 | on | ✅ | **Dal 7/11 parte quando il gioco dice che ci sono missioni** (`LiberationMissionsHandler.HasAvailableMissions`), non solo al reset: il badge sul bottone dentro la mappa si vede solo a mappa aperta. Vedi "Reset del gioco spostato" nei problemi noti. Battaglie reali. 30/09 al reset: 2 missioni su 10 su 16 account e 4 su Steam-0, in 26-49 s: le altre non hanno il bottone di combattimento (non disponibili per l'account), quindi il limite è del gioco. Nessun popup "Here are your rewards!" rimasto aperto in 34 battaglie. La formazione è la squadra attiva, la stessa della campagna e dell'Arena (sonda del 3/10). **Bug trovato il 3/10 (segnalato dall'utente: Steam-1 con le 3 liberation ancora da fare dopo 6 h):** subito dopo il reset la lista mostra ancora quella di ieri. Il 2 e il 3/10 ogni giro finito entro le 10:00:17 ha combattuto 0 su 10 (3/10: Steam-1, -6, -8, -15; 2/10: nessuno) e ha pianificato il giro dopo per il giorno dopo; il badge, sul bottone dentro la mappa, non lo rilancia. Ogni giro finito dalle 10:00:27 ne ha combattute 2. Ora un giro senza battaglie nella prima ora dopo il reset riprova dopo 5 minuti (al massimo una dozzina di giri da 15 s). **4/10, col giorno del bot alle 10:02:** 3 battaglie su 16 account e 4 su Steam-0, tutte al primo giro (10:02-10:17), nessun `fought 0/10`. **5/10:** lo stesso, 3 su 16 e 4 su Steam-0 (10:03-10:16). Su Steam-9 il primo giro (10:09) ha combattuto 0 su 10 per la disconnessione del gioco (`menus/DisconnectedSocket` aperto durante la battaglia): **il nuovo tentativo dopo 5 minuti è visto dal vivo**, alle 10:15 `fought 3/10`. |
| Warfront Campaign | `[warfrontcampaigntask]` | 50 | on | ✅ | Dal 3/10 (`CAMPAIGN_PLAN.md`). Ogni 6 h legge missioni, stelle e battle power dai dati del gioco (nessuna schermata) e combatte, dalla potenza richiesta più bassa, ogni missione/difficoltà sbloccata che la battle power raggiunge, fino alla prima sconfitta (massimo 10 battaglie): pin → popup → `fightButton` → `WFBattle` → `WFBattleWon`/`WFBattleDefeat`. Una sconfitta (cfg `defeats`, `missione:difficoltà@potenza@ora`) si ritenta con il 5% di potenza in più o dopo 24 h, e intanto non si tenta niente con un margine (potenza / richiesta) non più alto (decisione dell'utente). La soglia del gioco non basta per vincere: Easy 32 persa e poi vinta a 1,88×, Easy 33 persa due volte a 1,66×. Prima delle battaglie confronta la squadra attiva con la più forte (tank nel posto 0, healer in fondo, per potenza senza crew) e conta gli eroi fuori dalle crew: solo se manca qualcosa apre la squadra (popup di una missione → "Battle formation"), toglie tutte le macchine dal mazzo e le rimette nell'ordine giusto, dà gli eroi liberi uno alla volta alla macchina con la crew più piccola e salva. Dal 3/10 le crew seguono anche la specializzazione (`CrewPlanner`, con i test): ogni macchina tiene la sua dimensione di crew e prende prima gli eroi della sua specializzazione (Tank sul tank, Healer sull'healer, Damage sui damage), restano dove sono quelli già giusti, e senza eroi adatti i posti si riempiono con chi resta, mai vuoti. Se spostare eroi abbassa la battle power, rimette le crew salvate. Togliere una macchina le toglie la crew, quindi a ogni cambio di macchine le crew si ridistribuiscono. Se la battle power scende, `[FAILED] Campaign squad: battle power dropped`. L'Arena usa la stessa squadra. **Visto su Steam-0 il 3/10, task isolato:** giro 1, `Campaign mission 32 Easy: required 422800, power 796762, ratio 1.88 -> won, stars 42 -> 43`, poi 33 Easy `-> lost`, stop, 84 s; dopo la vittoria nessun popup rimasto aperto. Giro 2, a vuoto: `1 defeat(s) waiting (margin up to 1.66), 0 to try` (Normal 12 a 1,04× scartata), 0,1 s. Giro 3, con la sconfitta retrodatata di 25 h: 33 Easy ritentata (persa, 42,7 s) e la sconfitta riscritta. Il ramo del +5% non è stato provato a parte (è la stessa condizione). Giro con tutti i task accesi (15:18): `heroes in crews 10 of 10, crew slots 20` (gli eroi posseduti sono quelli con `id` diverso da 0 in `heroesDict`, che li elenca tutti e 42), 0,16 s. **Squadra, Steam-8 il 3/10 alle 15:34** (task isolato): `Campaign squad: Talos Damage 2138; strongest: Goliath Tank 2449, Thunderclap Damage 2253, Talos Damage 2138, FireCracker Damage 1848; heroes in crews 4 of 8`, dopo i click `0:Goliath[0], 1:Thunderclap[0], 2:Talos[0], 3:FireCracker[0]`, poi 2 eroi a testa, `battle power 51583 -> 99430`, heroes in crews 4 -> 8, nessun popup rimasto aperto (confermato anche dall'utente a schermo). Subito dopo Easy 21 vinta a 2,49× ed Easy 22 persa a 2,19×. **Flotta, primo giro (aaa5445, 15:26-16:00):** 143 stelle vinte su Steam-1..16, nessun `[FAILED]`; 12 account fermati dal tetto di 10 battaglie ancora vincendo, quindi un giro che finisce sul tetto riparte dopo 30 minuti invece che dopo 6 h. Squadre incomplete: una sola macchina su Steam-5, -8, -9, -11, due su -10 e -14, tre su -12, quattro su cinque su -7; tank non davanti su -2 e -6; un eroe fuori dalle crew su -3 e -12. **Squadra sulla flotta (fcde553, 15:46-15:57):** 14 squadre sistemate, battle power salita ovunque, nessun `[FAILED]`: Steam-5 48.475 → 122.321, -9 52.199 → 98.388, -11 49.631 → 100.137, -15 38.768 → 87.919, -10 68.024 → 101.117, -12 81.198 → 100.893, -13 64.703 → 82.431, -14 64.228 → 81.452, -7 94.415 → 114.405, -16 13.791 → 22.525, -2 149.298 → 174.156 e -6 118.905 → 136.023 (solo il tank spostato davanti, crew ridistribuite), -3 120.684 → 121.031 (un eroe in più); Steam-1, -4, -8 già a posto. Subito dopo, quasi tutti hanno perso la prima battaglia (Easy 21-26) a 2,0-2,5× la richiesta: sulle Easy 11-30 la richiesta è il 50% della potenza nemica, quindi 2,2× vuol dire solo 1,1× il nemico. Per questo lo scarto dei candidati confronta la potenza con quella **nemica** (richiesta 30% su Easy 1-10, 50% su Easy 11-30, 80% altrove), non con la richiesta, e la riga di battaglia scrive anche `(N.NNx the enemy)`: Steam-0 ha perso Easy 33 a 1,33× il nemico e vinto Easy 32 a 1,50×. **Crew per specializzazione, Steam-0 il 3/10 alle 16:25** (task isolato; 2 Tank, 2 Healer, 6 Damage): `Goliath [Boris T, Leo T, Muriel D, Talia D], Cloudfist [Burt D, Luana H], …; 2 crew move(s)`, poi `Goliath [Boris T, Leo T, Muriel D, Luana H], Cloudfist [Burt D, Talia D], …; battle power 800053 -> 808914`, 23,7 s, nessun `[FAILED]`: i due posti del tank senza altri Tank tengono chi c'era più l'avanzo, Talia passa su una damage. I click di uscita e di entrata dalla crew (la stessa carta dell'eroe) funzionano. **Secondo PC (4d0e75b, 16:18-16:25, tutti e 18 a livello 50 o più):** 18 squadre sistemate al primo giro, nessun `[FAILED]` né timeout. Steam-20..34 avevano una macchina con la crew vuota: `heroes in crews 0 -> 4`, battle power da 1.108-1.231 a 1.578-6.695; Steam-17..19 tre macchine con 2 eroi fuori, 10.142-13.565 → 16.704-21.240. 143 battaglie, 133 vinte, giri da 71 a 227 s. Le 12 istanze partite da 1 stella hanno vinto Easy 2-10 e si sono fermate perché Easy 11 chiede 6.800 (`Next` a 6 h, corretto). Sulle Easy 1-10 il rapporto col nemico non predice la vittoria: vinte fino a 0,44× (Steam-29, Easy 10), perse a 0,43-0,47× sugli account più deboli (Steam-31, -32, -34, Easy 4-5); sulle Easy 11-16 vinte fino a 0,93× e perse da 0,88× in giù. **3-4/10 sulla flotta (3 giri ogni 6 h):** da 0 a 7 stelle per account (Steam-1 7 vittorie, Steam-16 5), nessun timeout. Su Steam-1, -6 e -10 a ogni giro le crew per specializzazione abbassano la battle power e vengono rimesse com'erano (`battle power dropped, 279153 -> 277502; crews put back (done)`): 20-30 s spesi ogni 6 h per niente. Su Steam-8 e -9, alle 21:52, il cambio di macchine ha abbassato la battle power una volta (`116692 -> 112582`), poi stabile. **5/11, 3.64:** la difficoltà si sceglie sulla mappa (`difficultySelector`), il popup ha un solo `modePanel` e ogni difficoltà ha il suo percorso e un requisito di stelle. Dal 3/11 il bot chiedeva `1 Normal` a un popup su Easy (`fight button missing`, 22 giri al mattino): campagna ferma su tutta la flotta. Ora `Unlocked()` chiede al gioco (`CanFightMission`) e il pin si apre dopo aver portato il selettore alla difficoltà giusta. Steam-17: 1, 2 e 3 Normal vinte, stelle 26 → 29. |

### Character

| Task | Sezione | Liv. | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|:-:|---|
| Talents | `[talentstask]` | - | on | ✅ | Parte solo sul badge TalentAvailable. Dal 26/11 legge livelli e blocchi dai dati del gioco (`TalentsInteraction.talent` di ogni nodo) e non investe niente se i livelli non sommano ai punti spesi del contatore: la vecchia cache `known_maxed_nodes` era falsa su tutti i 32 (Steam-20: nodi "al massimo" per 329 punti con 213 spesi) e mandava i punti su Powerless/Dodge a ogni livello. `TalentAllocator` applica la regola del gioco (un tier vuole anche 1 punto nel tier prima): prima il punto ponte sul nodo migliore di quel tier, poi la priorità. Rilegge dopo ogni Save. `plan_only = true` scrive albero e piano senza investire. Steam-20, 26/11 dopo un reset: piano 22:20 identico al test `AfterAReset_214Points_FollowThePriorities`, 214/214 punti in 317 s (Librarian, Trainer Skills, Alchemy 25; Twin dragons 10, Battle cry 15, Coworkers e Raining Gold 5; Ancient Knowledge, Weaklings, Powerless 1), nessun nodo escluso, badge spento. |
| Path of Glory | `[pathofglorytask]` | - | on | ✅ | Traccia gratuita e Golden (se posseduta); non compra mai il pass. |
| Path of Glory, sfide | `[pathofglorychallengestask]` | - | on | ⚠️ | Sfide giornaliere/settimanali lette dal gioco, fatte con le azioni degli eventi; dona solo in BABA YAGA, albero saltato a 50; l'eroe di "Kill 100 enemies with" entra in squadra (FormationTask). Dal 03/12 su tutte. |
| Hall of Heroes | `[hallofheroestask]` | - | on | ✅ | Riscritto il 29/09: legge la formazione dal Party, ogni 24 h rilegge tutti gli eroi (`hero_snapshot` nel cfg) e con `EnchantPlanner` decide prima cosa comprano Void Crystal ed Ethereal Shards; prima di ogni click rilegge livello e costo dallo schermo. Gli eroi sotto la gear power del tier bloccato successivo (1300 per il tier 2, 6600 per il 3) ricevono i Void Crystal per primi, tier 1 compreso anche fuori formazione; alla soglia il bot sblocca il tier confermando il popup `GearTierUnlock` (480 meteoriti per il tier 2, 720 per il 3), solo se l'icona del costo è quella dei meteoriti. Verificato su Steam-0 il 29/09 (lettura completa, incantesimi, snapshot vecchio corretto senza click, secondo giro in 8 s) e su Steam-0..16 il 30/09: primo giro su 16 account da 6-8 eroi in 86-266 s, da 4 a 120 incantesimi per account, classe 0 vista al lavoro (es. Steam-4, Cirilo da 500 a 1.800 di power); dopo la correzione del popup, 67 tier sbloccati su 13 account, nessuno rimasto bloccato, nessun timeout né eccezione. Un tier appena sbloccato ha gli slot vuoti (`M`) finché non arrivano i pezzi dai forzieri: la lettura completa del giorno dopo li vede. **Rarità degli eroi (dal 3/10):** a ogni lettura completa (una al giorno), per ultimo perché il tab `heroRarity` nasconde i contatori di Void Crystal ed Ethereal Shards, il task apre la rarità di ogni eroe, prima quelli in formazione e poi gli altri (scelta dell'utente: Cirilo, in formazione, prima di Boris), e compra ogni passaggio che il gioco offre finché bastano i contratti. Clicca solo con il bottone cliccabile, l'icona `contracts64` e il contatore `currencyInteraction (Contract)` che copre il costo; conta l'acquisto solo se il contatore scende esattamente del costo, poi aspetta che il titolo cambi prima del passaggio dopo. Costi della wiki: Uncommon 30, Rare 70, Epic 150 (×5 agli attributi dell'eroe, ×3 a quelli di tutti e al Raining Gold già a Uncommon). Il requisito si legge nel testo: verde `#0FE607` soddisfatto, grigio `#BDBEBD` no, e col requisito mancante il bottone non è cliccabile. **Visto dal vivo su Steam-0 il 3/10:** Cirilo `Common -> Uncommon` (contratti 375 → 345) e poi Boris, fuori formazione, `Common -> Uncommon` (345 → 315); Solaine, Talia, Leo, Muriel già Uncommon e fermi a Rare per i gioielli; Burt, Benedictus, Blaze, Luana Common senza tutto l'equip uncommon: nessun acquisto. Dopo il passaggio il gioco apre per qualche secondo `menus/Achievements`, che nasconde il contatore e poi si chiude da solo: per questo l'attesa del contatore è di 15 s. Il pannello resta indietro di un attimo: subito dopo l'acquisto di Boris mostrava ancora 'Common' col bottone cliccabile e un secondo click non ha speso niente (315 → 315); ora il passaggio dopo si valuta solo a titolo cambiato (nella build della terza prova, 13:05, dove nessun eroe era acquistabile: da vedere al prossimo acquisto). Giro della rarità su 10 eroi: 22 s. **Secondo PC, 3/10 alle 13:34-13:42** (lettura completa forzata su tutte e 18): 6 righe per istanza, sempre `'Common - <eroe>', next 'Uncommon - <eroe>' for '30' (contracts64), contracts 138-221, 'Requires to be Uncommon rarity: <color=#BDBEBD>Gear Items</color>' - nothing bought`: requisito letto come mancante, nessun click, nessun `[FAILED] Hero rarity`. L'acquisto qui non si può provare finché gli eroi non hanno l'equip uncommon. **Notte 3-4/10, acquisti veri sulla flotta:** Steam-4 Talia `Common -> Uncommon` (contratti 143 → 113) e 20 s dopo Benedictus (113 → 83), Steam-5 Talia (112 → 82) e Burt (82 → 52), Steam-1 Talia (94 → 64): l'attesa del titolo cambiato funziona, ogni passaggio pagato una volta sola. **4-5/10:** altri 3 passaggi a Uncommon (Steam-5 Solaine, Steam-6 Boris, Steam-7 Burt), 30 contratti l'uno, nessun `[FAILED]`. **5/11, Seals of Power (richiesta dell'utente).** A ogni giro legge il tab `sealsOfPower` di ogni eroe (`GearSealUpgradeInteraction`, `JewelSealUpgradeInteraction`): usa i seal pronti (`increaseRarityButton`, poi `menus/ActivateSeal`, chiuso dal bot) e segna il livello che chiedono gli altri, che `EnchantPlanner` compra prima di tutto, partendo dal più vicino. Requisiti dal gioco: Legendary su Epic 6, Mythic su Legendary 9, Titan su Mythic 11, Angel su Titan 13; con la rarità sbagliata (Rare + seal Legendary) nessun enchant aiuta, serve un oggetto migliore. Il tier 1 resta riservato a formazione e obiettivo. Steam-0: `Gear plan: Weapon Astrid 5->6 (960)`, poi `Seal: Astrid Weapon Epic level 6 with its Legendary seal`. Steam-1: 13 oggetti con il seal, 420 crystal: la coda aspetta i prossimi. |

### Scarab Game

| Task | Sezione | Liv. | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|:-:|---|
| Pharaoh's Vault | `[pharaohsvaulttask]` | 60 | on | ✅ | Spin con i Noble Token gratuiti, vault, milestone. 29/09: la schermata non ha un ingresso alle milestone (dump dal vivo: `actionButtons` ha solo pharaohVault, beasts, lostInscriptions, shop; la barra del livello apre `ScarabGameLevelBonuses`). Le milestone si reclamano solo quando le apre il badge `ScarabGameMilestones`, come nei log del 26/09; il click sul path inesistente è stato tolto. **Corretto il 17/10 (segnalato dall'utente su Steam-1):** oltre la tappa 20 il gioco dà 5000 Ancient Coin per ogni nuova milestone dal riquadro `milestones/Ending` (stesso `rewardRoot/claimButton` delle tappe, visto nel dump degli asset), che il bot scartava come decorativo, quindi il badge restava acceso. Ora lo riscatta, e ogni giro scrive `[INFO] Scarab milestones: claimed N (nomi)`. Visto su Steam-1 alle 05:24: `claimed 1 (Ending)`. Distribuito su 0-34 lo stesso giorno. **5/11, 3.64:** il popup si chiama ora `ScarabGameMilestones` (s minuscola): dal 3/11 il badge restava acceso su 20 istanze e il task rigirava ogni 30 minuti senza riscattare. Corretto: Steam-23 `claimed 2 (ScarabMilestone (19), Ending)`, Steam-5 `claimed 1 (Ending)`. Le monete di una milestone arrivano dopo il passo del vault del giro e accendono `PharaohsVault`, che ora rilancia il task. **5/11, schermate lente:** dalla 3.64 si caricano dai bundle e `menus/ScarabGame` può metterci più del click: spin, vault e milestone cliccavano nel vuoto e il giro finiva in 10 s col badge acceso. `Town.OpenScarabGame` ora aspetta la schermata, e il task aspetta anche la vault. Steam-17: 27 s, una vault aperta, rail vuoto. |
| Scarab Game Free Token | `[scarabgamefreetokentask]` | 60 | on | ✅ | Omaggio giornaliero del tab Saldi. |
| Beasts | `[beaststask]` | 60 | on | ✅ | Badge `ScarabGameBeastRelease`, altrimenti ogni 12 h. Rilascia la bestia se il `releaseButton` della tavoletta è attivo (sei sigilli), poi spende le Soul Embers in livelli, uno per bestia a giro, solo con icona `soulEmber64` e conferma dal contatore; mai la rarità (Cobra Keys). La lista ha tutte e 30 le bestie e si riordina dopo un livello (la bestia appena rilasciata passa dall'indice 29 allo 0), quindi ogni giro cerca di nuovo quelle possedute (bottone Upgrade visibile); a fine giro logga anche il contatore del gioco (`beastNum`, "1/30"). 30/09: livelli a 10 Soul Embers l'uno su Steam-0, 1, 2, 3, 4, 5, 6; rilascio visto su Steam-3 e Steam-6 (nessun popup da chiudere: `releaseTheBeastPopup/closeButton`, dal dump, resta nascosto). Corretti lo stesso giorno: il primo giro selezionava anche le 29 non possedute a ogni livello (439 s su Steam-0, ora 20-50 s), e gli indici salvati all'inizio puntavano altrove dopo il riordino (Steam-3: un solo livello con 24 Soul Embers, poi altri 2 col fix). |

### Events

| Task | Sezione | Liv. | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|:-:|---|
| Decorated Heroes | `[decoratedheroeseventtask]` | - | on | ✅ | Acquisti nell'ordine Dragon blood → Meteorite → Beer (29/09: ordine confermato nel log; Meteorite non c'è nello shop di questo account, valuta insufficiente per il resto). 29/09: 3 sfide reclamate al giro partito dal badge. Dal 30/09 dopo i claim legge le 8 carte e scrive una riga per carta (`Event 'Decorated heroes': 'Hit the arcane crystal 10 times.' 5/10 -> CrystalHits, 5 missing.`, oppure `challenge not handled: ...` per quelle che completano gli altri task); verificato su Steam-0. Poi fa quello che manca al livello in corso delle sfide azionabili, né più né meno, riapre, reclama e ripete (al massimo 4 giri, uno per livello); colpi al cristallo e giocate in taverna solo dopo che la quest Miner o Gamer di oggi è fatta, e contano per entrambe. 30/09 su Steam-0: colpi 5/10 → 5 colpi, claim, "15 times" 10/15 → 5 colpi, claim, 15/15; giocate 10/12 → 2, claim, 12/12; 3 claim in 66 s. Una lettura rimasta indietro rispetto ai passi appena fatti non viene rifatta (`shows N, M expected - left for the next run`). Illuminazione dei guardian (Vermilion, 20 Strange Dust l'una, solo con l'icona `strangeDust64`; approvata dall'utente il 30/09): 30/09 su Steam-0 "Enlighten guardians 1 times." 0/1 → 1, claim, 1/2 → 1, claim, 2/3 → 1, claim, 3/3 (60 dust, 79 s); il bottone non cambia testo né costo dopo il click, la conferma è la carta riletta. **Flotta, 30/09 16:13-16:20**: su Steam-1..16 lo stesso giro (3 illuminazioni, 10 colpi, 2 giocate, 5-8 claim, 94-108 s), nessun `[FAILED]` né timeout; Steam-11 ha fatto colpi e illuminazioni ma le giocate aspettano la sua quest Gamer (`waits for today's GamerQuestTask`); su Steam-15 la terza illuminazione ha trovato il bottone non cliccabile ed è riuscita al giro dopo (ora il log scrive `the button isn't clickable`). Sotto il livello 120 la carta dell'alchimia ha il titolo nascosto: saltata con un controllo silenzioso (prima 2 `[FAILED]` a sessione su 16 istanze), si leggono 7 carte. Le stesse azioni valgono per i mini-eventi, con in più forzieri (`CollectorQuestTask.OpenChests`, dal più economico, dopo la quest Collector), vendite (`MerchantQuestTask.Sell`, solo i tre oggetti ammessi, dopo la quest Merchant), Tree of Life (`TreeOfLifeTask.Buy`) e ricerche di meteoriti (`MeteoriteResearchTask.Research`, senza riserva; **vista dal vivo** su Steam-1 il 30/09: "Complete 1 meteorite researches." 0/1 → 'All main attributes' per 600, saldo 2.734 → 2.134, claim), un upgrade dell'Exotic Merchant (`MerchantQuestTask.Upgrade`: il più economico con icona `exoticCoin64`, ignorando la priorità, e se le monete non bastano vende prima gli oggetti ammessi fino a coprirlo, al massimo 200; dopo la quest Merchant) e la donazione in Gilda (Gilda → `bank` → `popups/GuildBank`, solo quando una sfida la chiede: 1.000 guild coin, il minimo del gioco, anche per una sfida da 500, scelta dell'utente; sotto 1.000 monete "Max" solo se copre quello che manca): forzieri, vendite, Tree of Life, upgrade esotico e donazione **mai visti dal vivo**, compaiono solo nei mini-eventi (Stardust dal 04/10). "Get 50 special upgrades" non ha azione: li compra Hero Upgrade. Vedi EVENTS_PLAN.md. **1/10, primo giro dopo il reset:** su 16 istanze (Steam-2 era ferma in Arena) le stesse sfide del 30/09, ogni livello esatto (es. Steam-0: colpi 6/10 → 4, giocate 10/12 → 2, 3 illuminazioni; Steam-13 e -16 da 0: 15 colpi, 12 giocate, 3 illuminazioni, 167 s); su Steam-11 le giocate aspettano la quest Gamer ferma a 3/10 (`waits for today's GamerQuestTask`). Ogni tanto il tab dello shop non si apre dopo i claim e i 16 oggetti si leggono vuoti (`16 item(s) scanned: , , ,`: Steam-1 e -5 un giro ciascuno, Steam-0 alle 11:00): nessun acquisto in quel giro, si riprova un'ora dopo. **Secondo PC, 1/10:** la carta è bloccata sotto il livello 50 (16 istanze su 18: `Match 'Decorated heroes' ... is locked for this account`, poi `Not open to this account`, nessun errore). Steam-18, appena arrivato a 50, ha carte più piccole: "Hit the arcane crystal 5 times", "Play 4/8/12 times", "Enlighten guardians 1/2/3 times"; 3 giri, 3 illuminazioni, 12 giocate e 6 claim in 2 minuti, mentre i colpi aspettano la quest Miner (`0/5 -> 0/5` con 0 picconi). Anche i mini-eventi sono bloccati per livello su tutte e 18. **Dal 2/10 alle 10:00 il tab Challenges non c'è più** (`submenuButtons/decoratedHeroesChallenges` nascosto su tutte e 17; prima del reset le sfide erano tutte complete): è finita la fase delle sfide dell'evento. Il task reclama 0, non legge carte e passa allo shop, senza errori. |
| New Player Event | `[newplayereventtask]` | - | on | ✅ | Stesso ordine: compra Meteorite, poi spende il resto in Beer; check-in giornaliero e milestone. Gli account vecchi non hanno l'evento (il task rallenta da solo), come Steam-0. 30/09 dopo il reset, su Steam-8..16: check-in reclamato, 1 milestone su 14, 1 Meteorite comprato. 1/10, secondo PC: l'evento è aperto su tutte e 18 le istanze; nella giornata un check-in a testa, 4-6 milestone e 36 acquisti di Meteorite in tutto, nessun `[FAILED]`. Non scrive niente a livello INFO: si vede solo dalle righe `[DEBUG] [AnniversaryShop]`. |
| Trick or Treat (Halloween) | `[trickortreateventtask]` | 10 | on | ✅ | Witch's hut (`events/TrickOrTreatShop`, mappato dagli asset 3.61), ogni ora: compra solo `Legendary chest` (dal livello 130) e poi `Meteorite`, mai birra o altro (scelta dell'utente, 24/10). Scambio a x1, come ora tutti gli shop evento. **24/10:** Steam-17 (livello 121, `Epic chest` al posto del leggendario) 2 meteoriti, Steam-0 (livello 246) 1 Legendary chest; in tutti e due i casi `currency ran out`, nessuna birra, shop richiuso, nessun FAILED. Rollout su Steam-0..31 alle 15:00-15:13 (4984fec): Steam-0..16 sono a 147-246 (leggendari), Steam-17..31 a 106-123 (meteoriti). Primo giro: 1 Legendary chest su Steam-1..13, -15, -16 (Steam-14 non ancora passato alle 15:20), 2 meteoriti su Steam-18, -20..31, sempre fermato da `currency ran out`, nessuna birra, nessun FAILED. Steam-19 subito dopo l'avvio non ha aperto l'elenco eventi (bottone Events non visibile, `scanning 0 card(s)`) e il task l'ha preso per `Not open to this account`: riprova dopo un'ora. Si vede solo dalle righe `[DEBUG] [TrickOrTreatShop]`. |
| Frostfire Festival | `[frostfirefestivaltask]` | 10 | on | ⚠️ | Dalla 3.68 (03/12). Tutto dal gioco: `FrostfireFestivalHandler` (`InProgress`, `CanClaimNow`, `IsBoxOpened`, `daysClaimed`) e la schermata `FrostfireFestivalMech` (onClick del regalo e di Open, poi Accept di `FrostfireRewardsPopup`); chiude ricompense, offerte (a pagamento: mai toccate) e schermata con `CloseLastOnMenuStack`. Si apre con la navigazione del gioco (`MenuName.FrostfireFestival`) o, se non va, dalla carta. **03/12 su Steam-17:** `not running (over or upcoming), event 10/12 10:00 - 25/12 10:00`, prossimo giro il 10/12 alle 10:02. **Da verificare il 10/12:** la riga `Frostfire gift N opened: claimed today True, days 0 -> 1`, nessun `[FAILED]`, schermata chiusa. |
| Mini Event | `[minieventtask]` | - | on | ✅ | 30/09 sulla flotta: aperto Sigils su 15 istanze (bloccato per livello su Steam-5 e -16, `Not open to this account`), sfide lette: su Steam-1 "Complete 1 meteorite researches." fatta e reclamata, su Steam-11 "Kill 100 enemies with the hero: Leo." (nessuna azione, per scelta). Dal 30/09 un solo task per gli 11 mini-eventi (sostituisce Mass Production e Sigils of Prophecy): apre la prima carta non bloccata con uno degli 11 nomi del wiki (tutti aprono `events/MiniEvents`), reclama ogni giorno sbloccato nel tab Challenges e scrive una riga per ogni sfida sbloccata non ancora reclamata. Solo il tab Challenges. Verificato su Steam-0 con Sigils of Prophecy (claim, lettura, chiusura, 5 s). **Da verificare:** il primo mini-evento diverso da Sigils, Stardust dal 04/10 alle 10:00 (la carta c'è già tra gli "Upcoming events", col lucchetto). Storia di Sigils: 29/09 1 claim su 3 giorni; 30/09 claim del secondo giorno su 9 istanze; su Steam-15 e -16 la carta è bloccata per livello e ora aspetta un'ora come un evento assente. **4/10, Stardust** (il primo mini-evento diverso da Sigils): aperto su tutte e 17 (Steam-2 dalle 10:29: alle 09:59 non era ancora iniziato), una sfida sbloccata il primo giorno. Fatte e reclamate: ricerca di meteoriti (Steam-0 `'Medal of honor' for 600`, Steam-15), 2 illuminazioni (Steam-5), "Open 2 Chests" (Steam-16, 2 Iron: **forzieri visti dal vivo**); su Steam-4, -6, -12 la sfida era già fatta dagli altri task e il task l'ha solo reclamata. Tree of Life: Steam-11 `costs more tokens than are left`, Steam-7 nessun acquisto (vedi Tree of Life). **Secondo PC, 4/10:** Stardust si sblocca su Steam-18, -21, -23; su Steam-23 alle 15:56 la sfida dell'albero `Prestigious 1 -> 2`, `tokens 1196 -> 496`, poi `1 step(s) done` e `claimed 1/3`: **acquisto del Tree of Life da una sfida visto dal vivo.** Il giro delle 14:56, 2 minuti dopo l'avvio, non aveva aperto la Gilda (`TownGuild/treeOfLife` nascosto, `tokens -1 -> -1`: popup d'avvio, una volta a sessione anche su Steam-17) ed è riuscito al giro dell'ora dopo. Non gestite, come previsto: spedizioni, missioni mappa e scout, allenamento guardian, nemici uccisi con un eroe, special upgrades. **5/10, secondo giorno di Stardust** (nuova sfida sbloccata alle 10:00): Steam-9 "Enlighten guardians 2 times." 0/2, 2 illuminazioni e claim (29 s); su Steam-2, -5, -12 la sfida era già fatta dagli altri task e il task l'ha solo reclamata; su Steam-4 e -13 "Complete 1 upgrades at your personal tree of life." aspetta i gettoni (541 e 767, il nodo successivo costa di più). Le altre non gestite: missioni mappa (3), missioni avventura (2), allenamento guardian (1), nemici uccisi con Leo o Benedictus, special upgrades; le completano gli altri task o il gioco, il task le reclama al giro orario. Vendite, upgrade esotico e donazione in Gilda ancora mai visti dal vivo. **10/10, Primordial elements** (dal 09/10, secondo giorno): aperto ogni ora su tutte e 17, nessun errore. Sfida del giorno reclamata su Steam-0 (11:15, `claimed 1/3`) e, dal riavvio delle 13:02, su Steam-2, -6, -8, -12, -13, -16; su Steam-12 e -13 dopo che le Map Missions hanno fatto le 2 missioni avventura o scout (Steam-13: `'Complete 2 Scout missions on the world map.' 0/2` alle 13:08, claim alle 16:39). Non gestite, come previsto: missioni scout ancora a 0/2 su Steam-4 alle 16:07, nemici uccisi con Burt (Steam-15). Nell'elenco eventi ci sono già le carte dei prossimi: Ethereal miners e Team effort (mini-eventi, già tra i nomi del task) e Trick or treat (Halloween, 23/10). |

Accelerazioni (Experiments, Firestone Research, Map Missions): il bot preme `speedUpButton` solo nella
finestra gratuita degli ultimi minuti (`free_speedup_seconds`). Visto dal vivo il 30/09 su 7 click: `finishDesc`
nascosto, `costText 'Free'`, icona delle gemme (`gem64`) nascosta, e ogni click scrive una riga `speed-up shows ...`.
Dal 30/09 il click richiede anche l'icona delle gemme nascosta (`SpeedUpButton.IsFree`), che non dipende dalla lingua.

Un evento non in corso per l'account, bloccato per lui o ancora in arrivo scrive `Not open to this account (not listed,
locked or upcoming)`: non è un errore.

Dal 29/09 gli eventi partono anche sul badge rosso del bottone Events
(`rightSideUI/menuButtons/eventsButton/notification`, visto dal vivo), oltre al controllo orario. Il
badge è uno solo per tutti gli eventi, quindi quando si accende girano tutti, al massimo uno ogni 30
minuti (`BadgeCooldown`). Verificato su Steam-0: Decorated Heroes è partito alle 17:19 invece che
alle 17:36 e ha reclamato 3 sfide; dopo il giro dei quattro eventi il badge si è spento. Costo: circa
7 s ciascuno per gli eventi non in corso.

### Azioni di background (girano in continuo, non nello scheduler)

| Azione | Sezione | Default | Stato | Da verificare / note |
|---|---|:-:|:-:|---|
| Hero Upgrade | `[hero_upgrade]` | on | ✅ | Tiene premuto 0,5 s ogni bottone di livello pagabile, in modalità x100/MAX. Dall'1/10 un passaggio ogni 15 s invece di 5 (default e template): in MAX una pressione compra già tutto quello che si può, quindi un terzo delle pressioni. |
| AutoRetreat | `[auto_retreat]` | on | ✅ | Per provarlo in fretta: `stall_minutes = 1` su uno stage duro, `retry_minutes = 1` per la risalita. **18/10:** prima il retreat restava fino all'Empower e si dimenticava a ogni riavvio, quindi ogni riavvio scendeva di altri 5 (Steam-17: 285 → 264 in un giorno); ora lo stato è salvato in `wall_hit_internal`, e ogni `retry_minutes` (30) il bot risale con `stageProgression/goForthStage` finché lo stage non cambia più (lo stage massimo raggiunto) e riprova il muro. Visto su Steam-17: `Stage 315 stalled ... Retreating 5`, un minuto dopo `Retrying the wall after 1 min: stage 310 -> 315`. |
| Flying Bonus Hunter | `[flying_bonus_hunter]` | on | ✅ | Bersagli trovati dal vivo su Steam-0. 29/09: i 4 bottoni sono sempre attivi e cliccabili, e il bot li cliccava tutti a ogni giro (~4 s di click ogni ~6 s), con un'eccezione del gioco sugli hunter fermi. In volo è attivo solo il loro figlio (`hunter`, `dragon`, `femaleDragon`): ora clicca solo allora, e ogni click scrive `[FlyingBonusHunter] Clicking ...`. Dopo il click non compare nessun popup. 1/10: il bonus restava in volo e veniva cliccato 1, 2 o 3 volte (1.242 / 497 / 1.038 voli su Steam-0..16, ~315 click per istanza in 12,5 h). Un dump dal vivo su Steam-0 prima e dopo il click mostra che il primo click sgancia il carico: `dragon/beerParent/beerDrop` e `hunter/bagParent/bagDrop` spariscono dal portatore, che poi attraversa lo schermo vuoto. Ora un solo click per volo (commit 1df960b). |

Snapshot ✅ (16/10): all'avvio e poi ogni ora `[INFO] Snapshot: level, stage, power, stars, gems, dust,
blood, guild` e `[INFO] Statistics: ...` con tutte le 51 statistiche del profilo, per il resoconto
via mail (`tools/Report`). Visto su tutte le 32 istanze; su Steam-19 torna con la schermata
Statistics (Max Stage 273, empowerments 139, map missions 325-326).

Globali: `low_resource_mode` ✅ (18/09) e griglia delle finestre ✅ (26/09, 18 istanze su
2560x1440). CPU, misurata l'1/10: ogni istanza usa il 12-16% di un core, quasi tutto per disegnare (i task girano circa l'8% del tempo); in tutto il 30% della macchina (8 core logici). Steam-0 a `target_frame_rate = 10` è sceso dal 12,5% al 7,9% di un core (le altre, a 15, al 13,5% nello stesso intervallo); in 35 minuti a 10 fps nessun errore, task con le durate di prima, rapporto di Empower a 2 h in linea con le avventure precedenti (0,33 contro 0,35 e 0,32), stesso muro degli stage (626). Dalle 16:41-16:47 dell'1/10 tutta la flotta è a 10 (build 1df960b, con anche a7c65ec del secondo PC). RAM, misurata l'1/10 alle 17:40: 32 GB fisici all'84%, commit 54 GB su 88 (il pagefile da 56 GB lascia 34 GB di margine). Per istanza: Firestone 1,5 GB di commit (texture ~400 MB, Unity ~300, .NET/IL2CPP ~160, il resto codice, driver e MelonLoader), Steam 0,9 GB (steam.exe e 6 steamwebhelper, quasi tutto nei 2 renderer). Provato senza risultato: `Resources.UnloadUnusedAssets` (-14 MB), `globalTextureMipmapLimit = 2` (0: sprite 2D senza mipmap), le opzioni di Steam `-nofriendsui -nochatui -cef-disable-gpu` (883 MB contro 889 del controllo, stessi 7 processi), e chiudere Steam a gioco avviato (Firestone si chiude con lui: Steam-16, 18:03). NoSteamWebHelper era già stato escluso il 30/09. Resta FirebotSteamTrim (attività pianificata, `tools/SteamTrim`), che sopra il 90% di RAM svuota il working set dei steamwebhelper: il 1/10 alle 16:51, dopo il riavvio della flotta, RAM al 99% e 9,4 GB recuperati. Oltre questo serve altra RAM fisica. **3/10, dopo 16 h di sessione:** commit 75 GB su 88, Firestone da 1,5 GB appena avviato a 2,6-3,0 GB per istanza; in 48 minuti (10:20-11:08) le 16 istanze non riavviate sono cambiate di -50 MB in tutto, quindi la crescita si ferma lì e il margine (13-14 GB) regge. **Smentito il 16/10:** la crescita continua, fino a 4,2-4,4 GB dopo ~36 h, e la flotta arriva al commit limit (eventi 2004, istanze morte). Dal 16/10 si riavvia tutto ogni 6 ore (`MULTI_INSTANCE_SETUP.md`, punto 6.4).

## Problemi noti

- **Liberation rifiutata dal server (7/11, corretto lo stesso giorno).** Su Steam-3, -4, -17, -25,
  -26 e -30 il primo click ha aperto `menus/Achievements` al posto della battaglia (sempre lì: 26
  account riusciti in 1,5-1,7 s, questi 6 no). Il server ha contato la missione, il client la offre
  ancora, e ogni click riceve `An error occurred on the server. Please try again.` (`GenericMessage`,
  letto da uno screenshot di Steam-25), che lascia morti anche i bottoni delle altre missioni: giri
  da 0 ogni 2 minuti. Solo ricaricare il client lo sblocca (Steam-17: missione 0 vinta, poi le altre
  2). Ora il task aspetta la risposta fino a 20 s dopo un click preso e, se il server rifiuta, chiude
  il gioco una volta per game-day (`restarted_on`). Il Watchdog scrive il testo di ogni `GenericMessage`.

- **Reset del gioco spostato dalle 08:00 alle 09:00 UTC (6/11, corretto il 7/11).** Con la build
  26480681 del 6/11 (`Game Version` sempre 3.64) il gioco ha il reset alle 10:00 italiane anche
  d'inverno: `TimeLibrary.officialServerTimeResetHour` = 9, rinnovo delle quest letto alle 10:00:07.
  Il bot aveva 8 scritto in `GameDay`: il 6/11 ha fatto tutto alle 09:0x, poi il gioco ha rifatto il
  giorno e il bot ha aspettato le 09:02 del giorno dopo. Su tutti i 32 account: `WarfrontCampaign`
  acceso dal riavvio delle 11:25, Campaign Loot a vuoto ogni 30 minuti (979 giri in 14 ore), e su
  Steam-22 alle 01:53 collector 0/4, gamer 0/10, merchant 0/10, liberator 0/2, miner 0/5. L'unico
  indizio nei log era `Daily Store Offers ... Next: 11/07/2026 10:00:07`. Ora `GameDay` legge l'ora
  dal gioco a ogni scansione (`Game reset hour: 9 -> N UTC` quando cambia), e `QuestsTask` scrive
  `Quest list:` con ogni quest come la tiene il gioco. Formation è passata alle 09:32 UTC per restare
  dopo la calca del reset e prima del riavvio delle 10:00 UTC. Il confronto dei path falliti prima e
  dopo l'update (555 path) non ha trovato schermate rotte.
  **Rollout del 7/11, censimento delle 03:15 su Steam-0..31:** 49 task su 49, nessun `[FAILED] Task`,
  `WarfrontCampaign` spento ovunque, daily tutte reclamate su 14 account e tutte tranne `prophet`
  sui 18 sotto il livello 200 (Steam-10, -12, -16, -17..31). Personal Tree tra 19 e 25. Su Steam-8
  la quarta missione è partita da sola alle 02:53 senza aspettare il reset. Da vedere al primo
  reset vero, le 10:00 del 7/11. Il riavvio per un fight rifiutato non si è ancora visto dal vivo.
- **Rollout del 5/11, Steam-0..31.** Tre giri: 20:29 (campagna, milestone, Pirate's Prize, Mystery Box, HUD), 21:10
  (Empower, Boss, `SeenBadgesTask`, War Machines acceso) e 22:13 (attesa delle schermate di Scarab). Alle 22:23, dieci
  minuti dopo l'ultimo: bot caricato su 32 su 32, nessun errore, rail vuoto su 29. Gli altri tre aspettavano il proprio
  giro: Steam-11 e -13 `TemplePrestige` col rapporto sopra 1 e ancora in salita (l'Empower aspetta il muro), Steam-23
  `PharaohsVault`. Dopo ogni riavvio il rail si riaccende per qualche minuto, finché i task non passano. Alle 23:23, dopo il riavvio programmato delle 23:00, rail vuoto su 32 su 32. Quarto giro alle 23:31 (Seals of Power, Oracle's Gift): alle 23:51 Hall of Heroes passato su 32 su 32, 89 seal usati, nessuno fallito, nessun errore.
- **Aggiornamento 3.64 (3/11), controllo del 5/11.** Dalla 3.64 i prefab non stanno più in `resources.assets`
  ma nei bundle Addressables di `StreamingAssets/aa`: `tools/unity_ui_mapper.py` non li trova. Per il confronto
  tra versioni: UnityPy su `*.assets` e `*.bundle`, un elenco di path per versione, poi `comm`. Rotti dalla 3.64:
  milestone di Scarab e campagna Warfront (vedi i loro task). Su 647 costanti di `Paths` le altre ci sono ancora;
  la build contro gli assembly del box compila senza errori. Ogni tabella di stato ora chiude con
  `[Rail] Lit: ...`, i badge davvero accesi, anche quelli che nessun task legge.
- **Rail vuoto (richiesta dell'utente, 5/11).** `ArcaneCrystal` e `MeteoriteResearch` chiedono solo di vedere la
  schermata (`NotificationHandler.arcaneCrystalSeen`, `meteoriteReseachSeen`): il flag sta in memoria, quindi ogni
  riavvio li riaccendeva. Li spegne `SeenBadgesTask`, senza spendere picconi o meteoriti. `Warmachines` invece vuol
  dire che un livello si può comprare (500 gettoni spedizione più componenti, campanella su Workshop): lo spegne solo
  War Machines, riacceso il 5/11. Costa al Tree of Life i nodi da più di 500 gettoni: vedi la sua riga.
- **Boss perso = stage fermo.** Dopo un boss perso il gioco resta sullo stage con il bottone verde
  `rightSideUI/fightBossButton` e non riprova da solo. Steam-7 è rimasto a 73-75 dal 3 al 5/11 con eroi a 7701
  (massimo 934). AutoRetreat prima preme il bottone e solo se lo stage resta fermo si ritira: Steam-7 è passato da 73
  a 84 in un minuto.
- **Firestone oltre 1,8e308.** Un `double` diventa Infinity e il rapporto NaN: dal 3/11 Steam-0 (468,24dt) non
  faceva più l'Empower. Ora il confronto è in logaritmi (`ParseAbbreviatedLog10`): rapporto 13.689, Empower alle 20:58
  del 5/11, tempio a 6,45dv.
- **Empower senza conferma.** Il primo tentativo dopo un riavvio cliccava prima che il popup fosse su e il task
  dichiarava comunque il reset (Steam-0, 5/11 20:47), perdendo il muro. Ora aspetta ogni schermata fino a 10 s e
  scrive `Empower didn't go through` con le schermate aperte.
- **Countdown delle Daily Missions.** Il 4/11 il popup di Steam-0 ha dato 37 h e il giro del 5/11 è saltato: ora
  il prossimo giro non va mai oltre il reset.
- **HUD di battaglia sparito.** Ogni tanto, chiudendo una schermata, la HUD non torna: nessun task può navigare e
  il bot gira a vuoto fino al riavvio delle 6 ore (Steam-9 il 4/11 dalle 11:15, dopo Expedition; Steam-20 il 5/11
  dalle 09:15, dopo Daily Store). Sul 5/11 alle 22:31-22:33 anche Steam-2, -3 e -10, senza nessun task in corso: aperti `popups/GuildBank` e `menus/TownGuild`, non si sa da cosa. Dal 5/11, con la HUD nascosta da 1 minuto tra un task e l'altro, il Watchdog chiude quel che c'è; il bot chiude il gioco dopo 10 minuti con la HUD nascosta tra un task e
  l'altro e il watchdog lo riavvia; il log dice cosa era aperto (`Battle HUD hidden for 10 min, open: ...`).


- **23/10, riavvio di DESKTOP-ADMIN delle 15:29.** Il task Firestone_Riavvio ha fermato Steam-0..16 e ha
  scritto solo la riga di partenza. Le istanze sono rimaste ferme fino al watchdog delle 16:05, circa 35
  minuti, mentre la rete verso il PC cadeva. Nello stesso riavvio il cfg di Steam-2, -3 e -4 è stato
  rigenerato con i default (`auto_start = false`, `debug_mode = false`, griglia spenta), probabilmente per
  un gioco chiuso mentre salvava. Il bot si caricava senza partire, fino alle 17:20. Riallineati con
  `apply_template.ps1`; lo stato gestito dal bot (snapshot degli eroi, date) si è ricostruito da solo.
  Gli altri 60 cfg erano a posto (`-Check`).

- **Avvio delle istanze dopo l'aggiornamento di Steam di ottobre (16-17/10).** A ogni avvio ogni
  Steam prova ad aggiornarsi a 1791918634, non riesce a sostituire `steam.exe` dentro il sandbox
  (`BCommitUpdatedFiles ... error 32/5`) e annulla. Lanciati in massa (il bat vecchio, 20 s l'uno
  dall'altro) molti si appendono senza avviare il gioco: 14 su 18 sul secondo PC il 16/10, Steam-14
  sul principale il 17/10 ("steamwebhelper non risponde"). Lanciati uno alla volta partono tutti:
  da qui `restart_fleet.ps1` e i bat nuovi (`MULTI_INSTANCE_SETUP.md`, punti 3 e 6.4).
- **Istanza ferma per ore dopo un riavvio forzato (16/10 sera, PC principale).** Steam-0 (fuori
  sandbox): un `UnityCrashHandler64` del gioco chiuso è sopravvissuto e Steam rifiutava ogni avvio
  come "già in esecuzione" (`AppError_16`, 61 volte). Steam-2: chiusa insieme al gioco a metà
  sessione cloud, ogni avvio aspettava un clic su "pending cloud sessions" (57 volte). Entrambe fino
  al riavvio del PC del 17/10 alle 03:52. Dal 17/10 lo script chiude prima il gioco, aspetta 15 s e
  poi il resto, e fuori sandbox cerca i processi rimasti via WMI.
- **Steam-17 fermo su "cloud non sincronizzato" (18/10, 00:08-12:32, PC-Guesly).** Il riavvio delle
  00:00 ha chiuso Steam 10 s dopo l'inizio dell'upload del salvataggio sul cloud, che non era ancora
  finito (`Upload batch initiated ... ChangeNumber: 50` senza `Upload complete`). Da lì ogni avvio si
  fermava su `BYieldingAppLaunchIntent returned 1 pending remote operations` e aspettava "Gioca
  comunque" (74 avvii falliti, fino al clic dell'utente). Dal 18/10 `restart_fleet.ps1`
  spegne Steam Cloud per Firestone prima di ogni avvio (`apps\1013320\cloudenabled "0"` in
  `userdata\<id>\7\remote\sharedconfig.vdf`; in `localconfig.vdf` Steam la ignora): provato su
  Steam-17 alle 12:48, l'avvio scrive `AC Launch,Sync Disabled` e non controlla più le operazioni
  pendenti. I progressi stanno sui server del gioco, il cloud teneva solo due `.dat` locali.
- **Memoria che cresce (smentita la nota del 3/10 nelle azioni di background).** `Firestone.exe`
  arriva a 4,2-4,4 GB dopo ~36 h e la flotta raggiunge il commit limit; dal 16/10 riavvio ogni 6 ore.

- **Disconnessione del gioco dopo il reset (5/10, 10:06-10:09)** su Steam-4, -8, -9: il gioco apre
  `menus/DisconnectedSocket` e si riconnette da solo. Il task in corso la vede come una schermata
  che non si apre: Daily Store Offers riprova dopo 30 minuti, Arena chiude con `opponents not shown`
  e riprova dopo 6 h, Daily Missions riprova dopo 5 minuti. Tutto recuperato senza riavvii (l'Arena
  alle 16:07-16:09). Nessuna correzione: è lato server.
- **Prima battaglia d'Arena subito dopo il reset (5/10):** su Steam-2, -3, -4, -6 la battaglia
  partita alle 10:00:48-10:00:55 non si è risolta (`Battle didn't resolve within the wait bound`):
  5 minuti di attesa, gettone non speso, poi le altre 5 normali. Il 4/10 l'Arena era partita alle
  stesse ore (Steam-6 alle 10:01, Steam-2 alle 10:02) senza questo effetto: sembra lo stesso
  momento difficile del server della disconnessione qui sopra. Da guardare se si ripete.
- **Schermate lasciate al Watchdog a fine giro (5/10, viste anche il 3-4/10).** Il Watchdog le
  chiude un secondo dopo, quindi non costano niente, ma sono nella lista "Da segnalare":
  `popups/Rewards` dopo Collector (17 su 17 al reset, il premio della quest reclamata) e dopo System
  Mail (14); `menus/ChestOpening` dopo Collector (4) ed Emblem Market (5), ogni volta che l'ultima
  apertura ha mostrato il popup "New items": in `ChestOpening.OpenDownTo` (`Inventory.cs`), chiuso
  il popup finale, il bottone di chiusura dei risultati si clicca senza aspettare che torni
  cliccabile. `menus/ForbiddenKnowledge` al primo giro di ogni sessione (vedi la sua riga).
  Nessuna correzione (5/10, con l'utente): il Watchdog le chiude prima del task successivo, senza
  costi; da correggere solo se una di queste schermate blocca un altro task.
- **Tree of Life fermo a livello 5 (corretto il 4/10, 015c67e).** `TreeOfLifeTask` trattava 5 come
  livello massimo di un nodo (`MaxUpgradeLevel`, dal commit iniziale): su Steam-4 e -7, tutti i nodi
  a 5 con l'albero a livello 10, ogni giro durava 5 s senza comprare né scrivere niente. In più War
  Machines, acceso sulla flotta, spendeva gli stessi gettoni a ogni badge. Vedi le righe Tree of Life
  e War Machines.
- **Steam-12 bloccato e riavviato dall'utente alle 10:03-10:06 del 4/10** (nel log del bot nessun
  errore; ultima riga: Daily Store Offers finito alle 10:03:52). Alle 10:02 Collector aveva letto `not on
  the Daily tab`. Dopo il riavvio tutte le quest fatte (Collector alle 11:03). 5/10: nessun
  problema, quest complete entro le 10:05.
- **Forzieri Iron mai aperti sugli account a livello 30-59 (secondo PC, corretto il 3/10, da
  verificare al reset del 4/10).** Dal 29/09 su tutte e 18 le istanze `'/Iron': neither button
  available` tre volte, poi `giving up ... opened 0/N`: ~60 s persi a ogni tentativo, due per giro
  (quest ed extra). Al reset del 3/10 Collector è andato in timeout (120 s) su 15 istanze su 18, pur
  chiudendo la quest a 4/4 con Wooden e Common, e gli extra restavano a 0/6. Il prefab di
  `ChestOpenPreview` ha `bg/chestRequirementBg/text`, inattivo di default: si presume che mostri un
  requisito al posto dei bottoni (sul PC principale gli Iron si aprono). Ora, se è visibile e x1 no,
  l'apertura scrive `[INFO] [ChestOpening] '/Iron': can't be opened yet ('<testo>')` e passa allo
  slot dopo. Se la riga non compare e il `giving up` resta, l'ipotesi è sbagliata. **Reset del 4/10:**
  18 su 18 `Collector: 4/4 chest(s) for the quest, 6/6 extra` entro le 10:05, nessun timeout né
  `neither button`; gli Iron si aprono (`'/Iron': done, opened 4/4` su Steam-22), perché gli account
  ora sono tutti a 50 o più. La riga `can't be opened yet` non è mai comparsa: l'ipotesi resta non
  provata, ma su questo PC il caso non c'è più.
- **Apertura dei forzieri ferma sul popup "New items" (corretto l'1/10).** Un forziere che dà un
  oggetto mai avuto (un gioiello, dai Golden) apre `popups/NewItem` sopra la schermata dei risultati,
  che nasconde i suoi bottoni finché il popup resta aperto. `ChestOpening.OpenDownTo` aspettava i
  bottoni 7,5 s, poi si arrendeva, e il Watchdog chiudeva il popup a task finito. Al primo giro
  dell'Emblem market (21:42-21:48) 9 aperture su 15 si sono fermate a 10-23 di 15-35 Golden (Steam-1
  16/35, Steam-8 10/15). Ora il popup si chiude dentro l'apertura (`closing the New items popup`) e
  si aspettano fino a 15 s, perché un x10 di Golden ci ha messo ~8 s. In più, a fine apertura si
  aspetta che la schermata dei risultati si possa chiudere: prima restava aperta e la chiudeva il
  Watchdog (anche dopo Collector). I Golden comprati e rimasti chiusi sono stati aperti a mano su
  Steam-1..11 con una build temporanea, il popup chiuso da 1 a 6 volte per istanza (Steam-2 18/18,
  Steam-1 19/19). Su Steam-3 restano 2 Golden comprati e non aperti (10/12: il x10 è durato più dei
  7,5 s di allora). **Verificato il 2/10:** 3 aperture di 5 Golden dell'Emblem market e tutte le
  aperture di Collector al reset, col popup chiuso da 1 a 3 volte, arrivate al conteggio pieno.
  Da vedere al prossimo x10: che l'attesa di 15 s basti. Dopo un'apertura il gioco
  apre a volte `menus/UnlockWarMachine`, anche dopo Collector: lo chiude il Watchdog.
- **Steam-12: il cristallo arcano non accetta i colpi (2/10).** Dal reset nessun colpo è andato a
  segno: 6 giri, 16 click, picconi fermi a 92 (poi 97) e quest Miner a 0/5. La finestra catturata
  alle 17:05 mostra il cristallo a livello 2 (19.887/23.175 HP): il bottone Hit diventa grigio dopo
  il click e torna verde, ma né i picconi né gli HP cambiano, mentre un altro membro della gilda
  colpisce (2.683 → 2.774 di danno). Il bot se ne accorge dal contatore e non spreca niente. Le
  altre 15 istanze con picconi hanno colpito al primo click; su Steam-12 andava il 30/09. Sembra lo
  stato della sessione di gioco (avviata l'1/10 alle 22:07). Dopo il riavvio delle 18:07 la quest
  risultava già `5/5` e Quests l'ha reclamata: il server aveva probabilmente contato i colpi che il
  gioco non mostrava. Se ricapita, un riavvio dell'istanza basta. **3/10:** stesso effetto per un
  minuto subito dopo il reset (10:01:40-10:01:55) su 4 istanze: i click non cambiano il contatore,
  ma il server li prende e un'ora dopo la quest li mostra (vedi Miner). Il bot riclicca al massimo 3
  volte per colpo, quindi lo spreco è di qualche piccone (uno su Steam-14). Senza riavvii.
- **Popup di avvio.** Il Watchdog li chiude (`popups/OfflineProgress/bg/collectButton` e
  `events/DecoratedHeroesPromotion/bg/closeButton`), ma compaiono da 10 a ~50 s dopo `Started.`. Con
  `start_bot_delay = 10` i primi task partivano mentre erano aperti e fallivano in silenzio: Quests
  (15 s di tentativi sull'avatar), Empower (testi vuoti: col cfg vecchio di Steam-0 il controllo
  slittava di un'ora), Meteorite Research (saldo 0). Con 60 sono stati chiusi prima del primo task in
  tutti gli otto avvii di test. Dal 29/09 il default è 30 (scelta dell'utente), applicato anche al
  fleet: nel primo avvio a 30 i popup erano già chiusi prima del primo task. In un avvio del 29/09
  però sono comparsi ~45 s dopo `Started.`, e sul fleet (29/09, 21:47) su Steam-7 dopo ~50 s: il
  primo task (Collector) non ha aperto la scheda Personaggio e ha riprovato un'ora dopo. Il 30/09,
  nei riavvii delle 10:19 e delle 10:32, il primo task (Empower) non ha aperto il Temple su 4-5
  istanze su 17: Empower ora riprova dopo 5 minuti, ma lo stesso può capitare a qualunque primo
  task. Dal 30/09 il default e il template sono a 60 (scelta dell'utente); il fleet lo prende al
  prossimo riavvio completo, con `apply_template.ps1` a giochi chiusi (vedi "Da fare e rimandato").
  Anche a 60 s, nel riavvio dell'1/10 alle 11:10 su 2 istanze su 16 (Steam-11 e -13) l'avatar era
  ancora coperto al primo task (Collector, `not on the Daily tab`, riprova dopo un'ora).
  Il vecchio "what's new" non si è visto.
- **Quest di ieri subito dopo il reset (corretto l'1/10).** Per un minuto o più dopo le 10:00 la
  schermata delle quest può mostrare ancora le quest di ieri, già complete. L'1/10 Collector, il
  primo a partire (10:00:03-10:00:42), ha letto `4/4 -> 4/4` su 9 istanze (Steam-0, 2, 4, 7, 10, 11,
  13, 15, 16) e si è riprogrammato al giorno dopo senza aprire niente; su Steam-13 e -16 è successo a
  tutte e quattro le quest, fino alle 10:01:09 (le hanno poi coperte in parte i colpi e le giocate di
  Decorated Heroes). Steam-1 alle 10:00:13 leggeva già 0/4: il ritardo cambia da istanza a istanza.
  Daily Store Offers e Warfront Daily Missions non ne soffrono, riprovano da soli. Ora una quest già
  completa alla prima lettura, nei primi 15 minuti dopo le 10:00, si rilegge dopo 5 minuti
  (`right after the reset - read again later`). **Verificato al reset del 2/10:** è scattata su
  Steam-12 e -16 (Collector alle 10:00:06), rilette alle 10:06 con `0/4 -> 4/4`; nessuna quest
  saltata sulle 17 istanze. Sul secondo PC, ancora
  con la versione vecchia al reset dell'1/10, Collector ha letto `4/4 -> 4/4` alle 10:00 su 15
  istanze su 18 e Gamer `10/10 -> 10/10` su Steam-22 (non solo Collector, quindi): rimesse in coda
  alle 14:44 con lo script di `MULTI_INSTANCE_SETUP.md`, alle 14:53-14:55 Collector `0/4 -> 4/4` su
  tutte e 15 e Gamer `0/10 -> 10/10` su Steam-22. **Verificato al reset del 2/10 sul secondo PC**
  (build 5c0bbab): su Steam-17..25 Collector alle 10:00 leggeva ancora `4/4` (e Gamer `10/10` su
  Steam-19..25), `right after the reset - read again later`, poi alle 10:05-10:07 `0/4 -> 4/4` e
  `0/10 -> 10/10` su tutte e 9; su Steam-26..34 la prima lettura delle 10:01 era già quella giusta.
  Nessuna quest saltata su 18 istanze.
- **Countdown vuoto dopo l'avvio di una ricerca (corretto l'1/10).** Sul secondo PC, dove le
  ricerche durano pochi minuti e Firestone Research riparte ogni 2-30 minuti, il task è andato in
  eccezione 3 volte nella giornata su 54 ricerche avviate (Steam-30, -33, -34: speed-up gratuito,
  `Selected research #3`, 2 s dopo `ArgumentOutOfRangeException - ... un-representable DateTime`):
  lo slot appena avviato non mostrava ancora il countdown, il testo vuoto dava `DateTime.MinValue` e
  togliere la finestra gratuita da quel valore lancia l'eccezione. Costava un nuovo tentativo dopo
  2 minuti. Lo stesso calcolo c'era in Experiments e Map Missions: ora passano tutti da
  `SpeedUpButton.FreeFrom`, e uno slot senza countdown viene saltato. Su Steam-30 alle 15:08 la stessa
  sequenza (speed-up gratuito, `Selected research #3`) è finita normalmente con `Next` letto
  dall'altro slot; con una frequenza di 1 su 18 non è ancora una prova. Dal 1/10 15:00 al 2/10 23:29:
  Steam-30 (con la correzione) 41 ricerche, nessuna eccezione; le altre 17 (senza) ~720 ricerche,
  un'eccezione (Steam-22 alle 19:30). Dal 3/10 alle 02:11 tutte e 18 hanno la correzione.
- Hall of Heroes, sugli account a livello 30-59: `Ethereal Shards balance '' isn't a number` due volte
  al giorno su tutte le istanze del secondo PC. Il contatore è nascosto (Jewels non ancora sbloccati),
  il task salta gli incantesimi Jewels come deve; è solo una riga `[FAILED]` di troppo.
- Steam-16 si è chiuso alle 10:48 dell'1/10 senza errori nel log del bot né eventi di crash in
  Windows (ultima riga un click di Flying Bonus Hunter), ed è ripartito alle 10:53.
- Il `storeButton` dell'HUD non apre niente (zero listener): Daily Store Offers dipende dai suoi badge.
- Percorsi ipotizzati, mai visti dal vivo: badge della posta (l'oggetto esiste, mai visto acceso),
  bottone Forbidden Knowledge in Gilda.
- `[FAILED] Path broken: ... popups/CurrencyMissing/bg/closeButton` compare una volta per sessione al
  primo controllo del popup valuta: il gioco crea il popup solo la prima volta che lo mostra. Non è
  un errore.
- **Party**: gli eroi della formazione si caricano uno alla volta, per 2-4 s dopo l'apertura (anche
  i tick del deck e il "Deployed: N/5"). Subito dopo l'avvio, con i popup iniziali ancora aperti, il
  bottone Party può non esserci: Hall of Heroes tiene allora la formazione dello snapshot.
- **Badge che restano accesi = task in loop (corretto e verificato il 29/09).** Prima un
  badge acceso rendeva il task sempre pronto, anche se aveva appena girato: Chaos Rift e Awakening
  hanno girato così per 106 minuti in 3 giorni (log del 26-29/09). Ora in `BotTask.IsReady` il badge
  conta solo se il task non ha girato negli ultimi 30 minuti (`BadgeCooldown`, calcolato su
  `LastRunTime`). I timer non cambiano: `NextRunTime` e il nuovo tentativo dopo 2 minuti di un giro
  fallito funzionano come prima. MinerQuestTask ha in più il suo override, che esclude i giri fino
  al giorno dopo.
- **Ogni click a vuoto aspetta comunque `InteractionDelay`.** `GameButton.Click` aspetta anche
  quando il bottone è nascosto o disabilitato, e non clicca. Succede per esempio con i passi Town →
  edificio dopo che il badge ha già aperto la schermata, o con i claim disabilitati di Quests.
  Correzione proposta: aspettare solo dopo un click vero. Non applicata il 29/09: il gioco scarica e
  ricostruisce alcuni menu quando servono (PirateShip, WorldMap) e ci mette più di 1 s, quindi le
  attese a vuoto della navigazione oggi coprono davvero schermate lente. Tolto invece il caso che
  costava di più: i claim di Quests e Merchant (`CharacterScreen.QuestClaimButtons`) ora elencano
  solo i bottoni cliccabili (Quests da 37 s a 8 s).
- **Empower controlla ogni 5 minuti** finché il rapporto non basta (`RetryDelay`). Il 29/09 su
  Steam-0: rapporto da 0,03 a 0,39 in un'ora. Con i default F2P del codice (`min_reset_ratio = 1.0`,
  nessun limite di tempo) sono 5 s ogni 5 minuti per ore; un ritardo più lungo sotto una certa soglia
  di rapporto dimezzerebbe il costo.
- **Chaos Rift a volte non apre la schermata** dal bottone della Gilda (29/09, 16:31), mentre due
  minuti dopo Guardian Holy Upgrade l'ha aperta al primo click. Non riprodotto nel giro isolato.

- `HoldButton` (Hero Upgrade) manda il pointer down ma mai il pointer up: il "rilascio" avviene
  quando il bottone smette di essere interattivo. Funziona da mesi; da tenere presente se Hero
  Upgrade si comporta in modo strano.
- I selettori di quantità si fermano sulla prima opzione x10/x5 che incontrano nel ciclo, non sulla
  più grande. Il costo è proporzionale: cambia solo il numero di click.
- `QuantityToggle`, riscritto nella pulizia del 28/09, non è ancora stato visto al lavoro: Chaos
  Rift a colpi multipli (serve Moon Stone) e gli shop degli eventi.
- Collector: i tempi tra un'apertura di chest e l'altra non sono ottimali (18/09).

## Da fare e rimandato

- **4/10 alle 14:18-14:26: build aa003a8 su Steam-0..16** (solo la riga del saldo dei gettoni di Tree of Life; cfg invariati).
- **4/10 alle 12:36-12:42: build 8117e8a su Steam-0..16** (Awakening in auto, Daily Store Offers dal
  countdown, Tree of Life oltre il livello 5, War Machines spento). Prima su Steam-9 (11:25, 11:35) e
  Steam-4 (12:25, 12:32). `apply_template.ps1 -From 0 -To 16`: 32 valori, tutti
  `warmachinestask.enabled: true -> false`; `-Check` dopo a 0. Tree of Life e Awakening rimessi in
  coda su tutte per vederli subito. 17 su 17 `Started. Enabled tasks: 39 of 42`, nessun timeout né
  eccezione, nessun giro di War Machines. Backup di cfg, DLL e log di prima in
  `C:\Repos\FirestoneBot-test-backup\2026-10-04-fleet` (quelli delle prove su Steam-0, -4, -9 in `...\2026-10-04-awakening`). Il
  secondo PC prende tutto con la procedura di `MULTI_INSTANCE_SETUP.md` (punti 5 e 14).
- **Campagna, crew per specializzazione che abbassano la potenza**: su Steam-1, -6, -10 ogni giro (6 h)
  rifà gli stessi spostamenti, la battle power scende e le crew tornano com'erano. Si potrebbe
  ricordare il piano scartato finché eroi e macchine non cambiano; costa solo 20-30 s ogni 6 h.
  4-5/10: ancora su Steam-10 (4 giri su 4) e Steam-1 (2 su 4), non più su Steam-6. Su Steam-11..15,
  una volta sola alle 15:57-15:59 del 4/10, la battle power è scesa di 0,4-4% senza crew rimesse
  (come Steam-8 e -9 il 3/10), poi stabile.
- **Riavvio completo di Steam-0..16: fatto il 30/09 alle 16:10.** Tutte e 17 girano con la
  stessa build (d19bb02: sfide degli eventi, Mini Event, e le correzioni del 30/09 che prima erano
  solo su alcune istanze) e lo stesso cfg (`apply_template.ps1 -From 0 -To 16`: 63 valori, cioè
  `start_bot_delay` 30 → 60 su Steam-2..16 e `mission_time_order` asc → desc su tutte). I cfg di
  prima sono in `C:\Repos\FirestoneBot-test-backup\2026-09-30-fleet`. Le sezioni
  `[massproductioneventtask]` e `[sigilsofprophecyeventtask]` restano nei cfg di Steam-1..16 senza
  un task: non fanno niente. Non passare l'uscita di `apply_template.ps1` a `Select-Object -First`: in
  PowerShell 5.1 ferma lo script dopo quelle righe e i cfg restanti non vengono scritti (30/09).
- **1/10 alle 11:10: build 205de34 su Steam-0..16** (quest rilette dopo il reset, uscita da Arena
  con gli avversari nascosti, colpi di Chaos Rift nel log), con lo stesso cfg (`-Check`: 0 valori
  da cambiare). Prima del riavvio sono stati svuotati `last_done_date` e `next_run_time_internal`
  delle quest saltate la mattina (Collector su Steam-2, 4, 7, 10, 11, 15; tutte e quattro su
  Steam-13 e -16; Collector su Steam-0 già alle 11:05). I cfg di prima sono in
  `C:\Repos\FirestoneBot-test-backup\2026-10-01-fleet`. Avvio 11:11-11:17, 16 su 16 `Started.
  Enabled tasks: 38 of 40`, nessun timeout né eccezione. Quest recuperate: Collector `0/4 -> 4/4`
  su Steam-2, 4, 7, 10, 15, 16 (e Steam-0), Merchant 10/10 su Steam-16 e 7/10 su Steam-13 (oggetti
  finiti); Gamer e Miner su 13 e 16 erano già completi (colpi e giocate di Decorated Heroes). Su
  Steam-11 e -13 Collector era il primo task dopo l'avvio e ha letto `not on the Daily tab` (popup
  d'avvio, vedi "Problemi noti"): riprova da solo un'ora dopo. Steam-2, con l'arena riaperta, ha
  letto di nuovo gli avversari (`24425 / 25876 / 23751`) e ha ripreso coi 3 gettoni rimasti. Il
  secondo PC va aggiornato con la stessa procedura: senza, al reset del 2/10 le stesse quest saltano
  anche lì.
- **1/10 alle 12:06: build 14244ce su Steam-0..16** (riserva di vendita del Merchant). Provata
  prima su Steam-3 (12:04), poi distribuita sulle altre con `next_run_time_internal` di Merchant
  svuotato dove la quest era incompleta. 16 su 16 `Started.`, nessun timeout né eccezione; Merchant
  a 10/10 su Steam-1, 8, 9, 13, 15 (`sold 0/N` dai tre, poi `sold N/N` dalla riserva). Steam-4
  l'aveva già chiusa alle 12:01 con 2 Scroll of Damage arrivati dalle missioni. Oggi tutte e 17 le
  quest Merchant sono complete. Alle 12:33 Steam-0 è passata a 7106092, che aggiunge solo la riga
  di log dell'ordine di Map Missions; Steam-1..16 restano su 14244ce fino al prossimo riavvio.
- **2/10: build 9b43494 (Free Pickaxes) su Steam-0..16.** Steam-0 alle 16:17, Steam-13 alle 17:10,
  le altre 15 avviate in sequenza alle 18:03-18:08: 17 su 17 `Started. Enabled tasks: 39 of 41`,
  nessun timeout né eccezione, `apply_template.ps1 -Check` a 0 valori da cambiare. Backup di cfg e
  DLL di prima in `C:\Repos\FirestoneBot-test-backup\2026-10-02-freepickaxes`. Su Steam-12 è stato
  svuotato `next_run_time_internal` del Miner per rileggerlo subito: dopo il riavvio la quest era
  già `5/5` (alle 17:05 `0/5`, nessun colpo del bot da allora) e Quests l'ha reclamata, quindi
  probabilmente il server contava i colpi che quella sessione non mostrava. Il secondo PC è stato
  aggiornato col template ancora a 15 fps (1/10, 14:44; i 10 fps sono di 5000fcf, 16:54): finché
  resta a 15 non dovrebbe avere il problema, ma la correzione va portata prima di passarlo a 10.
  **Il 3/10 alle 02:04 il secondo PC è passato a 10 fps con 094b4f6, che non ha la correzione:** va
  aggiornato a una build da 9b43494 in su (pushata il 3/10). Riguarda solo gli account a livello 50
  o più; da controllare lì `Free pickaxes: 0 ('')` e `Watchdog] Closing popup: .*GuildShop`.
- **3/10: Steam-0 sulla build con la correzione di Chaos Rift (6810f6b) e la rarità degli eroi**
  (Steam-0 riavviata più volte tra le 10:25 e le 13:01 per le prove; backup di cfg e DLL di prima in
  `C:\Repos\FirestoneBot-test-backup\2026-10-03-chaosrift`). Steam-1..16 e il secondo PC restano
  sulle build di prima fino al prossimo aggiornamento (procedura di `MULTI_INSTANCE_SETUP.md`, nessuna
  chiave nuova nei cfg).
- **Secondo PC (istanze 17-31)**: basta la procedura "Aggiornare il bot su istanze già in
  funzione" di `MULTI_INSTANCE_SETUP.md`, aggiornata l'1/10. Porta tutto quello del 30/09 (Hall of
  Heroes, i tre task nuovi, avvio a 60 s, sfide degli eventi) e dell'1/10 (quest rilette dopo il
  reset, uscita da Arena, riserva del Merchant). Nessuna chiave nuova nei cfg; c'è lo script per
  rimettere in coda le quest saltate se si aggiorna dopo le 10:00, e i controlli nel punto 11.
  **Fatto l'1/10 alle 14:44** (build 5c0bbab, prima 30/09 23:39): `apply_template.ps1 -From 17 -To
  34` ha cambiato solo i due valori di Empower (72 su 36 file), quest rimesse in coda, avvio in
  sequenza 14:45-14:52, 18 su 18 `Started. Enabled tasks: 38 of 40`, `-Check` a 0, nessun timeout
  né eccezione. I cfg e i log di prima sono in `C:\Repos\FirestoneBot-test-backup\2026-10-01-fleet`
  su quel PC. Sandbox in `C:\Sandbox\dmari` e nessun `Mods` dentro i sandbox: le DLL vanno solo nel
  percorso reale. Alle 15:00 Steam-30 è passata alla build con la correzione di Firestone Research
  (vedi "Problemi noti"); le altre 17 la prendono al prossimo aggiornamento. **3/10 alle 02:04:
  build 094b4f6 su Steam-17..34** (Emblem market, popup "New items", Meteorite Research, un click
  per volo, 10 fps). `apply_template.ps1`: 72 valori (`target_frame_rate` 15 → 10 e
  `sweep_interval_seconds` 5 → 15, rimasti indietro dall'1/10), quest non rimesse in coda (la build
  vecchia aveva già la rilettura e mancavano 8 ore al reset). Avvio 02:04-02:11, 18 su 18
  `Started. Enabled tasks: 39 of 41` e `targetFrameRate=10`, `-Check` a 0, nessun timeout né
  eccezione fino alle 02:51. Emblem market non parte (nessun account a 65). Flying Bonus Hunter: un
  click per volo (le coppie a pochi secondi sono due portatori diversi, drago e hunter). CPU alle
  02:50: 12,9% di un core per istanza (7-15), non confrontabile con il PC principale (32 thread
  logici, nessuna misura a 15 fps su questo PC). RAM all'87%, commit 67 GB su 88. Cfg di prima in
  `C:\Repos\FirestoneBot-test-backup\2026-10-03-fleet`. **3/10 alle 13:29: build a13bdfd più la
  correzione dei forzieri Iron su Steam-17..34** (Free Pickaxes, Chaos Rift, rarità degli eroi).
  `-Check` a 0 prima e dopo, quest non rimesse in coda (094b4f6 ha già la rilettura), lettura
  completa di Hall of Heroes rimessa in coda per vedere la rarità. Avvio 13:29-13:37, 18 su 18
  `Started. Enabled tasks: 39 of 41`, nessun timeout né eccezione fino alle 13:45. Cfg, log e DLL
  di prima in `C:\Repos\FirestoneBot-test-backup\2026-10-03-heroRarity`. **3/10 alle 16:12: build
  4d0e75b (campagna del Warfront) su Steam-17..34.** `-Check` prima: solo la chiave mancante
  `warfrontcampaigntask.enabled`; quest non rimesse in coda. Avvio 16:12-16:19, 18 su 18
  `Started. Enabled tasks: 40 of 42`, `-Check` dopo a 0 senza chiavi mancanti, nessun timeout né
  eccezione fino alle 16:27. Cfg di prima in `C:\Repos\FirestoneBot-test-backup\2026-10-03b-fleet`.
  Lo skip dei forzieri Iron (`can't be opened yet`) non si è ancora visto: Collector gira solo con la
  quest incompleta, quindi al reset del 4/10.
  **3/10 alle 17:31: build 4680fcf su Steam-17..34** (crew per specializzazione, 10:02). `-Check` a 0
  prima e dopo, avvio 17:31-17:38, 18 su 18 `40 of 42`, nessun timeout né eccezione fino alle 17:44;
  quest, Daily Store Offers e Daily Missions a `10/04/2026 10:02:00` su tutte e 18. La campagna
  riparte alle 22:18-22:25 (sposta le crew allora). Cfg di prima in `2026-10-03c-fleet`.
- **Default F2P sul fleet**: chiuso il 10/10. Le missioni `desc` sono passate al fleet il 30/09,
  Empower a +100% l'1/10 (scelta dell'utente, con tetto a 6 h), War Machines spento il 4/10 e i task
  Oracle accesi nel template il 10/10: resta diverso dai default del codice solo il controllo di
  Empower a 60 minuti / 6 h.
- **Rituali Oracle**: ce ne sono quattro (Obedience: forzieri solar; Harmony: comet; Concentration:
  oracle's gift ed emblemi; Serenity: lunar), da 40 minuti, uno alla volta, reset ogni 6 ore. Parte
  il primo in ordine di griglia. **Verificato il 10/10 su Steam-0** che il task ne avvia uno nuovo a
  ogni completamento (vedi la sua riga): con 3 rituali da 40 minuti in una finestra di 6 ore
  partono tutti, quindi la scelta per nome non serve. Da rivedere con l'Oracle a livello 6, quando
  si sblocca il quarto. La correzione (de76bf1) gira solo su Steam-0: Steam-1..16 e il secondo PC
  la prendono al prossimo aggiornamento (conta solo a livello 200; il template ha già i due task
  accesi, quindi fino ad allora `-Check` su Steam-1..16 mostra 2 valori da cambiare per istanza).
  Non gestito: aprire i regali dell'Oracolo, che restano nel contatore.
- Rimandati perché a cadenza h24 rendono poco: modalità "Next Milestone" di Hero Upgrade, upgrade
  globali/speciali (`upgradesButtonUI`, mai mappato), spedizione con più punti, missione del drago
  prioritaria (`MissionPin` non ha il tipo di missione).
- **Eventi non ancora gestiti** (piano in `EVENTS_PLAN.md`, con date e procedura): eventi di calendario
  (Halloween dal 23/10, poi Winter Festival), Frostfire Festival (03/12), anniversario (aprile), tab
  Medals di Decorated Heroes (novembre). Si fanno quando se ne vede la schermata dal vivo.
- **Reset alle 10:02 (dal 3/10, 3a38fc7, idea dell'utente)**: il giorno di gioco del bot parte alle
  10:02 (`GameDay`), e ogni prossimo giro che cade fra le 09:59:30 e le 10:02 (un countdown del gioco
  letto al secondo) slitta alle 10:02 (`BotTask.NextRunTime`). Alle 17:22 del 3/10 su tutte e 17 le
  istanze quest, Daily Store Offers e Daily Missions sono a `10/04/2026 10:02:00`, nessuna alle 10:00.
  **Verificato al reset del 4/10:** nessuna rilettura `right after the reset` fra le 10:02 e le 10:12 e
  Daily Missions a 3/10 (4 su Steam-0) su tutte e 17 al primo giro. Effetto collaterale: i badge si
  accendono alle 10:00 e Daily Store Offers partito prima delle 10:02 registrava il check-in su ieri
  (corretto, vedi la sua riga). **Ora legale (25-26/10):** `GameDay` usa le 10 ora locale; se
  il reset del gioco è fisso in UTC (08:00), dal 26/10 arriverà alle 09:00 locali. Il 26/10 guardare
  quando il timer delle Daily Missions arriva a zero.
- **Campagna del Warfront, crew**: le dimensioni delle crew restano quelle che ci sono (gli eroi
  liberi vanno alla più piccola; a un cambio di macchine si ridistribuiscono); dentro, ogni macchina
  prende gli eroi della sua specializzazione. Crew bilanciate o piene davanti: domanda dell'utente del
  3/10, da decidere coi numeri `x the enemy` del log (sezione 7 di `CAMPAIGN_PLAN.md` per la crew
  calcolata dai bonus degli eroi).
- Non ancora gestiti: claim gratuito del Monthly pass nello shop di Scarab's Game, missioni Dungeon
  del Warfront, moltiplicatore bulk delle War Machines, Soul stones (Hall of Heroes, livello 200).
- Scartato: la routine di push (pergamene e pouch allo stage ottimale). Fragile e rischia di
  sprecare risorse; i consumabili di gold si tengono per l'uso a mano.

## Da segnalare subito se succede

- Qualunque spesa di gemme o click su un acquisto a pagamento.
- Eclipse Stones comprate (Chaos Rift deve comprare solo Tomes of Power).
- Venduti o usati barili, gold istantaneo o meteoriti istantanee (5/10/30 min, 1 h).
- Un task che non chiude la schermata che ha aperto.
- Hall of Heroes che incanta il tier 1 di un eroe fuori dalla formazione, tranne gli eroi in sblocco
  tier (sotto la gear power del tier bloccato successivo).
- Emblem market: un forziere comprato diverso dal più raro mostrato nella sua categoria (mai uno più
  economico al suo posto, regola dell'utente), un acquisto non pagato in emblemi, o una riga
  `[FAILED] Emblem market` (click senza il calo esatto del contatore).

## Tornare indietro

Il tag `pre-campaign-2026-10-03` segna il codice prima del task della campagna del Warfront
(`CAMPAIGN_PLAN.md`), con già la rarità degli eroi e le correzioni di Chaos Rift e Free Pickaxes
(commit `a13bdfd`; cfg e DLL di Steam-0 di quel momento in
`C:\Repos\FirestoneBot-test-backup\2026-10-03-pre-campaign`). Il tag `pre-hall-of-heroes-2026-09-29`
segna il codice prima della riscrittura di Hall of Heroes (commit `6a75e0a`). Il tag `pre-cleanup-2026-09-28` segna il codice prima della pulizia (commit `a27ecf0`, già con il
riallineamento alla guida F2P). Il commit precedente al riallineamento è `10eebca`.

```powershell
cd C:\Repos\FirestoneBot
git switch --detach pre-cleanup-2026-09-28     # oppure 10eebca
# build e deploy come sopra, sull'istanza che serve (a gioco chiuso)
git switch main                                # per tornare all'ultima versione
```

Per annullare una sola parte della pulizia senza tornare indietro su tutto: `git revert <commit>`,
dove i commit sono quelli della serie successiva al tag (`git log --oneline pre-cleanup-2026-09-28..main`).
