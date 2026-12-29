"""Tune, words and changes, all written in C and transposed by the sections.

The brooms of a witches' town have begun to fly by themselves. The great witches sink into their sofas and sigh; the
apprentices find that both hands are free, and clap. The words stay with that picture.
"""
K1, K2 = -2, 0          # B flat; the last chorus is a whole tone up

# ---- changes -----------------------------------------------------------------------------------------------------------
TURN = "Cmaj9 | Ebmaj9 | Abmaj9 | Dbmaj9"                      # the signature: major ninths in a ring, G on top of three of them
TURN_V = "Cmaj9 | Ebmaj9 | Abmaj9 | Dbmaj9:2 E7b9:2"           # ... falling into the verse
TURN_END = "Cmaj9 | Ebmaj9 | Abmaj9 | Cmaj9"
VERSE_A = "Am9 | D13 | Am9 | D13 | Fmaj9 | Em7 | Dm9 | E7b9"
VERSE_B = "Am9 | D13 | Am9 | D13 | Fmaj9 | Em7 | Dm9 | G13sus"
VERSE_C = "Am9 | D13 | Am9 | D13 | Fmaj9 | Em7 | Dm9 | F#m7b5"
PRE_A = "Dm7 | Em7 | Fmaj9 | F#m7b5"                            # the bass climbs from D to A: lift-off
PRE_B = "G7sus | G#dim7 | Am9 | Gm9:2 C13:2"
CHORUS = ("Fmaj9 | Fmin6 | Em7 | A7b9 | Dm9 | G13 | Cmaj9 | Gm9:2 C13:2 | "
          "Fmaj9 | Fmin6 | Em7 | A7b9 | Dm9 | G13sus | Abmaj9 | Bbmaj9")
BRIDGE = "Ebmaj9 | Dm7b5:2 G7b9:2 | Cm9 | Bbm9:2 Eb13:2 | Abmaj9 | Gm7:2 C7b9:2 | Fm9 | Dbmaj9"
BUILD = "G13sus | G13sus | A13sus | A13sus"

# ---- the signature tune: scat in the intro, strings, voice chops in the drops -------------------------------------------
SCAT = ("G4:.5 E4:.25 G4:.5 B4:.25 r:.5 G4:.25 E4:.25 D4:.5 E4:.5 r:.5 | G4:.5 D4:.25 G4:.5 Bb4:.25 r:.5 G4:.25 F4:.25 D4:.5 F4:.5 r:.5 | "
        "G4:.5 Eb4:.25 G4:.5 C5:.25 r:.5 Bb4:.25 G4:.25 Eb4:.5 G4:.5 r:.5 | F4:.5 Eb4:.25 F4:.5 Ab4:.25 r:1 C5:.25 Bb4:.25 Ab4:.25 F4:.25 Eb4:.25 C4:.25 |")
SCAT_L = "ぱぱぱや ぱぱぱや ぱぱぱや ぱぱぱや ぱぱぱや ぱぱぱや ぱぱぱや ぱらぱらぱら"
SCAT_END = ("G4:.5 E4:.25 G4:.5 B4:.25 r:.5 G4:.25 E4:.25 D4:.5 E4:.5 r:.5 | G4:.5 D4:.25 G4:.5 Bb4:.25 r:.5 G4:.25 F4:.25 D4:.5 F4:.5 r:.5 | "
            "G4:.5 Eb4:.25 G4:.5 C5:.25 r:.5 Bb4:.25 G4:.25 Eb4:.5 G4:.5 r:.5 |")

# ---- verse: short cells, the band answers in the holes ------------------------------------------------------------------
V1 = ("A4:.5 A4:.25 C5:.5 A4:.25 r:.5 G4:.25 G4:.25 A4:.5 E4:.5 r:.5 | A4:.25 A4:.25 B4:.25 B4:.25 D5:.5 r:2.5 | "
      "A4:.5 A4:.25 C5:.5 A4:.25 r:.5 G4:.5 A4:.5 E4:.5 r:.5 | A4:.25 A4:.25 F#4:.5 E4:.5 r:2.5 | "
      "r:.5 C5:.25 C5:.5 A4:.75 G4:.25 A4:.5 G4:.25 E4:.5 r:.5 | r:4 | "
      "r:.5 A4:.25 A4:.5 F4:.25 A4:.5 C5:.25 A4:.25 C5:.25 A4:.25 r:1 | r:4 |")
