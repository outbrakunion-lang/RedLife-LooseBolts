# Сборка / Build

Нужен .NET SDK для `net6.0` и установленная игра с BepInEx и сгенерированным каталогом `BepInEx/interop/`.

```powershell
./Build.ps1 -GameRoot 'D:\SteamLibrary\steamapps\common\Red Life'
```

Скрипт создаёт Release DLL, минимальный ZIP и SHA-256 в новой папке `artifacts/<timestamp>/`. Игровые DLL используются только как локальные ссылки и не входят в пакет. Скрипт не устанавливает мод в игру. Можно также задать `REDLIFE_GAME_ROOT`.

**English:** Run `./Build.ps1 -GameRoot '<installed Red Life folder>'`. It compiles against locally generated interop DLLs and creates the mod ZIP without changing the game installation.
