# Bootstrap
[![unity-test](https://github.com/AndanteTribe/Bootstrap/actions/workflows/unity-test.yml/badge.svg)](https://github.com/AndanteTribe/Bootstrap/actions/workflows/unity-test.yml)
[![Releases](https://img.shields.io/github/release/AndanteTribe/Bootstrap.svg)](https://github.com/AndanteTribe/Bootstrap/releases)
[![GitHub license](https://img.shields.io/github/license/AndanteTribe/Bootstrap.svg)](./LICENSE)
[![openupm](https://img.shields.io/npm/v/jp.andantetribe.bootstrap?label=openupm&registry_uri=https://package.openupm.com)](https://openupm.com/packages/jp.andantetribe.bootstrap/)

[English](README.md) | 日本語

## 概要
**Bootstrap** は、アクティブな Scene List で最初に有効になっているシーンから Play Mode を開始する Unity エディター拡張です。ステージの編集中でも、再生ボタンを押すだけでゲームの起動シーンから動作を確認できます。

エディター起動時とスクリプトのリロード時に `EditorSceneManager.playModeStartScene` を設定します。有効なシーンがない場合は、現在開いているシーンで再生します。

## 要件
- Unity 6000.3 以上
- Unity Test Framework 1.6.0 以上（任意）。Play Mode テスト中は Test Runner が自身のシーンを読み込めるよう、開始シーンの指定を一時的に解除します。

## インストール
**Window > Package Management > Package Manager** を開き、**+ > Install package from Git URL** を選択して、以下の URL を入力します。

```
https://github.com/AndanteTribe/Bootstrap.git?path=src/Bootstrap.Unity/Packages/jp.andantetribe.bootstrap
```

## 使い方
インストール後はそのまま再生ボタンを押すだけです。設定やスクリプトの追加は不要です。

### プロジェクト設定
開始シーンを指定する場合は **Edit > Project Settings > Editor > Bootstrap** を開きます。

![Bootstrap の設定画面。Start Scene と Reset to Default の位置](docs/images/project-settings.png)

| 設定 | 再生時に使用するシーン |
| --- | --- |
| **Start Scene** でシーンを指定 | 指定したシーン |
| **Start Scene** を `None` に変更 | 現在開いているシーン |
| **Reset to Default** | 現在の Scene List で最初に有効になっているシーン |

`ProjectSettings/Bootstrap.asset` をコミットすると、設定をチームで共有できます。**Reset to Default** を押すと、このファイルを削除して Scene List を読み直します。Scene List の編集や Build Profile の切り替え後、エディターの再起動やスクリプトのリロードを待たずに新しいデフォルトを反映したい場合にも使えます。

#### エディタースクリプトからの操作（任意）
エディター用のアセンブリ定義に `Bootstrap.Editor` への参照を追加すると、`Bootstrap.Editor.BootstrapSettings.Scene` で **Start Scene** を取得・変更できます。`null` を代入すると `None` が保存されます。

## ライセンス
このライブラリは [MIT ライセンス](./LICENSE) で公開しています。
