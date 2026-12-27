# Colosseum
---
## High Concept
### Game Identity
Single - Multi player fighting game about fighting through a Colosseum. 

### Player Experience Goals
High Octane, high APM combat. I want to replicate the feeling of a high sakuga animated fight, 
full of comboing actions together with a wide variety of attacks.

### Design Pillars
1. High Action
2. Wide Variety
3. Intense

### Design Goals
The player plays as an ancient and powerful mage who ends up losing their power and forced to fight against powerful opponents in a Colosseum.
Their core objective is to win battles, earning gold and favor which they can use to buy gear to change their kit, until they can get back their
mage items and regain their magic power.

## Story
An ancient and powerful mage, Artemis, is awoken from her seal. She quickly finds out that those who awoke her seek to subjugate and capture her, and a battle ensues, where she is eventually defeated and captured. She is brought to the Kingdom of Pharin, where she is forced to fight through a grueling colosseum for the entertainment of its citizens. After rising through the ranks, eventually she has to face off against Altair, a person the kingdom modified to try and become a new god.

## Game Mechanics

### Gear
In between battles, the player is able to purchase equipment items. These items are: weapon, helmet, body and accessory. These items not only augment the player's stats, but also control the basic abilities of the player, and if all four equipment are of the same set, that will unlock the ultimate ability. Weapon augments stats like attack range and attack speed, body augments stats like health and defense. 

**Example: Witch Set**

| Slot | Item | Stats | Ability |
| --- | --- | --- | --- |
| Weapon | Wand | +5 damage, +5 attack range | Spell 1: Fireball |
| Body | Cloak | +5 HP | Spell 2: Mana Barrier |
| Helmet | Hat | TBD | Spell 3: Lightning |
| Accessory | Amulet | TBD | Spell 4: Magic Push |
| Full set | | | Ultimate: Magic Missile |

### Gold and Favor
After winning a battle, the player earns gold. The amount is determined by a number of factors. Winning will grant a large bonus, but long combo chains and 'flashy' attacks earn the crowd's favor, which increases the amount of gold earned at the end of a battle. Gold earned through favor will be rewarded regardless of the match's outcome.

### Basic Mechanics
All characters have a basic attack, a grab, a block and a dodge. Basic attacks have a default weight of 0. Grabs stun the target for a small amount of time and keep them in place. The stunned target would then be able to expend some stamina with their basic attack to attempt to free themselves from the grab. Grabs will interrupt blocks. Players can block, which will cost no stamina and have a high weight, but they will be unable to move during the block. If they are attacked while blocking, they will consume a moderate amount of stamina to nullify the attack, but an attack with a high enough weight can break the block and then cause the blocker to lose even more stamina. Dodge costs a large amount of stamina to grant a small time frame of invulnerability and quickly reposition. 

### Attack Weight & Stamina
All attacks will cost stamina to use, and have a weight value. A higher weight value requires more stamina to use. Attacks with a higher weight are able to parry/block attacks of a lower weight if they collide, but doing so costs additional stamina. When someone loses all their stamina, they become exhausted. Their damage is reduced and they can't use any abilities except their basic attack until their stamina is recovered. Stamina is constantly being regenerated at a fixed rate. 

### Combat Rules
Battles are fought in single combat. The player/player 1's health bar is displayed on the left, with the enemy/player 2's health bar on the right. In single player, combat is one round, while in multiplayer, combat is best 2 out of 3. In between rounds, players will be able to switch gear or characters.

### Multiplayer Combat
Before each match, the player is able to select any piece of gear they have unlocked in the single player mode. They can also play as any character they have overcome in the single player story mode, though those characters will not be able to select and change their gear. 

### Controls
2D side view, playable with keyboard and mouse or a controller. Controller buttons use Xbox names, with PlayStation in brackets.

#### Movement
| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Move left / right | `A` / `D` | Left stick or D-pad |
| Aim up / down | `W` / `S` | Left stick or D-pad |
| Jump, press again in the air to double jump | `Space` | `A` (Cross) |
| Fast fall (in the air) | Double-tap `S` | Double-tap down |
| Dodge | `Left Shift` | `RT` (R2) |

#### Combat
| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Basic attack, repeat to combo | `LMB` | `X` (Square) |
| Launcher | `W` + `LMB` | Up + `X` (Square) |
| Low attack, or down-slam in the air | `S` + `LMB` | Down + `X` (Square) |
| Block, time it well to parry | Hold `RMB` | Hold `LT` (L2) |
| Grab, interrupts blocks | `LMB` while holding `RMB` | `X` (Square) while holding `LT` (L2) |
| Spell 1 | `Q` | `Y` (Triangle) |
| Spell 2 | `E` | `B` (Circle) |
| Spell 3 | `R` | `LB` (L1) |
| Spell 4 | `F` | `RB` (R1) |
| Ultimate | `T` | Click right stick (R3) |

Dodges can cancel attacks to keep combos flowing.

#### Outside of combat
| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Interact / advance dialogue | `E` | `Y` (Triangle) |
