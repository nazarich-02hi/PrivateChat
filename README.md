# PrivateChat

An always-on-top Windows window for ChatGPT, built with C#, Windows Forms and Microsoft Edge WebView2. The interface is in Ukrainian.

## Before sharing your screen

1. Open PrivateChat without arguments. It starts on a test panel.
2. Share your screen in the app you plan to use. Check the audience view from another device.
3. If you can see the test panel in the shared feed, keep the chat closed. Otherwise, click **ChatGPT** to open the site. Repeat the test after changing capture settings.

Windows capture exclusion is best effort. Some capture methods can still show the window. Never rely on it to protect sensitive data. The opacity slider only changes how the window looks.

## Controls

| Control | Action |
| --- | --- |
| Ctrl + Alt + Space | Open or focus the chat, or minimize it when focused |
| Тест | Return to the test panel |
| ↻ | Reload the page |
| Видимість | Adjust window opacity from 30% to 100% |

The shortcut opens the chat directly, so finish the test first.

## Build

Use 64-bit Windows 10 version 2004 or later, a .NET SDK with the .NET Framework 4.8 targeting pack, and the Microsoft Edge WebView2 Runtime. Run in PowerShell from this directory.

```powershell
dotnet build PrivateChat.csproj -c Release
.\bin\Release\net48\PrivateChat.exe
```

Keep the executable and its runtime dependencies together. The project restores the WebView2 SDK from NuGet.

## Privacy and limitations

The app loads chatgpt.com. Prompts go to the service and account history may be retained. WebView2 stores local session data in `%LOCALAPPDATA%\PrivateChatWindow\Profile`. Sign out before sharing a Windows account. Pop-ups, downloads and permission requests are blocked, so some sign-in methods and site features may be unavailable.

Independent project, unaffiliated with OpenAI.
