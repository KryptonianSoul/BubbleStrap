<div align="center">

![Bubblestrap](Images/Bubblestrap/bubblestrap-banner.png)

</div>

Bubblestrap is an unofficial, dark gothic rebrand of [Fishstrap](https://github.com/fishstrap/fishstrap), which is a fork of
[Bloxstrap](https://github.com/bloxstraplabs/bloxstrap). It is a custom bootstrapper for Roblox. It is not affiliated with
Roblox Corporation, Fishstrap or Bloxstrap.

> [!CAUTION]
> There is no official download site for this project. Only run builds you compiled yourself or got from a source you trust.

## What changed from Fishstrap

- New identity: name, glass bubble logo (silver and steel), icons, and a bubbly wordmark.
- New dark theme: `#050505` / `#0A0A0A` / `#101010` / `#151515` surfaces, `#242424` borders, `#F5F5F5` / `#858585` text,
  silver accent taken from the app icon (`#C5C9DE`) with soft white glows, glass cards and a faint glass-crack texture. A cool silver-white Light variant is kept.
- Behaviour is unchanged. Settings, mods, Fast Flags, integrations and the launch flow work as in Fishstrap.
- Auto-update is **off** until `App.ProjectRepository` (in `Bloxstrap/App.xaml.cs`) is set to a repository you control.
  It downloads and runs release assets, so it must never point at a repository you do not own.
- Bubblestrap installs separately from Fishstrap and does not read its settings.

## Building

Needs Windows and the .NET 6 SDK (see `global.json`).

```
dotnet publish Bloxstrap -c Release -r win-x64
```

The logo is a stylised, glass take on the Roblox logo mark, so it is for personal use; do not present this as an official Roblox product. SVG sources are in `Images/Bubblestrap/`. The wordmark/heading font is
[Sniglet](https://github.com/google/fonts/tree/main/ofl/sniglet) (SIL OFL 1.1, license in `Bloxstrap/Resources/Fonts/`).

## License

GPL-3.0, inherited from Bloxstrap and Fishstrap; see `LICENSE` and `LICENSE.Bloxstrap`. If you distribute a build you must
publish its source under the same license and keep the original authors' credit (see Settings > About in the app).
