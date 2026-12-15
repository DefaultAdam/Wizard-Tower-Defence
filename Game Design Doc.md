# Wizard Tower Defence - Game Design Document

**Working Title:** Wizard Tower Defence  

---

## 1. Game Objectives
* **Story:** The Dark Evil Wizard tries to take over the fortress. The White Wizard defends the fortress using trained magic apprentices.
* **Control Style:** The player does not control a character directly. Gameplay alternates between two views:
  1. **Battlefield View:** Watch incoming enemy waves, place apprentices, build barriers, combine units, and protect the fortress.
  2. **Skill Tree View:** Spend Tree Tokens to unlock apprentice specialisation paths after you have reached their SP milestones.
* **Win Condition:** Purchase the **Ultimate Skill (3000 SP)** to destroy the Dark Evil Wizard.
* **Loss Condition:** Enemy attacks drain your SP pool down to **`0 SP`**, destroying the fortress (Game Over).

---

## 1.1 Planned Features

Features are in categories:
* **`[REQUIRED]`**: Essential core features for the **Playable Prototype (CW1)**.
* **`[ADDITIONAL]`**: Advanced systems and mechanics for the **Final Game (CW2)**.
* **`[APPROVED]`**: Design modifications from standard tower defence mechanics that have been approved.

---

### 1. Apprentice / Unit Placement System
* **1.1 Battlefield Direct Placement `[REQUIRED]`**: You can place Level 0 recruits directly onto the battlefield for a 20 SP fee. They fight by throwing stones. Level 2 Veterans can also be placed directly for 150 SP once unlocked. Unit placement is prevented if remaining SP is less than or equal to the placement cost.
* **1.2 Apprentice Placement Limits `[REQUIRED]`**: There is a dynamic maximum limit of apprentices you can place on the battlefield scaling with waves (`Wave + 4`, up to a maximum of 25).
* **1.3 Placement Controls & HUD Feedback `[REQUIRED]`**:
  * **HUD Placement Toggle Button**: A dedicated button on the HUD to enter and cancel recruit placement mode.
  * **Cursor Highlight Validation**: A grid cursor outline that changes colour dynamically (Green for valid placement, Red for invalid/blocked/path/limit reached).
  * **HUD Floating Deduction Text**: Animated visual feedback (-20 SP) that pops up on the HUD when a recruit is placed.
  * **Live Recruit Counter**: An on-screen HUD counter tracking active placed apprentices against the maximum placement limit.
  * **Troop Inspector Panel**: An on-screen panel displaying selected troop name, tier, and combat stats.
* **1.4 Apprentice Non-Death Rule `[APPROVED]`**: Once placed on the battlefield, apprentices don't die. But can be locked if they aren't in the right milestone. They remain on the field to attack enemies continually.
* **1.5 Reserve Bench Placement `[ADDITIONAL]`**: A 5-slot sliding drawer (`B` hotkey or HUD button) where recruits can be hired directly (20 SP), deployed to the battlefield, or recalled/benched from the field (preserving level, branch, Super status, and combat stats, and clearing active Imaginary walls). While benched, each unit generates a **0.1 SP/s** reserve trickle during active waves, capped at **0.5 SP/s** for a full bench.
* **1.6 Field Apprentice Upgrades `[REQUIRED]`**: You can upgrade apprentices directly on the battlefield by paying their upgrade fee (100 SP for Lvl 1, 150 SP for Lvl 2, 200 SP for Lvl 3) after unlocking the branch path in the skill tree (1 tree token for Lvl 1, 2 tree tokens for Lvl 2).

### 2. Pathing & Navigation System
* **2.1 Grid Paths & Edge Spawning `[REQUIRED]`**: Enemies spawn at the edge of the map and walk along grid paths toward the fortress in the centre.
  * **3 Distinct Lanes & Scaled Layouts**: Three structured spawn lanes (Left, Top, and Right paths) with dedicated Small, Medium, and Large path layouts that scale with the selected map size, framed by a Dungeon environment (`DungeonTiles` with perimeter walls, towers, and props).
* **2.2 Fortress Breach & Attack Damage `[REQUIRED]`**: When an enemy reaches the fortress, it does attack damage directly against the SP pool and dies immediately. Breach damage scales with the wave (`base * (1 + 0.25 * (wave - 1))`) and difficulty, so a large SP pool still carries risk.
* **2.3 Obstacle & Roadblock Interactions `[ADDITIONAL]`**: Imaginary walls are physical roadblocks placed on path cells (1 active wall per troop). Enemies stop `0.6` cells in front and deal `25 DPS` until the wall breaks (shrinking as it takes damage) or expires before continuing toward the fortress. While blocked, Disrupt enemies take `20 DPS` from the wall.

