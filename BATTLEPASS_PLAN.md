# Piano: le sfide giornaliere e settimanali del Battle Pass (Path of Glory)

> Scritto il 2026-12-02. Solo analisi: niente codice ancora. Oggi il bot incassa i premi del pass
> (`PathOfGloryTask`) ma non guarda mai la scheda Challenges: le sfide si completano solo se un altro
> task, per caso, fa la cosa giusta.

## 1. Cosa offre il gioco (dal dump `tests/GameApi/CoreASM.dll.api.txt`)

Le sfide sono già dati del gioco, non serve leggere lo schermo (stessa strada del piano GAMESTATE):

- `BattlePassHandler.bpChallenges`: `Dictionary<BpChallengeCode, BpChallenge>`. Ogni `BpChallenge` ha
  `currentProgress`, `requirement`, `completed`, `gloryReward`, `challengeType` (Daily/Weekly).
- `BattlePassHandler.CheckChallengeUnlocked(code)`: la settimana è aperta e il livello basta.
- `BattlePassHandler.heroesOnChallenge` (`List<HeroCode>`) e `BattlePassChallengeRaw.h`: l'eroe a caso
  delle sfide "Kill 100 enemies with [eroe]". Una per settimana, e le settimane si sommano (alla
  settimana 4 sono 4 eroi in gara).
- `CheckHeroOnChallenge`, `AddHeroKills`: le uccisioni contano per eroe.
- `CompleteChallengesWithMaxedTrees`: le sfide di ricerca si chiudono da sole se gli alberi sono finiti.
- Il progresso lo aggiunge il gioco (`AddChallengeProgress`), come per le quest. Nessun pulsante
  "riscuoti" sulla scheda (c'è solo `tickOverlay`): completare la sfida dà la gloria. **Da confermare
  con la sonda** (sezione 5).

Le 27 sfide (wiki; livello minimo tra parentesi, gloria dopo il trattino):

| Quando | Sfida | Codice | Chi la fa già | Cosa manca |
|---|---|---|---|---|
| Giorno | Dona 1500 monete di gilda (liv 10) 25 | `DonateGuildCoins` | niente | `EventChallengeActions.Donate` (esiste) |
| Giorno | 8 missioni sulla mappa, 25 | `CompleteMapMissions` | `MapMissionsTask` | niente: conta da sola |
| Giorno | 4 ricerche Firestone, 25 | `FirestoneResearchesDaily` | `FirestoneResearchTask` | niente |
| Sett. 1 | 100 uccisioni con [eroe], 130 | `KillEnemiesHeroWeek1` | niente | eroe in squadra (sezione 3) |
| Sett. 1 | Apri 20 forzieri, 170 | `OpenChests` | `CollectorQuestTask` | `CollectorQuestTask.OpenChests` (esiste) |
| Sett. 1 | Illumina guardiani 6 volte, 180 | `EnlightenmentGuardian` | `GuardianTrainingTask` | `Enlighten` (esiste) |
| Sett. 1 | 200 uccisioni con un guardiano, 210 | `KillEnemiesGuardian` | il guardiano in battaglia | da verificare |
| Sett. 1 | 6 ricerche meteorite, 150 | `MeteoriteResearches` | `MeteoriteResearchTask` | `Research` (esiste) |
| Sett. 1 | 30 missioni di ricognizione, 160 | `CompleteScoutMissions` | `MapMissionsTask` | scegliere il tipo di missione |
| Sett. 2 | 100 uccisioni con [eroe], 130 | `KillEnemiesHeroWeek2` | niente | come sopra |
| Sett. 2 | 40 giocate alla taverna (liv 15), 170 | `TavernRolls` | `GamerQuestTask` | `Play` (esiste) |
| Sett. 2 | 10 missioni di guerra, 180 | `CompleteWarMissions` | `MapMissionsTask` | tipo di missione |
| Sett. 2 | 3 upgrade albero personale (liv 10), 210 | `PersonalTreeUpgrades` | `TreeOfLifeTask` | `Buy` (esiste), ma vedi regola del 50 |
| Sett. 2 | 15 upgrade mercante esotico (liv 30), 150 | `ExoticMerchantUpgrades` | niente | `MerchantQuestTask.Upgrade` (esiste) |
| Sett. 2 | 1500 upgrade speciali, 160 | `CustomUpgrades` | `HeroUpgrade` | niente: conta da sola |
| Sett. 3 | 100 uccisioni con [eroe], 130 | `KillEnemiesHeroWeek3` | niente | come sopra |
| Sett. 3 | 10 spedizioni di gilda (liv 10), 170 | `GuildExpeditions` | `ExpeditionTask` | niente, ma serve il tempo |
| Sett. 3 | Allena guardiani 5 volte, 180 | `TrainGuardian` | `GuardianTrainingTask` | verificare se "train" è diverso da "enlighten" |
| Sett. 3 | 30 colpi al cristallo (liv 50), 210 | `ArcaneCrystalHits` | `MinerQuestTask` | `HitCrystal` (esiste) |
| Sett. 3 | Vendi 50 oggetti al mercante (liv 30), 150 | `ExoticMerchantSales` | `MerchantQuestTask` | `Sell` (esiste) |
| Sett. 3 | 10 missioni di avventura, 160 | `CompleteAdventureMissions` | `MapMissionsTask` | tipo di missione |
| Sett. 4 | 100 uccisioni con [eroe], 130 | `KillEnemiesHeroWeek4` | niente | come sopra |
| Sett. 4 | 5 forzieri gear rari o meglio, 170 | `OpenRareOrHigherGearChests` | `CollectorQuestTask` | aprire proprio quelli |
| Sett. 4 | 5 upgrade a una war machine (liv 50), 180 | `WarmachineUpgrades` | `WarMachinesTask` | niente |
| Sett. 4 | 10 combattimenti nell'arena (liv 80), 210 | `ArenaOfKingsFights` | `ArenaOfKingsTask` | niente (5 token al giorno: 2 giorni) |
| Sett. 4 | 6 missioni di liberazione (liv 50), 150 | `LiberationMissionsWins` | `WarfrontDailyMissionsTask` | niente |
| Sett. 4 | 10 ricerche Firestone, 160 | `FirestoneResearchesWeekly` | `FirestoneResearchTask` | niente |

Le settimane si aprono il 1, 8, 15, 22 del mese e si azzerano a fine mese. Gloria possibile in un mese:
~6250 (giornaliere 75 x 30, settimanali 4 x 1000). Il traguardo 35 ne chiede 3500: **basta il 56%**.
Ai traguardi 31 (75 contratti), 33, 34 e 35 stanno i premi che all'utente servono (contratti per i
mercenari).

