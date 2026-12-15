# RedLife Loose Bolts

Highlights loose bolts, nuts, and screws for **Red Life**. Fasteners glow yellow within 4 m, including through car parts. The game's native green hover remains when aiming with a tool; yellow disappears after full tightening.

![Yellow highlight on a loose wheel nut](docs/loose-bolt-highlight.png)

**[Download the ready-to-install mod 0.3.4](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases/download/v0.3.4/RedLifeBolts-0.3.4.zip)**

**Source version: 0.3.5.** The carburetor adjustment screw (`carbScrew` and `sceneCarbScrew`) is excluded from yellow highlighting; other fasteners are unchanged. The 0.3.5 DLL has not yet been built or published. The link above points to the latest packaged release, 0.3.4, which does not include this fix.

Tested environment for release 0.3.4: Windows x64, Red Life on Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793.

## Install

1. Extract [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) next to `Red Life.exe`.
2. Save [unity-libs 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) without extracting it at `BepInEx/unity-libs/6000.3.23.zip`.
3. From the downloaded bolts archive, copy `RedLifeBolts.dll` to `BepInEx/plugins/`.
4. Launch the game and check `BepInEx/LogOutput.log` for `Loading [Red Life Loose Bolts 0.3.4]`.

See [installation and removal](docs/INSTALL.md) and [release verification](docs/RELEASE.md). Source is in `src/`. The repository and mod release contain no BepInEx, Unity, or game DLLs.

Game updates can change fastener mechanics. Code is [MIT](LICENSE); see [third-party notices](docs/THIRD-PARTY.md).
