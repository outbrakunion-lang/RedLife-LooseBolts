# RedLife Loose Bolts

Подсветка недокрученных болтов, гаек и винтов под отвёртку для **Red Life**. Крепёж светится жёлтым в радиусе 4 м, в том числе сквозь детали машины. При наведении инструментом остаётся штатная зелёная подсветка. После полной затяжки жёлтая подсветка исчезает.

![Жёлтая подсветка недокрученной гайки на колесе](docs/loose-bolt-highlight.png)

**[Скачать готовый мод 0.3.4](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases/download/v0.3.4/RedLifeBolts-0.3.4.zip)**

**Версия исходников: 0.3.5.** Из жёлтой подсветки исключён регулировочный винт карбюратора (`carbScrew` и `sceneCarbScrew`); остальные крепления не изменены. DLL 0.3.5 пока не собрана и не опубликована. Ссылка выше ведёт на последний готовый релиз 0.3.4, в котором этого исправления ещё нет.

Проверенная среда для релиза 0.3.4: Windows x64, Red Life на Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793.

## Установка

1. Установите [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) в папку с `Red Life.exe`.
2. Скачайте [unity-libs 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) и сохраните ZIP без распаковки как `BepInEx/unity-libs/6000.3.23.zip`.
3. Из скачанного архива подсветки скопируйте `RedLifeBolts.dll` в `BepInEx/plugins/`.
4. Запустите игру. В `BepInEx/LogOutput.log` проверьте `Loading [Red Life Loose Bolts 0.3.4]`.

Подробности: [установка и удаление](docs/INSTALL.md), [состав релиза и проверка](docs/RELEASE.md). [English README](README.en.md).

## Исходники и ограничения

`src/Plugin.cs` — код мода; `src/RedLifeBolts.csproj` — проект .NET 6. Пакеты BepInEx, Unity и игровые DLL в репозиторий и релиз мода не включены. После обновления игры механика крепежа может измениться; Код распространяется по [MIT](LICENSE); [сторонние зависимости](docs/THIRD-PARTY.md) описаны отдельно.
