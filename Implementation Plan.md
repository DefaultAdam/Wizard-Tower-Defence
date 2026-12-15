# Tower Defence: Implementation Plan

## 1. Game Objectives
* **Story:** The Dark Evil Wizard tries to take over the fortress. The White Wizard defends the fortress using trained magic apprentices.
* **Control Style:** The player does not control a character directly. Gameplay alternates between two views:
  1. **Battlefield View:** Watch incoming enemy waves, place apprentices, build barriers, combine units, and protect the fortress.
  2. **Skill Tree View:** Spend Tree Tokens to unlock apprentice specialisation paths after you have reached their SP milestones.
* **Win Condition:** Purchase the **Ultimate Skill (3000 SP)** to destroy the Dark Evil Wizard.
* **Loss Condition:** Enemy attacks drain your SP pool down to **`0 SP`**, destroying the fortress (Game Over).

---

## 1.1 Core Feature Responsibilities

| Core Feature | Lead Member | Targeted Prototype Scope (CW1) |
| :--- | :--- | :--- |
| **1. Placement System `[REQUIRED]`** | **Dennis** | Place Level 0 recruits onto the battlefield for a 20 SP fee, making sure the fixed maximum limit works. |
| **2. Pathing & Navigation `[REQUIRED]`** | **Dennis** | Enemies spawn at the edge of the map and walk along grid paths to the centre fortress. |
| **3. Targeting & Combat `[REQUIRED]`** | **Adam** | Level 0 recruits fight incoming enemies by throwing stones to defend the path and eliminate enemy health bars. |
| **4. Enemy Swarms `[REQUIRED]`** | **Adam** | Grunt infantry attack in groups on the path toward the fortress. |
| **5. Attack & Loss Condition `[REQUIRED]`** | **Adam** | Enemies reaching the fortress deduct SP and die instantly. Reaching 0 SP destroys the fortress (Game Over). |
| **6. SP Economy Pool `[REQUIRED]`** | **Adam** | Fortress SP pool (100 Base), where kills on battlefield award SP and placement/attacks deduct SP. |
| **7. Skill Tree & Troop Upgrades `[REQUIRED]`** | **Adam** | Adds depth and progression. Four different specialisations with upgrades and milestone to unlock to keep the game engaging. |

---

## 2. The SP Economy, Tree Tokens & Flow Graph

Skill Points (SP) are the **currency pool, and health of the fortress**.

<div align="center">

```mermaid
flowchart TD
    subgraph FortressPool ["Fortress SP Energy Pool"]
        N0["0 SP\nFortress Falls\n(GAME OVER)"]
        N1["100 SP Base Buffer\nLevel 0 Recruit (20 SP)\n(Throws Stones)"]
        N2["250 SP Milestone\nLevel 1 Apprentice Tier\n(Fee: 100 SP)"]
        N3["650 SP Milestone\nLevel 2 Veteran Tier\n(Fee: 150 SP)"]
        N4["1100 SP Milestone\nLevel 3 Master Tier\n(Fee: 200 SP & Fusion)"]
        N5["3000 SP Milestone\nUltimate Wizard Skill\n(WIN GAME)"]

        N0 <-->|"Advance / Regress"| N1
        N1 <-->|"Advance / Regress"| N2
        N2 <-->|"Advance / Regress"| N3
        N3 <-->|"Advance / Regress"| N4
        N4 <-->|"Advance / Regress"| N5

        N0 ~~~ N3
        N1 ~~~ N4
        N2 ~~~ N5
    end

    style FortressPool fill:#fcfcfc,stroke:#333,stroke-width:2px
    style N0 fill:#ffebee,stroke:#c62828,stroke-width:2px
    style N1 fill:#fff3e0,stroke:#ef6c00,stroke-width:2px
    style N2 fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style N3 fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style N4 fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style N5 fill:#e1f5fe,stroke:#0277bd,stroke-width:2px
```

</div>

