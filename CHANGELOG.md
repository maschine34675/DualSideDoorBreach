# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [3.0.0] - 2026-12-31

### Forge version notes

- This version is for SPT 5.0. On SPT 4.1 stay on 2.0.2.
- Breaching through the F menu works as before: both sides, the swing away from you, one-way doors, key rules, wrong-side kicks and keyless attempts.
- New: sprint into a closed door to ram it open. This is the sprint ram known from DoorDash, now part of this mod, because DoorDash has no release for SPT 5.0. It is on by default; you find it under Sprint Ram in the F12 menu. Key-locked doors are only rammed if you turn that on there.
- The old DoorDash setting is removed; all other settings and config keys are unchanged.

### Added

- Sprint ram: sprinting into a closed door rams it open without stopping for a kick. It costs a hit to the left arm (10 on a wooden door, doubled by a metal door and doubled again by a locked one, with the game's chance of a fracture), a jolt, half a second of daze and the stamina of a kick. It makes the same noise call as a kick, so bots should hear it; that is not tested with bots yet.
- A ram opens a door only where a single kick from the same spot is certain to open it: normal doors from both sides, one-way breach doors from their breach side at the angle a kick needs, and from the wrong side only while `WrongSideKicksNeeded` is `1` and `AdjustOpenDirection` is on. Keycard doors, sliding doors, doors moved by a switch and doors the game offers no kick for are never rammed.
- Key-locked doors are rammed only with the new setting `RamKeyLockedDoors`, which is off by default so that a sprint cannot spend a key charge by accident. `RequireMatchingKey` and `ConsumeKeyOnBreach` apply to a ram as they do to a kick. While `AllowBreachWithoutKey` is on, key-locked doors are not rammed, because every kick is a roll then; the exception is `NoKeyBaseChance` at `1`.
- New settings in the section `Sprint Ram`: `SprintRam`, `RamKeyLockedDoors`, `RamDamage`, `RamImpactEffect`, `RamMinSpeed`, `RamReach`.
- In Fika co-op the ram travels as an ordinary door interaction of the ramming player. The rammer's machine decides, the others open the door. Not tested in a co-op raid yet.
- The idea and the feel of the ram come from DoorDash by tarkin (MIT), see `THIRD-PARTY-NOTICES.md`. Doors that fly off their frame are not taken over.

### Changed

- Ported to SPT 5.0 (EFT 1.3.5 on IL2CPP, BepInEx 6, .NET 10). The mod requires SPT 5.0.0 or newer.
- Using up a key charge on a breach follows the game's own rules of this version, including perks that can save the charge; the game's notice for a saved charge is shown.
- A door that can only be breached and is not operatable still gets its action menu. The mod now achieves this without rewriting game code: the door counts as operatable only while the game checks what you are looking at.

### Removed

- The compatibility patches for DoorDash and the `DoorDash` setting in the `Compatibility` section. The sprint ram they served is part of this mod now. The last version that works together with DoorDash is 2.0.2 for SPT 4.1.
- The SPT 4.1 build. The last version for SPT 4.1 is 2.0.2 (tag `v2.0.2`).

### Fixed

- Pending key consumption now requires the same living local player body and raid that earned the kick. Death, body replacement (including Redeploy), raid end and an aborted interaction discard the pending action, even if no further door callback arrives. Delayed callbacks from a retired body cannot replace the successor's pending action. Normal keyed kicks remain unchanged.

### Development

- The build copies the DLL into the game only with `-p:Deploy50=true`; `-p:SkipPackaging=true` skips the release ZIP.

## [2.0.2]

### Forge version notes

- DoorDash 1.2.0 is supported again: you can sprint-ram doors from both sides. If you enabled DoorDash's own "Breach Locked" option, rammed locked doors follow this mod's key rules again.
- Nothing to do on your side. Settings and config files are unchanged.

### Fixed

- The DoorDash compatibility patches now bind to DoorDash 1.2.0, which renamed a parameter of its swing check and made that method static. With DoorDash 1.2.0 installed, the previous version logged an error at startup, sprint rams stayed limited to DoorDash's own one-side rule, and this mod's key rules were not applied to sprint rams on locked doors. Breaching through the F menu was not affected.
- A DoorDash compatibility patch that cannot be applied no longer interrupts this mod's startup or the other compatibility patch. The mod logs a warning naming the installed DoorDash version and file (SPT's patch loader additionally writes its own error line), and removes the rejected patch again so it cannot make another mod's patch of the same method fail.

