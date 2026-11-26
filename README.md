# AbductAndPacify — ARCHIVE, as found

**Status: archived exactly as recovered. Not converted to a modern Unity.**

## Provenance

Recovered from Adam Bailey's Box account (`Unity Projects/AbductandPacify`)
on 2026-11-26 and uploaded file-for-file. Every file's SHA was verified
against the downloaded copy after the push. The first commit in this repo
is the project exactly as it sat in Box; this README arrived in a later
commit and is one of only two files here that aren't original (the other
is `.gitignore`).

## Dating

Unity 4.x era, by the project's own evidence: UnityScript (`.js`) files —
discontinued in 2018 — Visual Studio 2008-format solution files, and no
`ProjectVersion.txt`, which this era of Unity didn't write. Three zip
archives inside Assets carry 2014 in their filenames (`Attachments_2014*`),
which fits the same period.

## What it is

A side-view alien invasion game, and the most fully realized design of
the seven projects recovered today. You fly the UFO:

- `UFOMove.cs` — the player: the saucer rides the Horizontal axis at a
  set altitude, camera following, over a scrolling battlefield.
- `AddUnits.cs` — an on-screen shop: spend score to deploy alien
  soldiers, tanks, and fliers beneath the saucer. `BombSpawnPoint.cs`
  handles the bombing.
- Earth fights back with state-machine enemies: `TerranSoldier.cs`
  cycles move → wait → shoot → wait; jets spawn and strafe
  (`Jet.cs`, `Spawner.cs`); helicopters carry their own weapon script.
- `PanicPerson.cs` — the civilians: each picks a direction and runs
  for a random panic duration.
- A shared damage layer (`TakeDamage`, `DoDamage`, `CauseExplosion`)
  ties it together, with two third-party packs aboard: the Detonator
  explosion framework and a SimpleParticlePack.

Abduct from above, pacify what resists — the title is the design doc.

494 files, ~114 MB — the largest of the set.

## What was left behind

Regenerable bulk was not archived: `Library/`, `obj/`, `Temp/`, and a
duplicate `Temp (nomadthegrey@yahoo.com)` folder Box Sync had made.
The `.csproj` and `.sln` files ARE committed, deliberately — they're
part of the as-found state. The three `Attachments_2014*.zip` files
inside Assets ARE archived: they were part of the project folder as found.

## Conversion

Not attempted. Opening this in a modern Unity would auto-upgrade the
project format, but the UnityScript files would need rewriting in C#
by hand. That is a separate project, for another day.
