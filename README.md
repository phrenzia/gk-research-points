# GK Research Points (Graveyard Keeper mod)

A BepInEx 5 plugin that gives you unlimited research (tech) points.

- **Red and green** points are kept topped up at 999 from the start.
- **Blue** points stay normal until you earn your first blue point the usual way. From then on they're unlimited too. The unlock is remembered in your save.

Whenever you spend points, they refill within a moment.

## Settings

`BepInEx\config\gkresearchpoints.points.cfg`

| Setting | Default | |
|---|---|---|
| Points.KeepAt | 999 | Points refill to this amount |
| Points.Red | true | Unlimited red |
| Points.Green | true | Unlimited green |
| Points.Blue | true | Unlimited blue, after your first blue point |

## Install

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64) into the Graveyard Keeper folder and run the game once.
2. Build with `dotnet build -c Release` (set `GameDir` if your game isn't in the default Steam folder). The build copies `GKResearchPoints.dll` into `BepInEx\plugins\GKResearchPoints`.
