# RedLife Loose Bolts

Подсветка недокрученных болтов, гаек и винтов под отвёртку для **Red Life**. Крепёж светится жёлтым в радиусе 4 м, в том числе сквозь детали машины. При наведении инструментом остаётся штатная зелёная подсветка. После полной затяжки жёлтая подсветка исчезает.

![Жёлтая подсветка недокрученной гайки на колесе](docs/loose-bolt-highlight.png)

**[Скачать готовый мод 0.3.4](https://github.com/outbrakunion-lang/RedLife-LooseBolts/releases/download/v0.3.4/RedLifeBolts-0.3.4.zip)**

**Версия исходников: 0.3.5.** Из жёлтой подсветки исключён регулировочный винт карбюратора (`carbScrew` и `sceneCarbScrew`); остальные крепления не изменены. DLL 0.3.5 пока не собрана и не опубликована. Ссылка выше ведёт на последний готовый релиз 0.3.4, в котором этого исправления ещё нет.

Проверенная среда для релиза 0.3.4: Windows x64, Red Life на Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793.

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

Подробности: [установка и удаление](docs/INSTALL.md), [состав релиза и проверка](docs/RELEASE.md). [English README](README.en.md).

## Исходники и ограничения

`src/Plugin.cs` — код мода; `src/RedLifeBolts.csproj` — проект .NET 6. Пакеты BepInEx, Unity и игровые DLL в репозиторий и релиз мода не включены. После обновления игры механика крепежа может измениться; Код распространяется по [MIT](LICENSE); [сторонние зависимости](docs/THIRD-PARTY.md) описаны отдельно.
