# Continuum

2D game built with Godot 4.6 and C#.

## Project Organization

Files are organized by domain (e.g. `ship/`, `player/`), not by type. Each domain folder contains its scenes, scripts, sprites, and related files together. `main.tscn` lives at the root as the entry point.

## Prerequisites

- **.NET 8 SDK** (`dotnet`)
- **Godot 4.6 with .NET support** — if not installed:
  ```bash
  # detect arch and download
  ARCH=$(uname -m | sed 's/aarch64/arm64/;s/x86_64/x86_64/')
  curl -L -o /tmp/godot.zip "https://github.com/godotengine/godot/releases/download/4.6.2-stable/Godot_v4.6.2-stable_mono_linux_${ARCH}.zip"
  cd /tmp && unzip -q godot.zip
  sudo mv Godot_v4.6.2-stable_mono_linux_${ARCH} /opt/godot
  sudo ln -s /opt/godot/Godot_v4.6.2-stable_mono_linux.${ARCH} /usr/local/bin/godot
  ```

## Commands

```bash
dotnet build                                    # compile C#
godot --path . --headless --editor --quit-after 5  # reimport assets (after moving files)
godot --path .                                  # run the game (renders to DISPLAY)
godot --path . --editor                         # open the editor
```