## 2. Che cosa è già pronto e si riusa

Il lavoro vero (le azioni) esiste: l'ha scritto `EventChallengeActions` per le sfide degli eventi.
Nove azioni, ognuna con "quanti ne mancano" e un callback coi passi fatti, più la regola
`AfterQuest<T>`: un'azione che spende la stessa risorsa di una quest giornaliera aspetta che quella
quest sia fatta (la quest sblocca le settimanali). `FormationTask` sa già mettere in squadra un eroe
per una sfida del mini-evento (`_forced`, `Wanted`) e toglierlo a sfida finita.

Quindi **nessuna azione nuova nella fase 1**: serve solo leggere le sfide dal gioco e chiamare
quelle che ci sono.

## 3. Disegno (la versione pigra)

**a) `GameState`: due letture nuove** (accanto a `CalendarChallenges` / `MiniChallenges`)
- `BattlePassChallenges`: lista `(Kind, Done, Target, Daily)` delle sfide sbloccate e non completate,
  con una `switch` `BpChallengeCode -> ChallengeKind` come `CalendarKind` / `MiniKind`. Le sfide che
  non servono (passive) restano `NotHandled`.
- `BattlePassKillHero`: l'eroe della prima sfida `KillEnemiesHeroWeekN` sbloccata e non finita, se
  l'account lo ha (come `MiniEventKillHero`).

**b) Un task: `PathOfGloryChallengesTask`** in `src/Tasks/BattlePass/`, gruppo `Character`, scoperto
da solo (BotManager prende ogni sottoclasse di `BotTask`). Esecuzione:
1. Legge `BattlePassChallenges` dal gioco. Niente da fare = `NextRunTime` fra un'ora, senza aprire schermi.
2. Per ogni sfida gestita con Done < Target chiama `EventChallengeActions.Complete`.
3. Rilegge dal gioco (immediato, niente schermo da aprire) fino a 3 giri, poi si ferma.
4. Firma dello stato come `EventTask._quietSignature`: se non cambia nulla non riapre niente.
Si accende alla mezz'ora dopo il reset (le quest vanno prima) e ogni ora. Config: `enabled`,
`dry_run` (default true al primo rilascio: logga cosa farebbe) e, se serve, `skip_kinds`.

