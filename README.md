# KeyStats Tracker

Windows desktop aplikace v C# WinForms (.NET 8), která globálně sleduje aktivitu klávesnice a myši, ukládá denní statistiky a zobrazuje je v přehledném dashboardu. Aplikace běží primárně v system tray, podporuje export do Markdown a volitelný autostart s Windows.

## Hlavní funkce
- globální low-level hooky pro klávesnici a myš přes Win32 P/Invoke
- denní statistiky kláves, kliků, scrollu, aktivního času a vzdálenosti myši
- heatmapa klávesnice a historické grafy bez externích knihoven
- single-instance režim, druhé spuštění aktivuje už běžící instanci
- export statistik do `.md` souboru
- automatický plánovaný export do zvoleného adresáře
- uložení dat i nastavení do `%APPDATA%/KeyStatsTracker`
- bez NuGet balíčků třetích stran

## Ukládání dat
- statistiky: `%APPDATA%/KeyStatsTracker/stats.json`
- backup statistik: `%APPDATA%/KeyStatsTracker/stats.json.bak`
- konfigurace: `%APPDATA%/KeyStatsTracker/config.json`

Data se ukládají automaticky každých 60 sekund a při ukončení aplikace. Uchovává se posledních 90 dní, starší záznamy se průběžně mažou.

## Požadavky
- .NET 8 SDK (https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10/11

## Spuštění ve vývoji
```bash
dotnet run -c Release
```

## Sestavení
```bash
dotnet build -c Release
```

## Publikování jako single .exe
```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

Výsledný `.exe` najdeš v `bin/Release/net8.0-windows/win-x64/publish/`

## Export a autostart
- ruční export jde spustit z hlavního okna i z tray menu
- plánovaný export přepisuje soubor `KeyStats_Report.md`
- autostart používá klíč `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`

## Struktura projektu
- `Program.cs` — entry point, single instance mutex a application context
- `GlobalHooks.cs` — globální hooky klávesnice a myši
- `StatsEngine.cs` — sběr statistik, výpočty, persistence
- `StatsData.cs` — datový model pro JSON serializaci
- `MainForm.cs` + `MainForm.Designer.cs` — hlavní WinForms UI
- `ChartPanel.cs` / `HeatmapPanel.cs` — vlastní GDI+ vykreslování
- `TrayManager.cs` — tray ikona a kontextové menu
- `StatsExporter.cs` / `ScheduledExporter.cs` — Markdown export a plánovaný export
- `Utils.cs` — formátování, helpery a sdílené utility

## Vývoj ve VSCode
1. Nainstaluj extension "C# Dev Kit"
2. Otevři složku projektu
3. F5 pro spuštění
