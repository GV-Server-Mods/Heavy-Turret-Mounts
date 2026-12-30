---
title: Heavy turret mounts
covers:
  - Content/Data/CubeBlocks_HeavyTurretMounts.sbc
  - Content/Models/Cubes/large/*.mwm
  - Content/Data/BlockTags.sbc
  - Content/Data/Localization/*
  - Source/WeaponCoreArmor.cs
---

# Heavy turret mounts

Two large-grid bases for heavy turrets, 3x3x1 and 5x5x1. They read as one family: the same side framing, trough, deck seams and conveyor port. Look frozen by the owner on 2026-12-25; the corner plates changed at the owner's request on 2026-12-29.

![Both mounts](heavy-turret-mounts/both.jpg)
![5x5 underside](heavy-turret-mounts/5x5-underside.jpg)

**Purpose** (owner, 2026-12-25): a reliable mounting surface that a turret doesn't break off easily, and a conveyor link that lasts, so builders need neither weak conveyor blocks nor assemblers under their turrets. Damage before each stops working: conveyor block about 450, assembler about 2,000, 3x3 mount 90,040, 5x5 mount 270,040.

## Sources

In `Source/HeavyTurretMounts/`:
- `heavy-turret-mount-5x5.blend` and `heavy-turret-mount-3x3.blend`: the models as exported.
- `flush_export.py` and `side_line_check.py`: the 5x5's export and its check.

Outside git, in `C:\Users\blayl\source\reference\GVK_Weapons\heavy-turret-mount-5x5\`:
- `export/`: the retired build scripts, plus the check scripts.
- `concept/`: the owner's concept picture for the 5x5 deck.

Export both with `flush_export.py -- --sbc none`, which runs se-dev-blender's `export_scenes.py` and lays the side lines on the metal (a plain export leaves them 6 mm off on the 5x5 and 3 mm on the 3x3). Then run `python side_line_check.py 6.25 <5x5 models>` and `3.75 <3x3 models>`, which fails when a side line floats or sinks. The block definitions are kept by hand.

## Decisions

- **Sides:** braces run at 45 degrees and are 479 mm wide on both sizes. That is 35% wider than Keen's Structural Platform braces, so the mounts look tougher (owner). The 5x5 gets more bays, never stretched ones.
- **Troughs:** 35 mm deep on both sizes, with painted walls and dark floors. The 5x5 adds a second trough round the port, wide enough that a 1x1 block on the port doesn't overhang it.
- **Corners:** the corner plate is Keen's Structural Platform one, line for line (owner, 2026-12-29: "match keen's seam better"). The seam meets the block's edge 0.98 m from the corner, runs straight for 0.35 m, then cuts across at 45 degrees with rounded bends, so four blocks meeting at a corner complete Keen's octagon. Five bolts sit where Keen's do, the seam carries on down the rim's side, and it clears the trough by 88 mm. Top and underside are the same.
- **Rim joint:** the rim meets the dark band in a flush joint under one panel line, dark on the band and paintable on the rim. On the 5x5's top it runs unbroken between the tie-down loops and turns the corners on a mitre (owner, 2026-12-29). The groove 0.36 m from it, top and bottom, closes round each corner with one flat piece across the bevel, as Keen's does. On the 5x5 the lines lie on the metal itself, as on Keen's platform (owner, 2026-12-29: a gap reads as floating); its first distance model has square corners in place of the 10 mm bevel.
- **5x5 top:** 12 tie-down loops on the edge, over the brace joints; yellow corner marks that frame a centred 3x3 turret; two access panels that are seam lines, hinges and a handle. The loops are decoration.
- **5x5 underside:** the same seams, vents and port ring, without loops, yellow marks, access panels, red marks or stencils (owner: "the bottom side will look cleaner"). Its trough gaps stand over the side grooves.
- **No label text:** the owner turned down "TURRET INTERFACE".
- **Health:** the same as the vanilla heavy armor that would fill the space, one block of it swapped for a conveyor (owner, 2026-12-25: "tough as the same volume of heavy armor blocks", "one of them being conveyor"). The parts are exactly those blocks' parts, and `DeformationRatio` is heavy armor's 0.4, so crashes bend it no more than armor. They take full damage.
- **Grinding:** quick, because Kharak's parts order and times took "way too long to grind down to non-functional" (owner, 2026-12-25). Three quarters of the plates go on after the conveyor parts, and the block stops working when they are off, at about a third of its health (owner, 2026-12-25: "its meant to take more hits before it stops working than average blocks"). The game uses one health line for grinding and damage, so those plates guard the conveyor from both. Grind time comes from `BuildTimeSeconds` and `DisassembleRatio`, whatever the health.
- **Damage effects:** smoke and sound when the block stops working, and the explosion when it is destroyed, are the ones on Keen's platform conveyor (owner, 2026-12-25).
- **Ports:** top and bottom only. There will be no version with more ports (owner, 2026-12-25). They are Keen's plain `detector_conveyorline_N` ports, which only pass items. With `detector_conveyor_N`, aiming at one offered an inventory the block doesn't have, and anyone could open the ship's terminal there, since a block with no computer has no owner.
- **Build stages 1 and 2:** they show only the ports the block has (owner, 2026-12-25: "the build stage is misleading"). The frames are Keen's platform connector's; its connector ring on top is now the square conveyor port from the bottom, and its side ports are the plain platform's struts.
- **Sizes:** more are unlikely. The mounts were made for Kharak first (owner, 2026-12-25).
- **G-menu:** the end of Keen's weapons row on the home page (owner, 2026-12-25: "responsibly placed in the G menu and not just dumped at the top"), and the four tabs that list Keen's platform conveyor. Kharak also keeps its mount with the weapons.
- **Keen's platform conveyor is the yardstick** (owner, 2026-12-25: "I want feature parity"), by data files alone: "I want to avoid custom scripts in the mod". `WeaponCoreArmor.cs` is the one exception he kept.
- **Block limit:** both count toward a world's Conveyor Blocks limit. `BlockTags.sbc` names the group with TypeId `Conveyor`, because the game matches it by SubtypeId and Keen's own TypeId would replace Keen's list.
- **Languages:** names and descriptions in every language the game has, in `Content/Data/Localization`. The game reads them through `{LOC:...}`; English is the fallback. AI tools translated them, using Keen's words for turret and conveyor.
- **Progression:** a cargo container unlocks both, as it does Keen's conveyors. Building one unlocks nothing further, unlike Keen's: that needs a script or a copy of Keen's whole group.
- **Assembler:** both are in the Large Blocks tab, so a player can queue a mount's parts at once (owner, 2026-12-25).
- **WeaponCore:** `WeaponCoreArmor.cs` lists both blocks as heavy armor (owner, 2026-12-25). WeaponCore recognises armor by block name, and these names don't match, so a gun's heavy armor bonus or penalty would miss them. It adds no extra resistance. The script holds only the two message fields it needs, not the full CoreParts template.

## Values that matter

| | 3x3x1 | 5x5x1 |
| --- | --- | --- |
| Triangles, near model | 9,214 | 20,964 |
| Triangles, distance models | 5,508 / 3,344 / 1,332 | 9,909 / 4,296 / 3,721 |
| Distance models | 3 on the finished block and on every build stage | the same |
| Conveyor ports | top and bottom centre | top and bottom centre |
| Collision | one box | one box |

| | 3x3x1 | 5x5x1 | Keen's 5x5 platform conveyor |
| --- | --- | --- | --- |
| Health | 133,740 | 397,740 | 52,500 |
| Damage that stops it | 90,040 | 270,040 | 10,030 |
| Basic grinder at 1x, to stop it / to remove it | 27 s / 41 s | 76 s / 113 s | 5 s / 25 s |

## Known limits

- The 5x5's farthest model keeps most of its triangles. Thinning it by script removes the side braces, and merging flat faces saves about 20 triangles.
- The 5x5's distance models have two overlaps of 152 square millimetres each on the top deck, too small to see at their distance.
- The second build stage is an open frame, so you can see through it.