### Changed

- The startup log now names the DoorDash version, file and method the compatibility patch was applied to. The compatibility patch also accepts the method signature used by DoorDash builds before 1.2.0.

## [2.0.1] - 2026-08-20

### Changed

- Config menu polish: every setting now shows a human-readable display name and a deliberate order in the configuration manager (F12). Keys and sections in the .cfg file are unchanged - existing config files keep working as-is.

### Fixed

- Bots keep vanilla breach behaviour. The always-succeed breach roll now only applies to human breaches; previously AI bots passed every roll too and kicked doors to pieces that they would normally have opened by the handle (including doors the map marks as non-breachable). Solo and Fika alike.
- Key consumption is now bound to the breaching player's own live door interaction, and the pending marker expires after 3 s instead of 10 s. An aborted breach (e.g. dying mid-kick) can no longer consume a key charge when a teammate breaches the same door shortly afterwards.
- The multi-attempt roll no longer runs — and can no longer arm key consumption — when another gate skipped the breach start.

### Documentation

- The Fika co-op parity list now names every setting that feeds the shared outcome calculation (`Enabled`, `AllowNonBreachableDoors`, the Breach Attempts settings, and `RequireMatchingKey` while keyless mode is on) and marks `AdjustOpenDirection`, `ConsumeKeyOnBreach` and `DoorDash` as local-only.

## [2.0.0] - 2026-08-13

### Changed

- Ported to SPT 4.1 (updated game API bindings; the port itself changes no gameplay).
- Public texts updated for the Escape from Tushonka rebrand.

## [1.1.0] - 2026-07-16

### Added

- **Wrong-side resistance** — new `WrongSideKicksNeeded` setting (Breach Attempts, default `1`): breaching a door against its swing direction can take several kicks before it gives in. Failed kicks play the vanilla hit animation, particle effect, and sound; the door stays shut.
- **Force locked doors** — new `AllowBreachWithoutKey` setting (Breach Attempts, default `false`): key-locked doors can be breached without their key. Every failed kick raises the chance of the next one (`NoKeyBaseChance` / `NoKeyChanceIncrease`, defaults `0.2`/`0.2` → guaranteed by the 5th kick). While enabled, keys are never consumed by breaching; use the key to unlock normally instead. Only applies while `RequireMatchingKey` is `true`.
- Both mechanics combine on a key-locked door kicked from the wrong side: the kick-count gate and the chance roll must both pass.
- With all defaults the mod behaves exactly like 1.0.0 — both new mechanics are opt-in.

### Fixed (Fika co-op)

- Key checks and key consumption now only run on the breaching player's own machine. Previously, teammates replaying someone else's breach checked — and consumed — the **spectator's** key.
- Headless hosts no longer reject key-locked breaches performed by clients (the host resolved a null `MainPlayer` and failed the key check, desyncing the door state).
- All breach outcomes are deterministic functions of synced state (door id, breacher profile id, shared attempt counter), so every peer replaying a breach computes the same result. No custom network packets, no Fika assembly reference.

### Notes for Fika raids

- Install the mod on **every machine**, including the headless host.
- The Breach Attempts settings must be **identical on all machines** — they feed the shared outcome calculation.
- DoorDash sprint-ram still requires the matching key on key-locked doors, even in keyless mode, so ramming cannot bypass the attempt mechanic.

## [1.0.0]

### Added

- Initial release.
- **Dual-side breaching** — breach operable doors from the front or back (F-menu and DoorDash sprint-ram).
- **Smart swing direction** (`AdjustOpenDirection`) — doors open away from the breaching player, including doors with inverted `OpenAngle` values (`_Variant` prefabs).
- **One-way breach doors preserved** — non-operatable breach-only doors and doors locked without a key (e.g. Factory `_Variant`) keep their vanilla single-side behaviour.
- **Locked doors with keys** — `RequireMatchingKey` / `ConsumeKeyOnBreach` for doors with a configured `KeyId`.
- **`AllowNonBreachableDoors`** — also breach doors flagged as non-breachable in map data.
- **DoorDash compatibility** — optional patches (swing check, locked-door ram); no fork required.
