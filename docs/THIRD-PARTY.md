# Сторонние компоненты / Third-party components

В GitHub-репозиторий и архив подсветки **не включены** BepInEx, Unity-библиотеки, interop DLL или DLL самой игры.

- [BepInEx 6 Unity IL2CPP win-x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) — LGPL-2.1, [исходники и лицензия](https://github.com/BepInEx/BepInEx). Локальный пакет зависимостей использует официальный архив без изменений, кроме добавления unity-libs в ожидаемый каталог.
- [Unity managed libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) — получены с сервера `unity.bepinex.dev`, который документирует их как библиотеки для моддинга. Их публикацию в собственном GitHub-репозитории не следует считать автоматически разрешённой; см. [условия Unity](https://unity.com/legal/editor-terms-of-service/software).
- `BepInEx/interop/Assembly-CSharp.dll`, `QuickOutline.Runtime.dll` и другие interop-сборки BepInEx генерирует локально из установленной пользователем игры. Они не входят в опубликованные пакеты.

The separate dependency bundle is for local installation. For a public repository, link to upstream downloads and their terms instead of committing third-party binaries.