```mermaid
flowchart TD
    subgraph Inflows ["SP Inflows (Earn SP)"]
        Kills["Enemy Kills on Battlefield (+SP per kill)"]
        Bench["Benched Apprentices (0.1 SP/s each, 0.5 SP/s cap)"]
    end

    subgraph Pool ["Fortress SP Pool (100 Base)"]
        Fortress["Fortress Life Force & Currency\n(0 SP = Defeat)"]
    end

    subgraph Outflows ["Unit Placement & Upgrade Fees"]
        Hire["Place Recruit (Bench or Field): 20 SP"]
        Fee1["Level 1 Upgrade Fee: 100 SP"]
        Fee2["Level 2 Upgrade Fee: 150 SP"]
        Fee3["Level 3 Upgrade Fee: 200 SP"]
    end

    subgraph Breaches ["Breach Damage (Instant Despawn)"]
        BreachDrain["Sprint: -5 SP | Grunt: -8 SP\nDisrupt: -12 SP | Juggernaut: -25 SP"]
    end

    Kills -->|"+SP"| Fortress
    Bench -->|"+capped SP/s"| Fortress
    Fortress -.->|"Spend 20 SP"| Hire
    Fortress -.->|"Spend Fee"| Fee1
    Fee1 -.-> Fee2
    Fee2 -.-> Fee3
    BreachDrain -->|"-SP direct damage"| Fortress

    style Pool fill:#fff3e0,stroke:#ef6c00,stroke-width:2px
    style Inflows fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style Outflows fill:#e1f5fe,stroke:#0277bd,stroke-width:2px
    style Breaches fill:#ffebee,stroke:#c62828,stroke-width:2px
```

---

### A. How You Gain SP & The Capped Bench Trickle

1. **Recruit Placement Cost (Bench or Field):**
   * Placing any Level 0 Recruit costs **20 SP** (deducted from the fortress pool).
   * Starting SP depends on the selected difficulty (**150 SP** Easy, **100 SP** Medium default, **60 SP** Hard); hiring your first recruit on Medium leaves **80 SP** of fortress health.
   * Placing a Level 2 Veteran directly costs **150 SP** (unlocked at 650 SP milestone).
   * **Placement Buffer Rule:** You cannot place a unit if remaining SP is less than or equal to the placement cost.
2. **Enemy Kill Rewards vs. Bench Generation:**
   * Keeping your recruit on the bench (5-slot sliding drawer, `B` hotkey) won't let you use them on the field, but each benched unit generates **0.1 SP/s** while a wave is active. The total is capped at **0.5 SP/s** for a full five-slot bench. This reserve trickle does not scale with enemy count or kill rewards. How each enemy impacts SP pool/health:

| Enemy Archetype | Attack Penalty (Loss) | Kill SP Reward (Field) |
| :--- | :---: | :---: |
| **`Sprint`** (Fast runner) | **$-5$ SP** | **$+2$ SP** |
| **`Grunt`** (Standard swarmer) | **$-8$ SP** | **$+4$ SP** |
| **`Disrupt`** (Anti-magic) | **$-12$ SP** | **$+8$ SP** |
| **`Juggernaut`** (Heavy siege) | **$-25$ SP** | **$+20$ SP** |

* **The Strategic Element:**
  * **On the field:** Recruits defend the path, preventing attacks and earning full kill SP.
  * **On the bench:** Units are safe and preserve upgrades, while a small capped trickle funds the next purchase. Field units remain the main SP source.

---

### B. Skill Tree Milestones vs. Apprentice Upgrade Fees

#### 1. Skill Tree Milestones (Pool Thresholds)
The fortress SP pool is a progress meter. When you achieve a new milestone you unlock the ability to train apprentices:
* **100 SP (Starting Base):** Unlocks **Level 0 Recruit** (20 SP to place, throws stones).
* **250 SP Pool:** Unlocks **Level 1 Apprentice** (Physical, Mechanic, Magic, Imaginary).
* **650 SP Pool:** Unlocks **Level 2 Veteran** (+25% power and hit speed).
* **1100 SP Pool:** Unlocks **Level 3 Master** (+50% power and hit speed & unlocks 3-to-1 Super Fusion).
* **3000 SP Pool:** Unlocks the **Ultimate Skill** to defeat the Dark Evil Wizard and **Win the Game**.

#### 2. Small Apprentice Upgrade Fees (Deducted from Pool)
Once a tier is unlocked in your skill tree, you pay a fee per apprentice to upgrade them:

