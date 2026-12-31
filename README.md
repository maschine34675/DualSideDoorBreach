# maschine-DualSideDoorBreach

Tushonka doors have opinions. Hinge side only. Swing into your face. Locked for no reason. This mod disagrees.

Breach doors from **either side** and have them swing **away from you** instead of into your face or through the wall, using the normal F-menu breach action. Or skip the menu: **sprint into a door** and ram it open.

Vanilla only lets you breach from the hinge side and always kicks the door open in a fixed direction. This mod removes that restriction for normal doors while keeping vanilla behaviour for special one-way breach doors.

---

## Features

- **Dual-side breaching** — breach operable doors from the front or back
- **Smart swing direction** — doors swing away from you, including doors with inverted `OpenAngle` values (common on `_Variant` prefabs). One-way breach doors keep the game's swing
- **One-way breach doors preserved** — factory-style doors that are locked without a key, or non-operatable breach-only doors, still only work from the correct side
- **Sprint ram** — sprint into a closed door and it bursts open without you stopping for a kick, at the price of a hit to your left arm, a jolt and a short daze. It only works where a single kick from the same spot is certain to open the door, and key-locked doors are not rammed by default (see [Sprint ram](#sprint-ram))
- **Locked doors with keys** — optionally require the matching key in your inventory to breach locked doors, and optionally consume a key charge on breach
- **Wrong-side resistance** *(optional)* — kicking a door against its swing direction can take several kicks before it gives in
- **Force locked doors** *(optional)* — breach key-locked doors without the key; every failed kick raises the chance that the next one succeeds
- **Built for Fika** — breach outcomes are designed to be the same on every machine. Not tested in a co-op raid on SPT 5.0 yet (see [Fika co-op](#fika-co-op))
- **Lightweight** — no map-wide scanning; the mod only looks at the door in front of you

---

## Requirements and compatibility

- SPT: 5.0.x. Tested on SPT 5.0.1. This version does not run on older ones: for SPT 4.1 use version 2.0.2, for SPT 4.0 version 1.1.0.
- Components: client only; nothing to install on the server.
- Dependencies: none.
- DoorDash: not needed and not supported. Its sprint ram is built into this mod now (see [Credits](#credits)); doors that fly off their frame are not part of it. There is no DoorDash release for SPT 5.0.
- Fika: built for it, see [Fika co-op](#fika-co-op). Not tested in a co-op raid on SPT 5.0 yet.

---

## Installation

1. Extract the release ZIP into your SPT installation directory.
2. Verify that `BepInEx/plugins/maschine-DualSideDoorBreach.dll` exists.
3. Start the game once to generate the config file.
4. Adjust settings in `BepInEx/config/com.maschine.DualSideDoorBreach.cfg` if needed, or in the in-game configuration manager (F12).

## Updating

Overwrite the existing `BepInEx/plugins/maschine-DualSideDoorBreach.dll`. A config file from an older version keeps working; its `DoorDash` entry in the `Compatibility` section is no longer used.

---

## Configuration

| Setting | Section | Default | Description |
|---------|---------|---------|-------------|
| `Enabled` | General | `true` | Master toggle for dual-side breaching |
| `AdjustOpenDirection` | General | `true` | Swing the door away from the breaching player |
| `AllowNonBreachableDoors` | General | `true` | Also allow breaching doors flagged as non-breachable in map data |
| `RequireMatchingKey` | Locked Doors | `true` | Key-locked doors need the matching key in your inventory to breach, unless `AllowBreachWithoutKey` is on |
| `ConsumeKeyOnBreach` | Locked Doors | `true` | Use one charge of the matching key when breaching a locked door (only while `RequireMatchingKey` is on and `AllowBreachWithoutKey` is off) |
| `WrongSideKicksNeeded` | Breach Attempts | `1` | Kicks needed to breach a door from the wrong side (against its swing direction); `1` = single kick as before |
| `AllowBreachWithoutKey` | Breach Attempts | `false` | Breach key-locked doors without the key, with a rising chance per failed kick |
| `NoKeyBaseChance` | Breach Attempts | `0.2` | Chance for the first keyless kick on a key-locked door |
| `NoKeyChanceIncrease` | Breach Attempts | `0.2` | Added chance per failed keyless kick |
| `SprintRam` | Sprint Ram | `true` | Sprint into a closed door to ram it open |
| `RamKeyLockedDoors` | Sprint Ram | `false` | Also ram key-locked doors; the Locked Doors settings apply |
| `RamDamage` | Sprint Ram | `10` | Damage to your left arm per ram on a wooden door; a metal door doubles it, a locked door doubles it again; `0` = no damage |
| `RamImpactEffect` | Sprint Ram | `true` | Jolt of the view and the hands on impact, and half a second of daze |
| `RamMinSpeed` | Sprint Ram | `4.5` | Speed in m/s you need for a ram |
| `RamReach` | Sprint Ram | `0.7` | Distance in metres ahead of you at which a door is rammed |

**Notes:**

- The table shows the keys as they appear in the `.cfg` file; the in-game configuration manager (F12) shows friendlier display names for the same settings.
- `Enabled` must be `true` for any of the mod's behaviour to apply. Turning it off works at once; if the game was started with it off, turning it on needs a restart.
- `AdjustOpenDirection` controls swing correction; turn it off if you only want dual-side breaching without direction changes.
- Locked doors **without** a `KeyId` (breach-only doors) are not treated as key-locked doors.
- With default values a single kick is enough, as before — both attempt mechanics are opt-in.
- `AllowBreachWithoutKey` only applies while `RequireMatchingKey` is `true`. While it is enabled, every kick on a key-locked door is a chance roll, even if you carry the key, and keys are **never consumed** by breaching. To open such a door for sure, unlock it with the key.
- With the default chances a keyless breach is guaranteed by the 5th kick (0.2 → 0.4 → 0.6 → 0.8 → 1.0).
- `ConsumeKeyOnBreach` follows the game's own rules for using a key, including perks that can save a charge.
- Failed kicks play the vanilla hit animation, particle effect, and sound; the door simply stays shut.
- Bots are meant to be unaffected: the mod keeps the game's kick outcome and swing direction for them. Not tested with bots on SPT 5.0 yet.

---

## Sprint ram

Sprint at a closed door and keep going. The door is kicked in the moment you reach it and you run straight through.

A ram never is the easier way in. It opens a door only where a single kick from the same spot would be certain to open it:

- Normal doors that are shut: from both sides.
- One-way breach doors: only from their breach side and at the angle the game asks of a kick, so not when you brush past the leaf at a slant.
- From the wrong side (against the swing direction) not while `WrongSideKicksNeeded` is above `1` or `AdjustOpenDirection` is off. Kick those.
- Key-locked doors: only with `RamKeyLockedDoors` turned on. With `RequireMatchingKey` you need the key in your inventory, and `ConsumeKeyOnBreach` uses up one charge per ram, as it does per kick. The setting is off by default so that a sprint down a corridor cannot spend a key charge by accident.
- Key-locked doors while `AllowBreachWithoutKey` is on: not rammed. Every kick is a roll then, with or without the key, and a ram does not roll. The one exception is `NoKeyBaseChance` at `1`, where a kick cannot fail.
- Keycard doors, sliding doors, doors moved by a switch and doors the game offers no kick for are never rammed.

What a ram costs you: `RamDamage` to the left arm (`10` on a wooden door, `20` on a metal one, double again if the door was locked) with the game's usual chance of a fracture, a jolt, half a second of daze, and the stamina of a kick. It makes the same noise call as a kick, so bots should hear it. That is not tested with bots yet.

You have to be sprinting and moving at `RamMinSpeed` or faster. An unladen PMC sprints at a little over 5 m/s. If a heavy loadout keeps you below the default of `4.5`, lower the value.

---

## Fika co-op

Fika replays every breach on every peer and recomputes the outcome locally. This mod is built for that model:

- All breach decisions (wrong-side kick counts, keyless chances) are **deterministic functions of synced state** — every peer computes the same result for the same kick, with no extra network packets.
- Key checks and key consumption only run on the breaching player's own machine; teammates and the headless host never touch their own inventory when replaying someone else's breach.

Requirements for co-op raids:

1. Install the mod on **every machine**, including the headless host (add it to the `required` list in `fika.jsonc` — peers without the mod compute vanilla outcomes and desync).
2. Every setting that feeds the shared outcome must be **identical on all machines**: `Enabled`, `AllowNonBreachableDoors`, the Breach Attempts settings — and `RequireMatchingKey` while `AllowBreachWithoutKey` is enabled. Keep `AdjustOpenDirection` identical too: it does not decide whether a door opens, but with different values a breached door ends up open to different sides for different players. `ConsumeKeyOnBreach` is local-only and may differ.

The sprint ram is sent to the other machines as an ordinary door interaction of the ramming player, which Fika passes on by itself. The rammer's machine alone decides whether the door gives way; every other machine opens it without asking. So the ram settings (`SprintRam`, `RamKeyLockedDoors`, speed, reach, damage) are each player's own and need not match. The side the door swings to is worked out on every machine that runs the mod, from where the rammer stands. Arm damage, jolt, daze and the key charge only happen on the rammer's machine. If two players ram the same door from opposite sides in the same instant, it can stand open to different sides on their machines until somebody closes it. Not tested in a co-op raid yet.

Known limitation: a player reconnecting mid-raid starts with fresh attempt counters, so a door that was mid-sequence may need a different number of kicks on their client until it is breached once.

---

## Performance

Negligible impact. The breach logic only runs when you interact with or breach a door. Each frame the mod does one constant-time check of the object you are looking at, and nothing scans the map. The sprint ram adds one check per frame of whether you are sprinting; only while you sprint fast enough does it look for a door within `RamReach` (0.7 m by default) ahead of you.

---

## Credits

The sprint ram takes its idea and its feel from [DoorDash](https://github.com/bmpq/spt-doordash) by tarkin (MIT). See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
