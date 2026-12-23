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

## Сборка

```powershell
dotnet build -c Release -p:SPTPath="D:\Games\EscapeFromTarkov"