| Action / Tier | Prerequisite Pool | SP Cost / Fee | What It Unlocks |
| :--- | :---: | :---: | :--- |
| **Place Level 0 Recruit** | **100 SP Base** | **20 SP** | Deploy recruit to bench (reserve trickle) or field (stone-thrower). |
| **Upgrade to Level 1** | **250 SP** | **100 SP** | **Specialisation:** Select one of 4 branches (*Physical, Mechanic, Magic, or Imaginary*). |
| **Upgrade to Level 2** | **650 SP** | **150 SP** | **Veteran Status:** $+25\%$ spell damage and cast rate. |
| **Upgrade to Level 3** | **1100 SP** | **200 SP** | **Master Status:** $+50\%$ damage/area, and **unlocks 3-to-1 Super Fusion**. |
| **Ultimate Skill** | **3000 SP** | **Goal Met** | **Game Victory:** Casts the final spell that kills the Dark Evil Wizard. |

---

### C. Attacks & Skill Regression
* When enemies attack the fortress, they deduct SP directly from the pool (Sprint $-5$, Grunt $-8$, Disrupt $-12$, Juggernaut $-25$).
* **Milestone Re-Locking:**
  * If an attack puts your SP pool below an active milestone (e.g., from 152 SP down to 144 SP), that tier in the skill tree locks again until you regain enough SP to reach 150 SP.
* **LIFO Regression on Negative SP:**
  * If your SP pool regresses below an active milestone, using, training, and upgrading apprentices is locked until you reach the milestone threshold.
  * If attacks bring your pool **below 0 SP**:
    * You must defeat enemies to regain SP or else you lose.
* **Fortress Destruction (Defeat):**
  * If your pool is brought down to **0 SP** (all 100 base SP lost) $\rightarrow$ **Game Over**.

---

### D. Tree Token Currency

* **Purpose:** Tree Tokens are used to unlock paths on the skill tree.
* **Starting Balance and Wave Reward** The game begins with 0 tree tokens. Every wave beaten rewards the player with 1 tree token.
* **Path Purchases:** The skill tree has 4 different branches for the 4 different tower types. A level 1 upgrade costs 1 tree token. A level 2 upgrade costs 2 tree tokens.
* **HUD Feedback:** Both the battlefield HUD and skill-tree window show the number of tree tokens that the player has. The paths on the skill tree state how many tree tokens are required to purchase them.

---

## 3. The 4 Apprentices

### A. The 4 Level 1 Specialisations (Unlocked at 250 SP Milestone, 1 Tree Token Path Fee)

| Magic Type | Combat Role | Implemented Spell Behaviour | Best Strategic Use |
| :--- | :--- | :--- | :--- |
| **Physical** | Damage Dealer | Fires **Energy Bolts** on an independent timer (`0.8s` Apprentice, `0.5s` Veteran/Master) dealing `50%` tower damage at `1.75x` speed and `1.8x` projectile size. | Eliminating enemy health bars quickly. |
| **Mechanic** | Crowd Pusher | Throws hit enemies backward along their path in a parabolic arc (`2` cells Apprentice, `3` cells Veteran/Master) with a `3s` throw cooldown. | Pushing enemies away from the fortress and dealing damage. |
| **Magic** | Crowd Stunner | Traps hit enemies in floating purple bubbles (`1.5s` Apprentice, `2.5s` Veteran/Master), lifting them into the air with `2s` post-pop bubble immunity. | Freezing fast or dangerous enemies in place. |
| **Imaginary** | Barrier Builder | Spawns physical walls `2` cells ahead of the target (1 active wall/troop; `100 HP` / `6s` CD / `8s` life at Lvl 1; `200 HP` / `4s` CD / `10s` life at Lvl 2+). | Blocking enemies (`25 DPS` to break) and absorbing attacks. |

