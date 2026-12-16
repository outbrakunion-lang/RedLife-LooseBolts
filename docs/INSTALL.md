# Установка / Installation

## Установка (Windows, пошагово)

**Нужны три отдельных ZIP-архива.** Кнопка GitHub `Code → Download ZIP` скачивает только исходники, а не готовый мод.

1. В Steam: Библиотека → Red Life → шестерёнка → Управление → Просмотреть локальные файлы. Откроется папка с `Red Life.exe`. Закройте игру.
2. Скачайте [BepInEx 6 IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip). Откройте ZIP и извлеките **всё его содержимое непосредственно в папку с `Red Life.exe`**, а не в отдельную вложенную папку. Если BepInEx уже установлен и совместим, повторно устанавливать его не нужно.
3. Скачайте [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip). Создайте папку `unity-libs` внутри `BepInEx`, если её нет. Переместите туда скачанный ZIP **без распаковки**. Имя должно быть `6000.3.23.zip`; если оно уже такое, переименовывать ничего не нужно. Проверьте, что нет двойного расширения `.zip.zip`.
4. Скачайте **отдельный [архив готового мода RedLifeBolts-0.3.4.zip](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases/download/v0.3.4/RedLifeBolts-0.3.4.zip)**. Откройте его: внутри находится `RedLifeBolts.dll`. Эта DLL не входит в BepInEx, Unity libraries или исходники GitHub.
5. Создайте папку `BepInEx/plugins`, если её нет. Извлеките туда `RedLifeBolts.dll` из архива мода. При обновлении удалите старые дубли этой DLL из подпапок plugins.
6. Запустите игру. Первый запуск BepInEx IL2CPP может занять больше времени из-за генерации interop-библиотек. Проверьте файл `BepInEx/LogOutput.log`: для релиза 0.3.4 должна появиться строка `Loading [Red Life Loose Bolts 0.3.4]`. Подсветка включается автоматически рядом с недокрученным крепежом.

Итоговая структура (показаны только важные файлы):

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

Если DLL не найдена, убедитесь, что скачали ZIP именно из [Releases](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases), а не Source code (zip). Если мод не загрузился, пришлите `BepInEx/LogOutput.log` и скриншот папки `plugins`. Если журнала нет, сначала проверьте установку BepInEx и отсутствие лишней вложенной папки. Для удаления мода достаточно удалить его DLL при закрытой игре; остальные моды и BepInEx удалять не нужно.

---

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

Перед обновлением сохраните резервную копию прежней DLL вне папки plugins. / Before upgrading, back up the old DLL outside the plugins folder.
