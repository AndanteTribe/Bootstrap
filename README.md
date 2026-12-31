# Bootstrap
[![unity-test](https://github.com/AndanteTribe/Bootstrap/actions/workflows/unity-test.yml/badge.svg)](https://github.com/AndanteTribe/Bootstrap/actions/workflows/unity-test.yml)
[![Releases](https://img.shields.io/github/release/AndanteTribe/Bootstrap.svg)](https://github.com/AndanteTribe/Bootstrap/releases)
[![GitHub license](https://img.shields.io/github/license/AndanteTribe/Bootstrap.svg)](./LICENSE)
[![openupm](https://img.shields.io/npm/v/jp.andantetribe.bootstrap?label=openupm&registry_uri=https://package.openupm.com)](https://openupm.com/packages/jp.andantetribe.bootstrap/)

English | [日本語](README_JA.md)

## Overview
**Bootstrap** starts Play Mode from the first enabled scene in the active Scene List. You can keep editing a level and press Play to run the game from its entry scene.

Bootstrap sets `EditorSceneManager.playModeStartScene` at Editor startup and after a script reload. If no scene is enabled, Unity uses the open scenes.

## Requirements
- Unity 6000.3 or later
- Optional: Unity Test Framework 1.6.0 or later. Bootstrap temporarily clears the start scene during Play Mode tests so the Test Runner can load its own scene.

## Installation
Open **Window > Package Management > Package Manager**, select **+ > Install package from Git URL**, and enter:

```
https://github.com/AndanteTribe/Bootstrap.git?path=src/Bootstrap.Unity/Packages/jp.andantetribe.bootstrap
```

## Usage
Press Play after installation. No configuration or scripting is required.

### Project Settings
To override the start scene, open **Edit > Project Settings > Editor > Bootstrap**.

![Bootstrap in Project Settings with Start Scene and Reset to Default](docs/images/project-settings.png)

| Setting | Play Mode starts with |
| --- | --- |
| **Start Scene** set to a scene | The selected scene |
| **Start Scene** cleared to `None` | The currently open scenes |
| **Reset to Default** | The first enabled scene in the current Scene List |

Commit `ProjectSettings/Bootstrap.asset` to share the override with your team. **Reset to Default** deletes this file and reads the Scene List immediately. If you change the Scene List or switch Build Profiles, use this button to apply the new default without restarting the Editor or reloading scripts.

#### Editor scripting (optional)
Reference `Bootstrap.Editor` from your Editor assembly definition to read or set **Start Scene** via `Bootstrap.Editor.BootstrapSettings.Scene`. Assigning `null` saves `None`.

## License
This library is released under the [MIT license](./LICENSE).
