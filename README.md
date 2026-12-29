# 手ばなしブルーム — Tebanashi Bloom

魔女の街で、ほうきがひとりでに飛ぶようになった。
大魔女たちはソファに沈んでため息をつき、見習いたちは「両手が空いた」と手を叩いて飛んでいく。
そんな歌を、ドット絵のキャラクターアニメーションで見せるミュージックビデオです（4 分 4 秒）。
大サビの頭で一度だけ、背景だったドット絵の夜空が割れ、その向こうの 3D の街へ飛び出します。

[![全カットの一覧](unity/Docs/Scenes.jpg)](unity/Docs/Scenes.jpg)

歌唱は **VOICEVOX:春日部つむぎ、VOICEVOX:四国めたん、VOICEVOX:雨晴はう、VOICEVOX:九州そら**、
作詞・作曲・編曲・映像は Claude Opus 5.6 です。

- [unity/](unity/README.md) — Unity 6000.7.1f1 で映像を再生・編集し、MP4 に書き出せます。
- [studio/](studio/README.md) — Python で記述した譜面から歌声と伴奏を合成し、WAV・MP3・MIDI を書き出せます。

クローン後すぐに、Unity に同梱の [歌入り MP3](unity/Assets/Film/tebanashi-bloom.mp3)
で再生・編集できます。プレビューに Studio のセットアップは不要です。

最終動画を書き出すには、先に [Studio で楽曲をレンダリング](studio/README.md#書き出し)し、
歌入りの `studio/dist/tebanashi-bloom.wav` を生成します。その後、Unity で
[Film → Export MP4](unity/README.md#mp4-の書き出し) を選びます。
