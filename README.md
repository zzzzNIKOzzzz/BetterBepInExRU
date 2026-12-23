# BetterBepInExRU

Русская локализация [BetterBepInEx](https://github.com/JoelHauser/BetterBepInEx) для SPT 5.0 (ветка `spt-5.0`, версия 2.0.0). Заменяет стандартное меню настроек F12 (BepInEx Configuration Manager) на улучшенное окно с переводом интерфейса и настроек самого мода.

## Что внутри

- Полный перевод интерфейса: заголовки, кнопки, подсказки, страницы «Изменённые настройки» и «Клавиши», выпадающие списки шрифтов/тем/сортировки.
- Русские названия и описания всех настроек BetterBepInEx (через `ConfigurationManagerAttributes` — ключи в `.cfg` остаются английскими).
- Автоопределение языка игры (SPT → Unity → fallback на English).

## Установка

1. Скачать `BetterBepInExRU.dll` из релиза.
2. Скопировать в `BepInEx\plugins\BetterBepInExRU\`.
3. Запустить игру. Клиентский мод, серверная часть не требуется.

Требуется установленный SPT 5.0 (запущенный хотя бы раз, чтобы BepInEx сгенерировал interop\).

## Благодарности
JoelHauser — оригинальный [BetterBepInEx](https://github.com/JoelHauser/BetterBepInEx).

## Перевод
zzzNIKOzzz.

## Примечание
BetterBepInExRU — отдельный плагин со своим GUID (com.mybutthasarash.BetterBepInExRU) и своим .cfg. Он не заменяет оригинал, а работает как самостоятельный мод. Если нужен оригинал — ставьте его отдельно.

## Сборка

```powershell
dotnet build -c Release -p:SPTPath="D:\Games\EscapeFromTarkov"
```

<img width="2560" height="1440" alt="2026-12-23_02-24-45" src="https://github.com/user-attachments/assets/0af8e36a-9af0-437d-852e-7733b300b670" />
