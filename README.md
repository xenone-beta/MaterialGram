# Material Gram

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

## Оригинальный проект Unigram

<p align="center">
<a href="https://apps.microsoft.com/detail/9n97zckpd60q">
<img src="/Telegram/Assets/Logos/StoreLogo.scale-200.png" width="96" height="96" alt="Unigram logo">
</a>
</p>

<h1 align="center">Unigram</h1>

<p align="center">
  <b>Telegram, built for Windows.</b>
  <br>
  Native, fast, and designed to feel right at home on Windows 10 and 11.
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9n97zckpd60q">
    <img src="https://get.microsoft.com/images/en-us%20dark.svg" width="200" alt="Get it from Microsoft">
  </a>
</p>

<p align="center">
  <a href="https://github.com/TelegramMessenger/Unigram/releases"><img src="https://img.shields.io/github/v/release/TelegramMessenger/Unigram?label=release&color=2AABEE" alt="Latest release"></a>
  <a href="https://t.me/unigram"><img src="https://img.shields.io/badge/news-t.me%2Funigram-2AABEE?logo=telegram" alt="Unigram News"></a>
  <a href="https://translations.telegram.org/en/Unigram"><img src="https://img.shields.io/badge/languages-30%2B-2AABEE" alt="30+ languages"></a>
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="/Screenshots/Screen.dark.png">
    <img src="/Screenshots/Screen.light.png" alt="Unigram showing the chat list and a group chat">
  </picture>
</p>

## Why Unigram

Unigram brings Telegram to Windows with a native experience, without compromising on the features you already know and use.

- 🪟 **Made for Windows.** A familiar Fluent design, light and dark themes that follow your system, native notifications, and seamless sharing with other apps.
- ⚡ **Native performance.** Built specifically for Windows, not wrapped in a web browser. Fast, responsive, and right at home on your desktop.
- 💬 **Everything you expect from Telegram.** Chats, channels, stories, folders, secret chats, polls, stickers, and much more.
- 📞 **Stay connected.** Make voice and video calls, join group video chats, and watch live streams.
- 👥 **All your accounts in one place.** Add multiple Telegram accounts and switch between them whenever you need.
- ⌨️ **Work faster with your keyboard.** A wide range of keyboard shortcuts makes navigating Unigram a breeze. [See the full list](Documentation/Shortcuts.md).
- 🌍 **Your language, your way.** Available in over 30 languages, with support for all language packs on the Telegram translations platform.
- 🔒 **Your privacy matters.** Unigram doesn't collect any user data. Telegram's [Privacy Policy](https://telegram.org/privacy) applies.

## Stay in the loop

Follow Unigram's development and join the community:

- [Unigram News](https://t.me/unigram) — Release announcements, updates, and changelogs. You can also find every release on [GitHub](https://github.com/TelegramMessenger/Unigram/releases).
- [Unigram Insiders](https://t.me/unigraminsiders) — Join the conversation with the developers and other Unigram users.

## Help with translations

Unigram is available in over 30 languages, and there's always room for improvement. Help refine an existing translation or bring Unigram to a new language through the [Telegram translations platform](https://translations.telegram.org/en/Unigram).

## Contributing

Found a bug, have an idea, or want to suggest an improvement? Head over to the [Bugs and Suggestions Platform](https://bugs.telegram.org/?tag_ids=47&type=issues&sort=time).

If you'd like to contribute code, please take a moment to read the [contributing guidelines](/CONTRIBUTING.md) and [build instructions](Documentation/Build-instructions.md) before opening a pull request.

## Windows 10 N

Windows 10 N editions require the Media Feature Pack to run Unigram.

To install it, open `Settings > Apps and Features > Add a feature`, find and select `Media Feature Pack`, and install it. Restart Windows once the installation is complete.