### 3. Combat, Spells & 4 Magic Specialiations
* **3.1 Level 0 Recruit Combat `[REQUIRED]`**: Level 0 Basic Recruit throws stones to defend the path and eliminate enemy health bars.
* **3.2 Physical Magic Specialisation `[ADDITIONAL]`**: Damage Dealer that fires Energy Bolts on an independent timer (`0.8s` Apprentice, `0.5s` Veteran/Master) dealing `50%` tower damage at `1.75x` speed and `1.8x` projectile size, eliminating enemy health bars quickly.
* **3.3 Mechanic Magic Specialisation `[ADDITIONAL]`**: Crowd Pusher that uses physics force to lift enemies and throw them backward along their path in a parabolic arc (`2` cells Apprentice, `3` cells Veteran/Master) with a `3s` throw cooldown.
* **3.4 Magic Specialisation `[ADDITIONAL]`**: Crowd Stunner that traps enemies in floating purple bubbles (`1.5s` Apprentice, `2.5s` Veteran/Master), lifting them into the air so they can't move or attack, with a `2s` post-pop bubble immunity.
* **3.5 Imaginary Magic Specialisation `[ADDITIONAL]`**: Barrier Builder that spawns physical walls `2` cells ahead of the target (`100 HP` / `6s` cooldown / `8s` lifetime at Level 1; `200 HP` / `4s` cooldown / `10s` lifetime at Level 2+), blocking enemies and absorbing incoming attacks.
* **3.6 3-to-1 Super Apprentice Fusion `[ADDITIONAL]`**: Combine 3x Level 3 apprentices of the exact same specialisation branch either on the **Reserve Bench** or the **Battlefield** to merge all 3 units into a Super Apprentice ($6\times$ power output). Super Apprentices cannot fuse again and can be benched/redeployed.
  * **Super Physical (Piercing Rail-Blast):** Fires a beam dealing $6\times$ tower damage, piercing 2 enemies and exploding on the 3rd hit for `50%` beam damage ($3\times$ tower damage) in `aoeRadius`.
  * **Super Mechanic (Gravitational Slam):** AoE slam within `attackRange` dealing tower damage and throwing all hit enemies back `18` tiles ($6\times$ veteran `3`-tile throw) with `1.5x` throw duration.
  * **Super Magic (Stasis Storm):** `6`-tile radius storm dealing tower damage and bubbling all hit enemies for `15s` ($6\times$ veteran `2.5s` freeze).
  * **Super Imaginary (Fortified Wall):** Builds a fortified wall with `1200 HP` ($6\times$ veteran `200 HP`), `4s` cooldown, `10s` lifetime, and 1 active wall limit.
* **3.7 1:1 Counter Weakness Matrix `[ADDITIONAL]`**: 1:1 Weakness Matrix ($2\times$ Multipliers) where Grunt takes $2\times$ damage from Physical, Juggernaut takes $2\times$ throw distance from Mechanic, Sprint takes $2\times$ bubble duration from Magic, and Disrupt takes `20 DPS` wall collision damage from Imaginary.
* **3.8 Area of Effect Splash Combat `[REQUIRED]`**: Level 2 Veterans throw boulders dealing area of effect splash damage (2.0 to 2.5 radius, 50% splash damage).

### 4. Enemy Archetypes & Attack Damage
* **4.1 Grunt Archetype `[REQUIRED]`**: Standard infantry that attacks in groups, dealing 8 base SP attack damage to the fortress.
* **4.2 Sprint Archetype `[REQUIRED]`**: Fast runner that runs quickly across the path toward the fortress, dealing 5 base SP attack damage to the fortress (starts from wave 3).
* **4.3 Disrupt Archetype `[ADDITIONAL]`**: Anti-magic specialist that counters magic energy, dealing 12 base SP attack damage to the fortress.
* **4.4 Juggernaut Archetype `[REQUIRED]`**: Heavily armoured tank with massive health, dealing 25 base SP attack damage to the fortress (starts from wave 6).
* **4.5 Compounding Health Scaling `[REQUIRED]`**: Every enemy gains its flat health increase each scaling wave, then multiplies total health by **1.07x** per scaling wave. Flat growth keeps the opening waves readable; compounding growth lets late waves outpace a fixed tower line.

### 5. SP Economy & Fortress Health Pool
* **5.1 Dual-Function Energy Pool `[APPROVED]`**: Skill Points (SP) are the currency pool, and health of the fortress.
* **5.2 Base SP & Kill SP `[REQUIRED]`**: Starting base health depends on difficulty (150 SP Easy, 100 SP Medium, 60 SP Hard); enemy kills award SP (+SP per kill).
* **5.3 Fortress Attack Deductions `[REQUIRED]`**: When enemies attack the fortress, they deduct SP directly from the pool (Sprint $-5$, Grunt $-8$, Disrupt $-12$, Juggernaut $-25$).
* **5.4 Benched Apprentice Passive Generation `[ADDITIONAL]`**: Each benched unit generates **0.1 SP/s** during an active wave, capped at **0.5 SP/s** for a full five-slot bench. The reserve trickle cannot scale with enemy kills or wave rewards.
* **5.5 Milestone Unlocks & Thresholds `[ADDITIONAL]`**: The fortress SP pool is a progress meter which unlocks milestones at 100 SP (Level 0 Recruit), 250 SP (Level 1 Apprentice), 650 SP (Level 2 Veteran), 1100 SP (Level 3 Master), and 3000 SP (Ultimate Skill).
* **5.6 Milestone Re-Locking & Regression `[ADDITIONAL]`**: If an attack puts your SP pool below an active milestone, that tier in the skill tree locks again until you regain enough SP to reach the milestone threshold.
* **5.7 Tree Token Currency `[ADDITIONAL]`**:
  * **Purpose:** Tree Tokens are used to unlock paths on the skill tree.
  * **Starting Balance and Wave Reward** The game begins with 0 tree tokens. Every wave beaten rewards the player with 1 tree token.
  * **Path Purchases:** The skill tree has 4 different branches for the 4 different tower types. A level 1 upgrade costs 1 tree token. A level 2 upgrade costs 2 tree tokens.
  * **HUD Feedback:** Both the battlefield HUD and skill-tree window show the number of tree tokens that the player has. The paths on the skill tree state how many tree tokens are required to purchase them.

