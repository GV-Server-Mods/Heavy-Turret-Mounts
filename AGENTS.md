# Heavy Turret Mounts

Public mod with the 3x3x1 and 5x5x1 heavy turret mounts. It has no dependencies. Its one script, `Source/WeaponCoreArmor.cs`, tells WeaponCore the mounts are heavy armor and does nothing without WeaponCore.

## Agent skills

### Required skills

Load skills with the Skill tool before you read or edit what they cover, in every task, follow-ups included.

Baseline, loaded first for any task here (skip it for typos, README, CI or git housekeeping):
- `se-dev-kharak`: GVK server context, naming and the owner's workflow.

Triggers, loaded only when your task hits them:
- When you read or edit `WeaponCoreArmor.cs`, load `se-dev-mod` and `se-dev-weaponcore`.
- When you work on models or block icons, load `se-dev-blender`.
- When you write player-facing text (README, Workshop description, block descriptions), load `elements-of-style`.
- When you edit AGENTS.md or CLAUDE.md, load `writing-for-agents`.

### Issue tracker

Issues live on the hub tracker, GV-Server-Mods/GVK-Settings (`gh issue ... -R GV-Server-Mods/GVK-Settings`).

## Shared ids with GVK_Weapons

GVK_Weapons, Kharak's weapons mod, also has `GVK_HeavyTurretMount_3x3x1`. The ids match on purpose, so blueprints move between Kharak and public worlds; a world loads one mod or the other.

- **Values differ:** Kharak's block takes half damage (`GeneralDamageMultiplier` 0.5). The public blocks take full damage. Their parts are vanilla heavy armor for every cell but one, plus one vanilla conveyor; their build and grind times are short on purpose (owner, 2026-12-25). Keep these out of GVK_Weapons.
- **Parts are vanilla:** Kharak adds its own parts through ModAdjuster.

## No more scripts

The owner wants this mod to run on data files (owner, 2026-12-25). `WeaponCoreArmor.cs` stays; don't add others.

## Models

The look is frozen (owner, 2026-12-25): ask before changing a shape. Edit the `.blend` files named in `Docs/design/heavy-turret-mounts.md` by hand or with a script; the builders that made them are retired.

## Tests

`setk test` builds the mod, lints it and runs `tests/live/scenarios`: both blocks load, weld through their stages, pass items between the top and bottom ports only, connect to every vanilla 3x3 turret, stop working at the intended damage, sit in the right G-menu slot, tabs and assembler list, and count toward the conveyor block limit. It also runs `tests/Test-Names.ps1`, which reads the names in every language with the game's own code. After adding or renaming a text key, update every `.resx` in `Content/Data/Localization`. `tests/weaponcore/setk.ini` loads the mod with WeaponCore and shoots both mounts to check they take heavy armor damage; run it after changing `WeaponCoreArmor.cs`.

## Design and reference files

One design doc per item in `Docs/design/`, rewritten as the item changes, with 1 to 3 hero shots. Commit each model's finished `.blend` in `Source/HeavyTurretMounts/` in the same pull request as the model (owner, 2026-12-26); this repo is public, so check it for packed images first. Other work files and review renders stay outside git. Full rule: `~/.agents/owner-rules/design-files.md`.
