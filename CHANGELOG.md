# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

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