### 6. Game Objectives & Views
* **6.1 Dual-View Gameplay `[ADDITIONAL]`**: The player does not control a character. The gameplay alternates between Battlefield View (watch incoming enemy waves, place apprentices, build barriers, combine units, protect fortress) and Skill Tree View (spend SP to unlock new apprentices; automatically initialized at startup if missing from the scene).
* **6.2 Win Condition `[ADDITIONAL]`**: Purchase the Ultimate Skill (3000 SP) to destroy the Dark Evil Wizard and win the game.
* **6.3 Loss Condition `[REQUIRED]`**: Enemy attacks decrease the SP pool down to 0 SP, which destroys the fortress and ends the game.
* **6.4 Pause and Restart Controls `[REQUIRED]`**: Escape toggles the pause menu, and holding R for 1 second returns to the main menu. Keyboard controls are rebindable from the main menu Settings screen. F toggles 1x and 2x game speed, and the HUD also provides a speed button.
* **6.5 Difficulty & Map Size Selection HUD `[ADDITIONAL]`**: The game starts paused until the player confirms a difficulty (Easy: 150 SP / 0.85x enemy HP and breach damage / 4s wave timer; Medium: 100 SP / 1.0x enemy HP and breach damage / 3s wave timer; Hard: 60 SP / 1.2x enemy HP and breach damage / 2s wave timer) and one of 3 difficulty-specific map size presets (`40x24`/`50x30`/`60x36` on Easy, `45x26`/`50x30`/`55x34` on Medium, `38x22`/`50x30`/`65x40` on Hard), dynamically resizing the grid, clipping dungeon floor/path tiles, and framing the camera.

---

## 1.2 Identifying Core Features

The core features represent the minimal **`[REQUIRED]`** systems targeted to test that the game is playable and fun within the **2 week prototype window**:

### Core Feature Responsibilities

| Core Feature | Lead Member | Targeted Prototype Scope (CW1) |
| :--- | :--- | :--- |
| **1. Placement System `[REQUIRED]`** | **Dennis** | Place Level 0 recruits onto the battlefield for a 20 SP fee, making sure the fixed maximum limit works. |
| **2. Pathing & Navigation `[REQUIRED]`** | **Dennis** | Enemies spawn at the edge of the map and walk along grid paths to the centre fortress. |
| **3. Targeting & Combat `[REQUIRED]`** | **Adam** | Level 0 recruits fight incoming enemies by throwing stones to defend the path and eliminate enemy health bars. |
| **4. Enemy Swarms `[REQUIRED]`** | **Adam** | Grunt infantry attack in groups on the path toward the fortress. |
| **5. Attack & Loss Condition `[REQUIRED]`** | **Adam** | Enemies reaching the fortress deduct SP and die instantly. Reaching 0 SP destroys the fortress (Game Over). |
| **6. SP Economy Pool `[REQUIRED]`** | **Adam** | Fortress SP pool (100 Base), where kills on battlefield award SP and placement/attacks deduct SP. |
| **7. Skill Tree & Troop Upgrades `[REQUIRED]`** | **Adam** | Adds depth and progression. Four different specialisations with upgrades and milestone to unlock to keep the game engaging. |

### Feature Structure & Dependencies
```mermaid
flowchart TD
    PN["1. Pathing & Navigation (Dennis)"] --> ES["6. Enemy Swarms (Adam)"]
    PS["2. Placement System (Dennis)"] --> TC["3. Targeting and Combat (Adam)"]
    ES --> TC
    TC --> EC["4. Economy (Adam)"]
    ES -->|Breach Damage| GF["5. Game Flow Win & Loss (Adam)"]
    GF --> EC
    EC --> ST["7. Skill Tree & Troop Upgrades (Adam)"]
    TC --> ST
```

### 2-Week Feasibility Statement
By focusing on these core features, the prototype includes the essential gameplay systems to prove controls, pathing, combat, economy, and progression within the 2-week CW1 window (~12 hours of development effort per member). All advanced systems from the implementation plan including the capped bench reserve trickle, 3-to-1 Super Fusion ($6\times$ power), and other ways of progression are reserved for the final game (CW2).
