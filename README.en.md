# RedLife Loose Bolts

Highlights loose bolts, nuts, and screws for **Red Life**. Fasteners glow yellow within 4 m, including through car parts. The game's native green hover remains when aiming with a tool; yellow disappears after full tightening.

![Yellow highlight on a loose wheel nut](docs/loose-bolt-highlight.png)

**[Download the ready-to-install mod 0.3.4](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases/download/v0.3.4/RedLifeBolts-0.3.4.zip)**

**Source version: 0.3.5.** The carburetor adjustment screw (`carbScrew` and `sceneCarbScrew`) is excluded from yellow highlighting; other fasteners are unchanged. The 0.3.5 DLL has not yet been built or published. The link above points to the latest packaged release, 0.3.4, which does not include this fix.

Tested environment for release 0.3.4: Windows x64, Red Life on Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793.

## Installation (Windows, step by step)

**You need three separate ZIP downloads.** GitHub's `Code → Download ZIP` button downloads source code only, not the ready-to-install mod.

1. In Steam, open Library → Red Life → gear icon → Manage → Browse local files. This opens the folder containing `Red Life.exe`. Close the game.
2. Download [BepInEx 6 IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip). Open the ZIP and **extract all its contents directly into the folder containing `Red Life.exe`**. Do not leave them inside an extra nested folder. If you already have a compatible BepInEx installation, you do not need to reinstall it.
3. Download [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip). Inside the `BepInEx` folder, create a folder named `unity-libs` if it does not exist. Put the downloaded ZIP inside it **without extracting it**. Its filename must be `6000.3.23.zip`. If it already has that name, do not rename it. Avoid a double extension such as `.zip.zip`.
4. Separately download **[RedLifeBolts-0.3.4.zip — the actual mod](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases/download/v0.3.4/RedLifeBolts-0.3.4.zip)**. Open this ZIP. It contains `RedLifeBolts.dll`. This DLL is not included in BepInEx, the Unity libraries, or the GitHub source-code ZIP.
5. Create the `BepInEx/plugins` folder if it does not exist. Extract `RedLifeBolts.dll` from the mod ZIP into that folder. When upgrading, remove duplicate old copies of this DLL from plugins subfolders.
6. Start the game. The first BepInEx IL2CPP launch may take longer while interop libraries are generated. Open `BepInEx/LogOutput.log` and look for `Loading [Red Life Loose Bolts 0.3.4]` for release 0.3.4. Highlighting activates automatically near loose fasteners.

Your folder should look like this (only relevant files shown):

```text
Red Life/
├── Red Life.exe
├── winhttp.dll
├── doorstop_config.ini
└── BepInEx/
    ├── core/
    ├── unity-libs/
    │   └── 6000.3.23.zip
    └── plugins/
        └── RedLifeBolts.dll
```

If you cannot find the DLL, make sure you downloaded the named mod ZIP from [Releases](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases), not the Source code (zip) archive. If the mod does not load, share `BepInEx/LogOutput.log` and a screenshot of your plugins folder. If there is no log, check the BepInEx installation and make sure there is no extra nested folder. To uninstall, close the game and remove only the mod DLL; do not remove BepInEx or other mods.

See [installation and removal](docs/INSTALL.md) and [release verification](docs/RELEASE.md). Source is in `src/`. The repository and mod release contain no BepInEx, Unity, or game DLLs.

Game updates can change fastener mechanics. Code is [MIT](LICENSE); see [third-party notices](docs/THIRD-PARTY.md).