V1_L = "ほおきが かってに とんでった まじょたち そふぁで しょんぼり おちゃが さめてく ためいき もくもく"
V1B = ("C5:.25 D5:.25 E5:.5 r:1 G4:.25 A4:.25 C5:.5 A4:.5 r:.5 | A4:.5 B4:.25 A4:.5 F#4:.25 A4:.5 r:2 | "
       "C5:.25 A4:.25 C5:.25 A4:.25 r:1 G4:.5 A4:.25 C5:.5 A4:.5 r:.25 | A4:.25 A4:.25 B4:.25 B4:.25 D5:.5 r:2.5 | "
       "A4:.5 C5:.25 C5:.5 A4:.75 r:2 | B4:.5 B4:.25 D5:.5 B4:.75 r:2 | "
       "A4:.5 C5:.75 D5:.75 r:2 | D5:.25 D5:.5 E5:.25 D5:1 r:2 |")
V1B_L = "あらら まどから みてるだけ しましま くつした おろしたて おさきに しつれえ そらわ がらあき"
V2 = ("A4:.5 A4:.25 C5:.5 A4:.25 r:.5 G4:.5 A4:1 r:.5 | A4:.25 A4:.25 B4:.25 B4:.25 D5:.5 r:2.5 | "
      "A4:.5 A4:.25 C5:.5 A4:.25 r:2.5 | C5:.25 A4:.25 C5:.25 A4:.25 r:3 | "
      "r:.5 C5:.25 C5:.5 A4:.25 C5:.5 A4:.25 G4:.5 A4:.25 C5:.5 A4:.5 | r:4 | "
      "A4:.25 C5:.25 A4:.25 C5:.25 r:.5 D5:.5 D5:.25 C5:.5 r:1.25 | C5:.25 C5:.5 E5:.25 C5:1 r:2 |")
V2_L = "じゅもんわ もお いらないの だいまじょ いじいじ ためいき くもになる ふわふわ ふんで はねちゃお"

# ---- pre-chorus: one finger at a time ----------------------------------------------------------------------------------
P1 = "F4:.25 F4:.25 A4:.5 A4:.5 r:2.5 | G4:.5 B4:.25 B4:.75 r:2.5 | A4:.5 C5:.25 C5:.75 r:2.5 | A4:.25 C5:.25 C5:.5 E5:.5 r:2.5 |"
P1_L = "いっぽん にほん ゆびを はなして"
P2 = "C5:.5 C5:.25 E5:.75 r:2.5 | F5:.5 D5:.25 B4:.75 r:2.5 | E5:.5 E5:.5 E5:.5 E5:.5 E5:.5 E5:.5 r:1 | D5:.25 D5:.25 r:3.5 |"
P2_L = "こわい まさか さんにいいち ぱっ"
P2B_L = "おちる まさか さんにいいち ぱっ"

# ---- chorus ------------------------------------------------------------------------------------------------------------
HOOK_START = "G4:.5 A4:.25 C5:.5 A4:.25 "
HOOK = HOOK_START + "C5:.5 E5:.5 D5:.25 C5:.25 r:1 |"        # and two claps on the fourth beat
CH = (HOOK + "D5:.5 D5:.25 C5:.5 Ab4:.25 Ab4:.5 C5:.5 D5:.5 r:1 | D5:.5 D5:.25 B4:.5 G4:.25 r:.25 A4:.25 B4:.25 G4:.5 r:1.25 | "
      "G4:.5 A4:.25 Bb4:.5 A4:.25 C#5:.5 E5:.5 E5:.75 r:.75 |"
      + HOOK + "D5:.5 E5:.25 D5:.5 B4:.25 B4:.25 B4:.25 D5:.5 r:1.5 | r:.5 G4:.25 G4:.25 B4:.5 D5:.5 r:2 | "
      "Bb4:.25 Bb4:.25 D5:.25 C5:.25 r:.25 Bb4:.25 D5:.5 E5:.5 C5:.5 r:1 |"
      + HOOK + "C5:.5 D5:.25 C5:.5 Ab4:.25 Ab4:.5 C5:.5 D5:.5 r:1 | D5:.5 D5:.25 B4:.5 G4:.25 r:.5 B4:.25 B4:.25 G4:.5 r:1 | "
      "r:.5 A4:.25 Bb4:.25 C#5:.5 E5:.5 C#5:.5 r:1.5 | D5:.5 D5:.25 E5:.5 D5:.25 A4:.5 C5:.5 D5:.5 r:1 |")