### B. Apprentice Deployment Rules
* **Bench:** Recruits wait in the 5-slot Reserve Bench (`B` hotkey). Units can be hired directly to the bench (20 SP), deployed to the field, or recalled from the field (preserving level, branch, Super status, and combat stats, and clearing active Imaginary walls). While benched, they generate a capped **0.1 SP/s per unit** reserve trickle during active waves.
* **Direct Placement:** You can place Level 0 recruits directly onto the battlefield for a 20 SP fee. They fight by throwing stones. Level 2 Veterans can also be placed directly for 150 SP once unlocked.
* **Field Upgrades:** You can upgrade apprentices directly on the battlefield by paying their upgrade fee (100 SP for Lvl 1, 150 SP for Lvl 2, 200 SP for Lvl 3) after reaching the SP milestone for the tier and unlocking the branch path in the skill tree (1 Tree Token for Lvl 1, 2 Tree Tokens for Lvl 2).
* **Apprentice Limits:** There is a dynamic maximum limit of apprentices you can place on the battlefield that scales with waves (`Wave + 4`, up to 25).
* **Area of Effect Splash:** Level 2 Veterans throw boulders dealing area splash damage (2.0 to 2.5 radius, 50% splash damage).
* **Apprentices Can't Die:** Once placed on the battlefield, apprentices don't die. But can be locked if they aren't in the right milestone. 

---

## 4. 3-to-1 Super Apprentice Fusion (Level 3 Units Only)

* **Rule:** Combine **3x Level 3 apprentices** of the **exact same specialisation branch**.
* **Level Requirement:** Must be Level 3 (unlocked at 1100 SP milestone, upgraded with 200 SP fee). Levels 0, 1, and 2 can't fuse.
* **Where to Fuse:** Either on the **Reserve Bench** (Bench Fuse button + 3 occupied Level 3 slots) or the **Battlefield** (Troop Inspector Fuse button + selecting 2 more Level 3 units). Super Apprentices cannot fuse again and can be benched/redeployed.
* **The Fusion Math ($3 \times 2\times = 6\times$):**
  * 3 individual Level 3 units produce $3.0\times$ power.
  * When fused, the Super Apprentice merges all 3 units together ($3\times$) and applies a $2\times$ Super bonus multiplier:
    $$\text{Total Super Power} = 3 \times 2\times = \mathbf{6\times} \text{ of a single Level 3 Apprentice}$$

### Super Apprentice Spells Table

| Magic Branch | Super Title | Empowered Super Spell | Implemented Field Power ($6\times$ Level 3 Output) |
| :--- | :--- | :--- | :--- |
| **Physical** | Super Physical | **Piercing Rail-Blast** | Fires a beam dealing **$6\times$ tower damage**, piercing 2 enemies and exploding on the 3rd hit for `50%` beam damage ($3\times$ tower damage) in `aoeRadius`. |
| **Mechanic** | Super Mechanic | **Gravitational Slam** | AoE slam within `attackRange` dealing tower damage and throwing all hit enemies back **`18` tiles** ($6\times$ veteran `3`-tile throw) with `1.5x` throw duration. |
| **Magic** | Super Magic | **Stasis Storm** | **`6`-tile radius** storm dealing tower damage and bubbling all hit enemies for **`15s`** ($6\times$ veteran `2.5s` freeze). |
| **Imaginary** | Super Imaginary | **Fortified Wall** | Manifests a fortified wall with **`1200 HP`** ($6\times$ veteran `200 HP`), `4s` cooldown, `10s` lifetime, and 1 active wall limit. |

---

## 5. Enemy Archetypes, 1:1 Weaknesses & Attack Damage

### The 4 Enemy Archetypes
1. **`Sprint`:** Fast runner that runs quickly across the path towards the fortress.
2. **`Grunt`:** Standard infantry that attacks in groups.
3. **`Disrupt`:** Immune to freezing from magic attacks. Also provides an aura to nearby enemies that gives 25% freeze resist
4. **`Juggernaut`:** Heavily armoured tank with massive health.

### 1:1 Weakness Matrix

| Enemy Archetype | Main Threat | Weakness | Detailed Mechanical Weakness Effect |
| :--- | :--- | :--- | :--- |
| **`Grunt`** | Pushes in large groups | **Physical** | **$2\times$ Damage:** Grunts have basic armour. Energy bolts deal double damage. |
| **`Juggernaut`** | Heavy armour and high health | **Mechanic** | **$2\times$ Throw Distance:** Armour does not stop physics force. Mechanic spells throw the Juggernaut twice as far back. |
| **`Sprint`** | Moves quickly | **Magic** | **$2\times$ Bubble Duration:** Sprint relies entirely on movement speed. Magic bubbles keep Sprint floating in midair for twice as long. |
| **`Disrupt`** | Bubble immunity and a resistance aura | **Imaginary** | **20 DPS While Blocked:** Imaginary walls damage Disrupt continuously while it is being blocked by the wall.

