<p align="center"><img src="Telegram/Assets/MaterialGram.png" width="112" alt="MaterialGram"></p>

# MaterialGram

Неофициальный клиент Telegram для Windows x64 в стиле Material Design 3.
Основан на [Unigram](https://github.com/TelegramMessenger/Unigram/tree/89e59151c249b160d495b2c07eabbf183c20960d).
Лицензия GPL-3.0. Изменения включают собственный запуск, изоляцию профиля, оформление входа, навигации и переписки.

## Запуск

1. В [Actions](https://github.com/xenone-beta/MaterialGram/actions/workflows/windows.yml) откройте успешную сборку и скачайте MaterialGram-Windows-x64. Распакуйте архив полностью.
2. Запустите MaterialGram.exe. Ключи приложения выдаёт [my.telegram.org/apps](https://my.telegram.org/apps). Введите их в окне запуска. Не отправляйте ключи в GitHub.
3. Войдите через QR-код или телефон. Если нужно сменить ключи, удерживайте Shift при запуске или передайте --setup.

При включённом запоминании ключи защищены Windows DPAPI и сохраняются в %LOCALAPPDATA%\MaterialGram.Windows\api.bin.
Отключение запоминания при повторной настройке удаляет сохранённые ключи. Для завершения сеанса выйдите из аккаунта через настройки клиента.

## Сборка WinUI

Требования к инструментам указаны в [инструкции](Documentation/Build-instructions.md). Для этой версии WinUI файл Constants.Secret.cs не нужен.
В полной копии репозитория запустите в PowerShell команды ниже. Сборка длительная, нужен свободный диск для зависимостей.

```powershell
.\Bootstrap.ps1 -Arch x64 -Target windows
.\Build.WinUI.ps1 -Platform x64 -Configuration Release -Unpackaged
```

Две темы в корне можно открыть в совместимой версии Unigram. Они меняют цвета, остальная часть интерфейса реализована в исходниках.

## Интерфейс

Кнопка создания диалога находится над нижней навигацией. При выборе нескольких чатов она скрывается. Выбранный раздел отмечен капсулой под значком, а текущий диалог выделен цветом. Палитры светлой, тёмной и контрастной тем находятся в Telegram/App.xaml.

### Движение

Переходы между чатами, появление настроек, отклик кнопки создания диалога и анимация окон учитывают настройки анимации Windows и режим энергосбережения клиента. Их можно отключить в настройках энергосбережения.

## Авторы и лицензия

В основе проекта лежит код Unigram, © Fela Ameghino и участники проекта. Сведения об исходной версии доступны [в репозитории TelegramMessenger](https://github.com/TelegramMessenger/Unigram). MaterialGram распространяется на условиях [GPL-3.0](LICENSE).