BLOOM = "r:1 C5:1 Eb5:1 C5:1 | D5:1.5 F5:2.5 | E5:2 r:2 |"            # bars 15 and 16, landing on the first beat of what follows
BLOOM_L = "はなが さくう"
HOOK_L = "てばなしぶるうむ"
_END = "かぜまで わらう ぼおしも とんだ きにしない ほおきの さきに"
CH1_L = f"{HOOK_L} りょおてが あいた あいすも もてる きみとも つなぐ {HOOK_L} つきまで ぱっぱ はんどる そんなの しらない {HOOK_L} {_END}"
CH2_L = f"{HOOK_L} りょおてが あいた らっぱも ふける きみとも おどる {HOOK_L} つきまで ぱっぱ おてほん そんなの しらない {HOOK_L} {_END}"
CH3_L = f"{HOOK_L} りょおてが あいた つきごと だっこ きみとも つなぐ {HOOK_L} どこでも いける ちずなら そんなの いらない {HOOK_L} {_END}"
# harmony: a third or so below; in the hook it joins on ブルーム only
_H = "r:1.5 A4:.5 C5:.5 B4:.25 A4:.25 r:1 |"
HM = (_H + "Ab4:.5 Ab4:.25 Ab4:.5 F4:.25 F4:.5 Ab4:.5 Ab4:.5 r:1 | B4:.5 B4:.25 G4:.5 E4:.25 r:.25 E4:.25 G4:.25 E4:.5 r:1.25 | "
      "E4:.5 E4:.25 G4:.5 E4:.25 G4:.5 Bb4:.5 C#5:.75 r:.75 |"
      + _H + "B4:.5 B4:.25 B4:.5 G4:.25 G4:.25 G4:.25 B4:.5 r:1.5 | r:4 | G4:.25 G4:.25 Bb4:.25 A4:.25 r:.25 G4:.25 Bb4:.5 C5:.5 G4:.5 r:1 |"
      + _H + "Ab4:.5 Ab4:.25 Ab4:.5 F4:.25 F4:.5 Ab4:.5 Ab4:.5 r:1 | B4:.5 B4:.25 G4:.5 E4:.25 r:.5 G4:.25 G4:.25 E4:.5 r:1 | "
      "r:.5 E4:.25 G4:.25 A4:.5 C#5:.5 A4:.5 r:1.5 | A4:.5 A4:.25 C5:.5 A4:.25 F4:.5 A4:.5 A4:.5 r:1 |")
BLOOM_H = "r:1 G4:1 C5:1 G4:1 | Bb4:1.5 D5:2.5 | B4:2 r:2 |"
BLOOM_LOW = "r:1 Eb4:1 G4:1 Eb4:1 | F4:1.5 A4:2.5 | G4:2 r:2 |"


def harmony_words(lyric):
    """The words of the harmony: ぶるうむ in the hooks, silent in the question of bar 7."""
    ws = lyric.split()
    out = [w.replace(HOOK_L, "ぶるうむ") for w in ws]
    del out[next(i for i, w in enumerate(ws) if w in ("はんどる", "おてほん", "ちずなら"))]
    return " ".join(out)


# ---- bridge: a bossa above the clouds -----------------------------------------------------------------------------------
BR = ("G4:.75 Bb4:.75 G4:.5 Bb4:.75 D5:.75 C5:.5 | C5:.5 C5:.25 Ab4:.75 Ab4:.5 B4:.5 D5:1 r:.5 | "
      "Eb5:.5 D5:.25 C5:.5 G4:.75 Bb4:.5 C5:.25 D5:1 r:.25 | r:4 | "
      "C5:.5 C5:.25 Eb5:.5 C5:.75 Bb4:.25 C5:.5 Eb5:.5 C5:.75 | r:4 | "
      "Ab4:.5 C5:.25 Eb5:1.25 r:2 | Ab4:.25 C5:.5 C5:.25 Eb5:1 Eb5:.25 F5:.5 Eb5:1 r:.25 | "
      "D5:.25 D5:.5 D5:.25 C5:1 r:2 | C5:.5 D5:.5 E5:1.5 r:1.5 | r:4 | E5:.25 E5:.25 A4:.5 r:3 |")
BR_L = "まちの あかり こんぺえとお どこまで いくの ほおきも しらない だから おしえて あげる ゆびさす ほおえ あっち"

# ---- strings of the chorus ---------------------------------------------------------------------------------------------
STR = ("E5:3 C6:.25 B5 A5 G5 | Ab5:3 D5:.25 F5 Ab5 C6 | B5:3 D6:.25 B5 G5 E5 | C#6:2 Bb5:1 A5:1 | "
       "A5:3 F5:.25 A5 C6 E6 | D6:2 B5:1 A5:.5 F5:.5 | G5:3 E5:.25 G5 B5 D6 | D6:2 E6:1 C6:1 | "
       "A5:3 C6:.25 B5 A5 G5 | Ab5:3 D5:.25 F5 Ab5 C6 | B5:3 D6:.25 B5 G5 E5 | C#6:2 E6:2 | "
       "E6:3 D6:1 | C6:.75 C6:.75 D6:.5 r:2 | Eb6:4 | D6:2 F6:2 |")
