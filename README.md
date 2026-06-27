# etheidus-reborn

An ambitious solo space-combat RPG, built in Unity across 2016–2017. You fly a
ship assembled from modular subsystems — hull, power plant, shields, and
hardpoint-mounted turrets — fighting in a universe of factions, loot, and
salvage. This was the long-running prototype whose ship-systems work eventually
became **SpaceSimVR** (the final commit here literally migrates the project over).

## How it works

- **Ships as modular systems.** A `SystemsManager` (behind an `ISystemsManager`
  interface) coordinates a ship's subsystems — `Hull`, `PowerPlant`,
  `ShieldGenerator`, `Scanner` — each a `SubSystem` with its own behaviour and
  power draw.
- **Turrets, obsessively iterated.** The heart of the project is the turret
  stack — targeting, rotation, barrel raycasting, projectiles, and random ray
  spread — mounted on **hardpoints**. It went through several rounds of
  refactoring (Turret → TurretSystemManager → TurretManager) chasing smooth,
  reliable aiming.
- **Items, weapons, and cargo.** An item **database** with weapons, containers,
  signatures, and a cargo hold backs the inventory; a code-generation utility
  (`PropertyGenerator`) helped scaffold item properties.
- **A universe to fight in.** A **faction system** (`FactionManager`), plus
  object pooling, GUI work, and a pile of procedural/utility helpers (sphere &
  circle generators, 3D matrix spawner, cubemap baker, quaternion/rotation math,
  enum-flag helpers).

## Project layout

```
Assets/
  Scripts/
    Turret/        # targeting, rotation, barrel raycast, projectiles
    Hardpoint/     # turret/weapon mount points
    Items/         # Item, ItemDatabase, Weapon, Container, Signature, CargoHold
    FactionManager/        # factions
    PoolingSystem/         # object pooling
    Enums/ Interfaces/     # shared types & contracts (ISystemsManager, …)
    Utility/       # generators, math helpers, PropertyGenerator (C++ codegen)
    Hull / PowerPlant / ShieldGenerator / Scanner / SystemsManager
  Resources/ , Scenes/ , Forge3D/ , Standard Assets/   # art, FX, scenes
ProjectSettings/   # Unity 5.5 project
```

## Running it

Open the folder with **Unity 5.5** (`ProjectSettings/ProjectVersion.txt` pins
`5.5.0b6`). It's a prototype/work-in-progress from 2016–2017, so expect rough
edges — the value is the ship-systems and turret code that grew into SpaceSimVR.

## History note

The repository was slimmed during renewal: ~100 MB of superseded oversized
texture/asset versions (kept only the live ones), editor backup files (`*.cs~`),
and a code-gen scratch file were removed from history; the commit messages were
rewritten and the author identity normalized. All of the actual project content
at the tip is intact.

## License

Copyright © 2016–2026 Rares-Sebastian Popa.

Licensed under the [PolyForm Strict License 1.0.0](LICENSE.md) — you may read and
run the software for noncommercial purposes, but may not distribute it or
distribute modified versions. See [LICENSE.md](LICENSE.md) for the full terms.