---

## 6. Fortress Attack Damage Table (Deducted from the SP Pool)
When an enemy reaches the fortress, it does attack damage directly against the SP pool and **dies immediately**. Breach damage scales with the current wave so a large SP pool still carries risk:

`damage = base * (1 + 0.25 * (wave - 1)) * difficultyMultiplier`

| Enemy Archetype | Base Attack Damage | Balance Rationale |
| :--- | :---: | :--- |
| **`Sprint`** | **5 SP** | Fast but fragile. Late-wave breaches still punish missed defence. |
| **`Grunt`** | **8 SP** | Standard infantry swarmer. A dense swarm reaching the fortress quickly drains SP. |
| **`Disrupt`** | **12 SP** | Anti-magic explodes upon reaching the fortress, dealing medium-high SP damage. |
| **`Juggernaut`** | **25 SP** | Massive ram. At wave 24 a breach deals 169 SP before difficulty scaling. |

---

## 7. Pathing Mechanics

* **Grid Paths & Enemy Movement:** Enemies spawn at the edge of the map and walk along 3 scaled grid paths (`BuildSmallPaths`, `BuildMediumPaths`, `BuildLargePaths`) towards the fortress in the centre, framed by the Dungeon environment (`DungeonTiles` with perimeter walls, towers, and props).
* **Attack Obstacle Logic:**
  * **Imaginary Walls:** Physical roadblocks. Enemies stop `0.6` cells in front and deal `25 DPS` until the wall breaks (shrinking with damage) or expires before continuing towards the fortress. Blocked Disrupts take `20 DPS` from the wall, while other enemies do not take any damage.
  * **Magic Bubbles:** Lifts enemies into midair, preventing movement or attacks until the bubble pops (`2s` post-pop immunity). Disrupt is immune to freezing, and its aura reduces bubble duration of nearby enemies by `25%`. Attack damage is not changed.
  * **Mechanic Throws:** Brings enemies backward down the path in a parabolic arc (`3s` throw cooldown), forcing them to re-walk.
  * **Apprentices:** Apprentices can't die. They remain on the field to attack enemies continually.

---

## 8. Enemy Wave Progression & Health Scaling

### A. Health Scaling Progression
Enemy health increases from **Round 3**, and then steadily gains difficulty:
* **Standard (Grunt):** 60 HP base; flat for Rounds 1–2; gains **+20 HP** each round starting from Round 3.
* **Sprint:** 30 HP base; debuts on **Round 3** at base health; gains **+10 HP** each round starting from Round 4.
* **Juggernaut:** 300 HP base; debuts on **Round 6** at base health; gains **+50 HP** each round starting from Round 7.
* **Disrupt:** 150 HP base; debuts on **Round 8** at base health; gains **+30 HP** each round starting from Round 9.

One Level 0 recruit deals 20 damage per 1.25s, so early enemies must die inside a single 5-tile firing pass. The base health values are set to that threshold.

Each enemy then multiplies its scaled health by **1.07x per scaling wave** (`healthGrowthPerWave`). Flat growth keeps early waves readable; compounding growth stops a fixed tower line from covering late waves. Effective Standard enemy health after the multiplier:

| Wave | Standard HP (flat + 1.07x) |
| :---: | :---: |
| **Wave 5** | **147 HP** |
| **Wave 10** | **378 HP** |
| **Wave 15** | **771 HP** |
| **Wave 20** | **1,420 HP** |
| **Wave 25** | **2,465 HP** |
| **Wave 30** | **4,123 HP** |
| **Wave 35** | **6,718 HP** |
| **Wave 40** | **10,726 HP** |

The table below lists the flat component before the **1.07x** multiplier:

