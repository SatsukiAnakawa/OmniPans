# OmniPans

A Windows utility app to adjust the volume and pan (left/right balance) of all audio output devices from the system tray.

<p align="center">
  <img src="https://github.com/user-attachments/assets/048eb8e1-6a1f-498a-ac20-95d065f40b48" alt="OmniPans Logo">
</p>

<p align="center">
  <strong>Latest Release （最新版）</strong>
  <br>
  <br>
  <a href="https://github.com/SatsukiAnakawa/OmniPans/releases/latest">
    <img src="https://img.shields.io/badge/Download-Now-blue.svg?logo=github&style=for-the-badge" alt="Download">
  </a>
</p>

<hr>

<details>
<summary><strong>日本語</strong></summary>

## OmniPans

Windows のオーディオ出力デバイスごとに、音量とパン（左右バランス）をタスクトレイからまとめて調整できるアプリです。

### 主な機能

* 接続されている音声出力デバイスの音量とパンをひとつのフライアウトで操作
* スピーカーアイコンでミュート切り替え、パンアイコンで中央リセットと元の値への復元
* 使わないデバイスの一時的な非表示と、トレイメニューからの再表示
* トレイメニューからのスタートアップ登録と表示言語（日本語 / English）の切り替え
* バックグラウンドプロセスとしてタスクトレイに常駐

### 使い方

1. アプリを起動すると、タスクトレイにアイコンが表示されます。
2. アイコンを左クリックすると、デバイス一覧のフライアウトが開きます。
   * スピーカーアイコンをクリックするとミュートを切り替えられます。
   * パンアイコンをクリックすると中央（0）へリセット／元の値へ復元でき、パンスライダーをダブルクリックすると中央（0）へリセットできます。
   * デバイス名を右クリックすると、そのデバイスを一覧から非表示にできます。
3. アイコンを右クリックすると、メニュー（スタートアップ設定、非表示のデバイス、言語、終了）が開きます。

※ 一部の Bluetooth 機器など、Windows 側で左右別の音量制御に対応していないデバイスではパン操作が無効（グレー表示）になります。

### 動作環境

* Windows 10 / 11
* .NET 10.0 Desktop Runtime

### ビルド方法

* Visual Studio 2026 (Community Edition 以上)
* .NET 10.0 SDK

</details>

<hr>

## Key Features

* Adjust volume and left/right pan for all connected audio output devices from a single flyout
* Toggle mute via the speaker icon, and reset or restore pan via the pan icon
* Hide unused devices and restore them later from the tray menu
* Toggle Windows startup registration and UI language (Japanese / English) from the tray menu
* Runs in the background from the system tray

## How to Use

1. Launch the app to place its icon in the system tray.
2. Left-click the icon to open the device list flyout.
   * Click the speaker icon to toggle mute.
   * Click the pan icon to reset to center (0) or restore the previous value, or double-click the pan slider to reset it to center (0).
   * Right-click a device name to hide it from the list.
3. Right-click the icon to open the menu (Startup settings, Hidden devices, Language, Exit).

Note: On devices where Windows does not expose separate left/right channel volume control (such as some Bluetooth devices), the pan control is disabled and grayed out.

## System Requirements

* Windows 10 / 11
* .NET 10.0 Desktop Runtime

## How to Build

To build from source, you will need:

* Visual Studio 2026 (Community Edition or higher)
* .NET 10.0 SDK

Clone the repository, open `OmniPans.sln` in Visual Studio, restore NuGet packages, and build.
