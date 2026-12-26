# Heavy Turret Mounts

Two armored bases for large-grid turrets, 3x3 and 5x5, each one block high, with a large conveyor port on the top and one on the bottom. A turret with a port in the middle of its base connects straight to the mount. Get it on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3863387352).

| Block | Health | Steel plates | Weld time (basic welder) |
| --- | --- | --- | --- |
| Heavy Turret Mount 3x3 | 133,740 | 1,200 | 54 s |
| Heavy Turret Mount 5x5 | 397,740 | 3,600 | 150 s |

Both sizes share one icon in the G-menu, at the end of the weapons row; scroll on it to change size.

## Philosophy

- **A mount you can rely on.** A turret on a plain conveyor block starves or breaks off after about 450 damage, so builders use assemblers as mounts. These replace both.
- **Tough as armor.** A mount has the parts and health of the vanilla heavy armor that would fill its space, with one block swapped for a conveyor. It stops passing items once it loses about two thirds of its health.
- **Vanilla parts.** Any world already has the components, and the models use the game's own textures, so paint and skins work.
- **Nothing replaced.** The mod adds two blocks and changes none.
- **At home beside Keen's.** The mounts match Keen's platform conveyor in damage effects, menu tabs, progression, block limits and languages.

## For server owners

The mod needs no other mod. With WeaponCore loaded, one small script tells it to treat the mounts as heavy armor; without WeaponCore the script does nothing. The block IDs are fixed (`Conveyor/GVK_HeavyTurretMount_3x3x1` and `Conveyor/GVK_HeavyTurretMount_5x5x1`), so ships and blueprints survive updates. Both blocks count toward a world's Conveyor Blocks limit. To change cost, health or other values, use [ModAdjusterV2](https://steamcommunity.com/sharedfiles/filedetails/?id=3017795356).

## Reuploads

Please don't reupload this mod, whole or in part. If you think you have a strong reason to, ask me first; you need my permission.

## Folder map

- `Content/`: the block definitions, translations, models and icons.
- `Source/WeaponCoreArmor.cs`: tells WeaponCore the mounts are heavy armor.
- `Docs/`: the design doc, and the Workshop description and pictures.
- `tests/`: the setk engine tests, and a check of the translated names.

## Design docs

- [Heavy turret mounts](Docs/design/heavy-turret-mounts.md)

## About AI tools

The design is mine: I set the look, picked and reworked the details, and decided the balance. AI tools helped me carry it out: modeling in Blender, writing the data files and the script, translating the block names, and testing. There are no AI-generated images or textures in the mod. It uses the game's own textures, and the pictures are in-game screenshots.

## Credits

- Models and icons: Mike Dude, for the GV: Deserts of Kharak server.
- The side framing and conveyor ports are cut from Keen Software House's Structural Platform blocks.