| Wave | Standard Enemy (+20/wave) | Sprint Enemy (+10/wave) | Juggernaut Enemy (+50/wave) | Disrupt Enemy (+30/wave) |
| :---: | :---: | :---: | :---: | :---: |
| **Wave 1** | **60 HP** | *(not spawning)* | *(not spawning)* | *(not spawning)* |
| **Wave 2** | **60 HP** *(flat base)* | *(not spawning)* | *(not spawning)* | *(not spawning)* |
| **Wave 3** | **80 HP** | **30 HP** *(debut base)* | *(not spawning)* | *(not spawning)* |
| **Wave 4** | **100 HP** | **40 HP** | *(not spawning)* | *(not spawning)* |
| **Wave 5** | **120 HP** | **50 HP** | *(not spawning)* | *(not spawning)* |
| **Wave 6** | **140 HP** | **60 HP** | **300 HP** *(debut base)* | *(not spawning)* |

### B. Wave-Tiered Spawn Distribution
* **Waves 1–2:** 100% Standard enemies.
* **Waves 3–5:** 50% Standard enemies, 50% Sprint enemies.
* **Waves 6–7:** 47.5% Standard enemies, 40.5% Sprint enemies, 12% Juggernaut enemies.
* **Waves 8+:** 45% Standard enemies, 30% Sprint enemies, 20% Juggernaut enemies, 5% Disrupt enemies.

### C. Movement Speeds
* **Standard (Grunt):** 2.0 units/s
* **Sprint:** 4.0 units/s
* **Juggernaut:** 1.25 units/s
* **Disrupt:** 2.5 units/s

### D. Wave Spawner Mechanics
* **Spawn Intervals:** Begins at 0.4s and reduces by 0.05s per wave down to a 0.15s minimum.
* **Group Sizing:** Group size increases by +1 every 2 waves (`currentWave % 2 == 0`), capped at **6**.
* **Wave Enemy Cap:** No wave spawns more than **60** enemies.
* **Wave Enemy Count Bonus Scaling:**
  * First wave: **5** enemies.
  * Waves 1–4: +2 extra enemies per wave.
  * Waves 5–9: +3 extra enemies per wave.
  * Waves 10–14: +4 extra enemies per wave.
  * Waves 15+: +5 extra enemies per wave.

---

## 9. Difficulty & Map Size Selection HUD

* **Pre-Battle Pause:** The game starts paused (`Time.timeScale = 0f`, wave spawning paused) until the player confirms their settings in `DifficultySelectionHUD`. The Skill Tree is also automatically initialized at startup if missing from the scene.
* **Difficulty Modifiers:**
  * **Easy:** `150` Starting SP, `0.85x` enemy HP and breach damage, `4s` between waves.
  * **Medium:** `100` Starting SP, `1.0x` enemy HP and breach damage, `3s` between waves.
  * **Hard:** `60` Starting SP, `1.2x` enemy HP and breach damage, `2s` between waves.
* **Map Size Presets:** Each difficulty offers 3 map size presets that dynamically resize `Grid`, clip `DungeonTiles` ground/path tiles (preserving perimeter walls, towers, and props), and frame `Camera.main`:
  * **Easy:** Compact (`40x24`), Standard (`50x30`), Spacious (`60x36`).
  * **Medium:** Small (`45x26`), Default (`50x30`), Expansive (`55x34`).
  * **Hard:** Cramped (`38x22`), Grand (`50x30`), Colossal (`65x40`).

---

## 10. Visual Feedback

The visual feedback is in `Main.unity` under `Visual Feedback`. Health bars and floating popups are prefab copies, so they can be adjusted in the inspector.

### A. Enemies
* Every hit flashes the enemy white and punches its scale briefly.
* A small billboard health bar appears above an enemy after its first hit and turns green, then yellow, then red.
* Damage numbers come from the hit point. They are summed/limited per enemy so chip damage does not spam the screen.
* When killed a bigger red number, and the SP reward is shown.

### B. Waves and Timer
* A centred pop up announces each wave with its enemy count and shows each cleared wave.
* The wave timer turns yellow at 3 seconds and turns red with a pulse at 1.5 seconds.
* During a wave, the timer line shows how many enemies are left.

### C. Skill Points
* Gaining SP pulses the SP text and slider green and shows a floating `+N SP` popup.
* Spending SP pulses them red. The `-N SP` popup appears where the action happened.
* The milestone line flashes when the fortress crosses into a new milestone.
* Skill tree nodes glow green when they become affordable, and a rejected unlock flashes red.

### D. Fortress Breach
* An enemy that reaches the fortress triggers a red screen flash, a short camera shake and a `-N SP` popup.
