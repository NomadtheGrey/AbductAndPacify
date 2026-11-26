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

## What it appears to be

The most developed project of the seven recovered today: an alien
abduction game. Asset folders for an `Alien`, an `AlienSoldier`, an
`AATruck` and backgrounds; 37 C# scripts; five scenes. Whatever
"pacify" meant in the design, this one got furthest toward being a
real game.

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
