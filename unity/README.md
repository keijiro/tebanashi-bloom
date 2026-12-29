# 手ばなしブルーム — ミュージックビデオ

歌詞に合わせて、魔女の見習い 4 人と大魔女 3 人が動き回るドット絵のミュージックビデオです。
画面は 240 × 135 ドット。絵も振り付けもテキストと C# で書いてあり、画像や動画の素材は使っていません。
[全カットの一覧](Docs/Scenes.jpg)も収録しています。

## プレビュー

Unity 6000.7.1f1 で `unity/` をプロジェクトとして開き、
[Assets/Main.unity](Assets/Main.unity) を読み込みます。
編集時は Hierarchy の **Music Video** を選び、Film の **Preview** を動かすと
Game ビューで任意の秒数を確認できます。Play で同梱の
[歌入り MP3](Assets/Film/tebanashi-bloom.mp3) を冒頭から再生します。
プレビューには Studio のセットアップは不要です。

| キー | 操作 |
| --- | --- |
| Space | 一時停止・再開、曲の終了後は先頭から再生 |
| ← / → | 5 秒戻る・進む |
| Home | 先頭へ移動 |

## MP4 の書き出し

初回は `studio/` で次のコマンドを実行し、歌入りの WAV を用意します。
楽曲を変更したときも再実行してください。

```sh
uv sync
uv run python -m studio.build songs/tebanashi
```

Unity で `Assets/Main.unity` を開き、編集モードで **Film → Export MP4** を選びます。
保存先の初期値は `Recordings` です。書き出しには libx264 と AAC が使える FFmpeg が必要です。

音声には `studio/dist/tebanashi-bloom.wav` を直接使います。
WAV を `Assets/` にコピーする必要はありません。WAV がない場合は生成手順を表示し、
書き出しを中止します。映像は 1920 × 1080、60 fps で WAV の長さに合わせ、
音声は AAC 320 kbps にエンコードします。

## プレビュー用 MP3 の更新

Studio で再生成した曲をプレビューにも反映する場合は、`unity/` で次のコマンドを実行し、
上書きを承認します。MP4 の書き出しだけならこの手順は不要です。
音声は歌入り WAV から 256 kbps（CBR）でエンコードし、
タイトルや歌唱クレジットは Studio の MP3 から引き継ぎます。

```sh
song=../studio/dist/tebanashi-bloom
ffmpeg -i "$song.wav" -i "$song.mp3" -map 0:a -map_metadata 1 \
  -c:a libmp3lame -b:a 256k -id3v2_version 3 Assets/Film/tebanashi-bloom.mp3
```

曲の長さが変わったら、[Film.cs](Assets/Film/Film.cs) にある WAV のサンプル数も合わせてください。
MP3 の前後に付く余白を読み飛ばす判定に使っています。

## 映像の組み立て

画面はすべて拍から計算します。どの時刻も前のコマに依存せずに描けるので、
プレビューと書き出しは同じ画になります。

| 場所 | 内容 |
| --- | --- |
| [Storyboard.cs](Assets/Film/Storyboard.cs) | カット割り。始まりの拍、歌詞の位置と色、場面転換 |
| [Scenes/](Assets/Film/Scenes) | 各カットの演出。曲の区間ごとに 1 ファイル |
| [Cels/](Assets/Film/Cels) | 絵の部品、配色、衣装。1 文字が 1 ドットのテキスト |
| `Witch.cs`、`Elder.cs`、`Props.cs` | 部品を組み合わせたキャラクターと小道具 |
| [World/](Assets/Film/World) | 大サビからの 3D。同じ部品と配色から立方体のモデルを彫り出す |

2D では、キャラクターに寄っても 1 ドットの大きさを変えません。大きな顔は拡大せず、ドットを補って描き直します
（大きな文字だけは例外です）。

壁を破る演出は 399 拍目（3:07、大サビの 1 拍前）の一度だけです。それまでは立体のモデルを一度も出さず、
破ったあとは最後のクレジットまで 2D に戻しません。破る瞬間に画が飛ばないように、夜空の壁は
2D の画面の 1 ドットを 1 個の立方体に置き換えたもので、その最初のコマは直前の 2D の画と重なります。

## 歌詞と画の編集

[Lyrics.txt](Assets/Film/Lyrics.txt) は 1 行が 1 画面で、語の前の数値は表示時刻（秒）です。
時刻だけの行で歌詞を消します。題名はどの場面でも画の一部として描くので、
行を残したまま、カット側で歌詞の表示を切っています。

歌の旋律や歌詞のタイミングを変えたら、4 人の口の動きも譜面から作り直します。

```sh
../studio/.venv/bin/python Tools/voices.py
```

歌詞やコード中の文字列に新しい文字を追加したら、フォント 2 種を入れたフォルダを指定して
[Glyphs.txt](Assets/Film/Glyphs.txt) を更新します。映像の再生にフォントファイルは不要です。

```sh
uv run Tools/typeset.py <フォントのフォルダ>
```

`Cels/` にファイルを増やしたときは、**Music Video** の Film の **Cels** にも登録します。

## フォント

歌詞とクレジットは「マルミーニャ」(x12y12pxMaruMinya)、題名と擬音は「どんぐりデュエル」(x10y12pxDonguriDuel) です。
どちらも患者長ひっく氏の[ゼロピクセルフリーフォント](https://hicchicc.github.io/00ff/)で、
`Glyphs.txt` には使う文字のドットだけを写しています。題名の「手」はフォントにないため、このために描きました。