**c) `FormationTask`: l'eroe della sfida**
`Wanted` oggi è l'eroe del mini-evento. Diventa "mini-evento, altrimenti `BattlePassKillHero`". Un
eroe alla volta, come adesso: 100 uccisioni sono minuti di battaglia, e a fine sfida l'eroe esce
(il meccanismo c'è già). Se più sfide chiedono eroi diversi, vanno in fila.
Costo: pochi minuti con un eroe più debole in squadra, due swap, una volta alla settimana per eroe.

**d) Fase 2: missioni sulla mappa per tipo.** Ricognizione 30, guerra 10, avventura 10, liberazione 6:
`MapMissionsTask` oggi sceglie "la più lunga per prima". Quando una sfida di un tipo è aperta, quel
tipo passa avanti. Serve prima capire dove la scheda missione dice il tipo (da cercare in
`MissionPreview`) e se il gioco lo espone (`MissionsHandler`).

**e) Fase 3: i due casi con un'azione nuova.** Forzieri gear rari o meglio
(`OpenRareOrHigherGearChests`: `CollectorQuestTask` apre "il più economico per prima", quindi può non
toccarli) e `TrainGuardian` se si scopre che è un'azione diversa da `Enlighten`.

## 4. Le regole dell'utente (28/11) che le sfide non devono rompere

| Sfida | Conflitto | Proposta |
|---|---|---|
| `PersonalTreeUpgrades` (3 upgrade) | l'albero si ferma al 50, i token vanno alle War Machines | a 50 salta; sotto 50 fa gli upgrade (li farebbe comunque) |
| `EnlightenmentGuardian`, `TrainGuardian` | Strange Dust: solo guardiani ed eroi | ok, è proprio guardiani |
| `DonateGuildCoins` | si dona 1000 alla volta: 1500 sono 2000 | stessa soglia degli eventi (accettata il 30/09); solo se le monete bastano |
| `ArcaneCrystalHits` (30) | spende piccozze | dopo la quest Miner (guardia `AfterQuest`) |
| `ExoticMerchantUpgrades`, `ExoticMerchantSales` | monete esotiche / oggetti | dopo la quest Merchant (guardia `AfterQuest`) |
| `TavernRolls` (40) | token della Taverna | dopo la quest Gamer; già così per gli eventi |
| Midas | prezioso | nessuna sfida lo tocca |

## 5. Fase 0: la sonda (prima di scrivere il task)

Una riga di log al giorno su Steam-27 (stesso metodo di `GameStateProbe`), che scrive per ogni
`bpChallenges`: codice, tipo, `currentProgress/requirement`, `completed`, `CheckChallengeUnlocked`,
più `heroesOnChallenge`. Da rispondere con dati veri:
1. Completare una sfida dà subito gloria o serve altro? (`gloryReward`, `OnGloryGain`)
2. `heroesOnChallenge`: gli eroi sono 1 per settimana? Le uccisioni contano solo per l'eroe in squadra?
3. A che ora scattano le giornaliere (`ResetBpProgress(OnDayChange)`) rispetto al reset 10:00 UTC
   di `GameDay`? E l'azzeramento del mese?
4. I contatori delle sfide di missione, spedizioni, arena e ricerche salgono davvero da soli?
5. `KillEnemiesGuardian`: basta il guardiano che c'è già?
6. Quanto dura una spedizione: 10 in 7 giorni si fanno?

Se un punto smentisce il piano si cambia prima, non dopo.

## 6. Ordine e rilascio

1. Sonda su Steam-27 (24 h), poi decisioni sui punti aperti sotto.
2. `GameState.BattlePassChallenges` + `PathOfGloryChallengesTask` in dry run, Steam-27.
3. `FormationTask` con l'eroe della sfida.
4. Dry run spento su Steam-27, poi flotta (riavviare Steam-27 subito dopo il deploy, azzerare
   `last_done_date` / `next_run` del task; le regole di rilascio dell'utente).
5. Fase 2 (tipi di missione), poi fase 3 se serve.

Verifica: un test unitario solo dove la logica è pura (la `switch` dei codici dipende dalle DLL del gioco
e non entra nel progetto dei test): il resto si controlla col log in dry run, riga per sfida.
Il file di test esiste già per le regole di testo (`ChallengeParserTests`); non ne serve uno nuovo.

## 7. Domande aperte (default tra parentesi: si parte da questi)

1. **Albero personale a 50, sfida da 3 upgrade (settimana 2, 210 gloria):** salto (sì) o spendo 3 token?
2. **Monete di gilda:** 1500 al giorno per 25 gloria. Donare ogni giorno 2000 monete vale quei 25? (sì, solo se
   le monete avanzano; se servono allo shop di gilda, no)
3. **Solo il necessario?** Per i 3500 basta il 56% della gloria. Salto le sfide costose quando il
   traguardo 35 è già sicuro? (no: le faccio tutte, e lo si aggiunge dopo se serve)
4. **Forzieri gear rari o meglio:** oggi `gear_chest_reserve` tiene da parte una scorta. Per la
   sfida della settimana 4 posso toccarla? (no)
