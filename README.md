# SongCore (L4yLa fork)
[Jump to English version](#english)

Beat Saber でカスタム曲を読み込むプラグイン [SongCore](https://github.com/Kylemc1413/SongCore) のフォークです。

## 本家との違い
- 曲の読み込みとリフレッシュを高速化（曲数が多い環境で特に効果があります）
- リフレッシュ中に追加した曲も自動で読み込み
- プレイできない譜面では、Play ボタンの代わりに黄色の「Check」ボタンを表示。押すと、必要 MOD の不足や info ファイルの問題などの理由を確認できます。
- ScoreSaber でスコアが 100% を超える可能性のある譜面をブロックする設定（初期設定はオフ）。オンの間は、マルチプレイなどで該当譜面を遊んでもスコアは送信されません。プラクティスは利用できます。

## 必要な MOD
- BSIPA
- BeatSaberMarkupLanguage
- SiraUtil

## インストール
[Releases](https://github.com/L4yLa/SongCore/releases) のファイルを、Beat Saber のフォルダに展開してください。本家の SongCore と置き換わります。

**本家から差し替えた後の初回起動では、曲の読み込みに時間がかかります。** キャッシュファイルに互換性がなく、全曲分を作り直すためです。2回目以降は速くなります。本家に戻したときも、初回は同じように時間がかかります。

## 使い方
- 曲のフォルダは `Beat Saber_Data/CustomLevels` に入れます。制作中の譜面は `Beat Saber_Data/CustomWIPLevels` に入れます。
- メインメニューで <kbd>R</kbd> を押すと新しい曲を読み込み、<kbd>左 Ctrl</kbd>+<kbd>R</kbd> ですべての曲を読み込み直します。
- 設定は Mod Settings の SongCore にあります。
- 曲のフォルダは `UserData/SongCore/folders.xml` で追加できます。

カスタムカラー、難易度名、必要 MOD の指定など、譜面制作向けの機能は[本家の README](https://github.com/Kylemc1413/SongCore#readme)（英語）を参照してください。

## クレジット
SongCore は Kyle1413 氏が制作し、コントリビューターによって保守されています。このフォークは L4yLa_Coop によるものです。

## ライセンス
[MIT](LICENSE)

---

## English
A fork of [SongCore](https://github.com/Kylemc1413/SongCore), the Beat Saber plugin that loads custom songs.

### Differences from the original
- Faster song loading and refreshing, especially with large song libraries
- Songs added during a refresh are picked up automatically
- Maps that cannot be played show a yellow "Check" button instead of Play. Press it to see why, such as missing required mods or problems in the info file.
- Optional setting to block maps that can score over 100% on ScoreSaber (off by default). While it is on, scores are not submitted if such a map is played anyway, for example in multiplayer. Practice stays available.

### Requirements
- BSIPA
- BeatSaberMarkupLanguage
- SiraUtil

### Installation
Extract the archive from [Releases](https://github.com/L4yLa/SongCore/releases) into your Beat Saber folder. It replaces the original SongCore.

**The first launch after switching from the original SongCore takes longer to load songs.** The cache files are not compatible, so they are rebuilt for all songs. Later launches are fast. The same applies when switching back to the original.

### Usage
- Put song folders in `Beat Saber_Data/CustomLevels`, or in `Beat Saber_Data/CustomWIPLevels` for maps in progress.
- Press <kbd>R</kbd> in the main menu to load new songs, or <kbd>Left Ctrl</kbd>+<kbd>R</kbd> to reload all songs.
- Settings are in Mod Settings, under SongCore.
- Extra song folders can be added in `UserData/SongCore/folders.xml`.

For mapping features such as custom colors, difficulty labels and requirements, see the [original README](https://github.com/Kylemc1413/SongCore#readme).

### Credits
SongCore was created by Kyle1413 and is maintained by its contributors. This fork is by L4yLa_Coop.

### License
[MIT](LICENSE)
