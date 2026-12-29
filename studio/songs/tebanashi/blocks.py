"""The blocks that come back: pre-chorus, chorus and drop."""
from . import material as m

FOUR, FOUR_X = "X...X...X...X...", "X...X...X...X.x."
BACK, OFF, HAT = "....X.......X...", "..X...X...X...X.", "x..xx..xx..xx..x"
NONE = "................"


def fill(b, bar, kind="snare", vel=1.0):
    """The second half of a bar."""
    if kind == "snare":
        b.grid("snare", bar, 1, 38, "........x.xxX.XX", 92 * vel)
    elif kind == "toms":
        for k, pat in ((50, "........Xx......"), (47, "..........Xx...."), (45, "............X..."), (43, "..............X.")):
            b.grid("toms", bar, 1, k, pat, 100 * vel)
    elif kind == "roll":
        b["snare"].roll(bar, 2, 2, 38, 48 * vel, 108 * vel, step=0.125)


def lift(b, bar, bars, key, vel=1.0):
    """The climb: saws open, the snare doubles its pace, everything stops for the hands to open (ぱっ)."""
    last = bar + bars - 1
    b.use("saw", level=-9, synth=dict(bright=0.55, decay=0.12, dark=900))
    pats = ["X--.x--.x--.x--.", "X--.x--.x--.x--.", "X.x.X.x.X.x.X.x."][-(bars - 1):] if bars <= 4 else \
        ["X-----..x-----..", "X-----..x--.x--.", "X-----..x-----..", "X--.x--.x--.x--.",
         "X--.x--.x--.x--.", "X--.x--.x--.x-x.", "X.x.X.x.X.x.XxXx"]
    b.chords("saw", bar, pats + ["X..............."], 84 * vel, centre=67, lo=55, hi=80, grow=0.3)
    b.bassline(bar, ["R-r.R-r.R-r.R-r."] * (bars - 2) + ["R.R.R.R.R.R.RRRR", "R..............."], 90 * vel, grow=0.15)
    b.rise(last - 2, 2.94, 92)
    b.grid("snare", last - 1, 1, 38, "x.x.x.x.xxxxxxxx", 76 * vel)
    b.grid("snare", last - 2, 1, 38, "x...x...x...x.x.", 70 * vel)
    b.grid("kick", last - 1, 1, 36, FOUR, 98 * vel)
    for name, k in (("kick", 36), ("snare", 38)):
        b.grid(name, last, 1, k, "X...............", 108)
    b.crash(last, vel=92, key=55, d=1)
    # a bass slide and two hats pull into the chorus
    b["slap"].mel(last, "r:3 C2:.25 E2:.25 G2:.25 B2:.25 |", tr=key, vel=100)
    b.grid("hats", last, 1, 42, "............x.xx", 80)


HATS = ["x.x.x.xxx.x.x.xx", "x.xxx.x.x.x.x.x.", "x.x.x.xxx.x.xxx.", "x.x.x.x.x.x....."]


def chorus(b, key, lyric, stage, vel=1.0):
    """Four on the floor. The harpsichord and the saws speak in the rhythm of the voice, and everybody leaves beat four of
    the hook to the hands. stage 1: strings; 2: brass, crowd, and half time from bar 9; 3: everything."""
    b.use("vocal", wet=.3, sing=dict(snap=.46, vib=.22, rate=5.25, scoop=.76))
    b.use("saw", level=-6, synth=dict(bright=0.7, decay=0.16, dark=1400, trem=[(56, 60, 2), (60, 64, 4)], depth=0.7))
    b.sing(1, m.CH, lyric, key, 104 * vel), b.sing(15, m.BLOOM, m.BLOOM_L, key, 90 * vel)
    b.sing(1, m.HM, m.harmony_words(lyric), key, 96 * vel, name="harmony"), b.sing(15, m.BLOOM_H, m.BLOOM_L, key, 88 * vel, name="harmony")
    hooks, tutti, half = (1, 5, 9), 14, range(9, 14) if stage == 2 else ()
    # Second take on the title. From chorus 2 the crowd takes over the second half.
    for i in hooks:
        b.sing(i, m.HOOK if stage == 1 else m.HOOK_START, m.HOOK_L if stage == 1 else "てばなし",
               key, 94, name="double")
    if stage < 3:
        b.sing(15, m.BLOOM, m.BLOOM_L, key, 84, name="double")
    b.claps(*hooks)

    def bars(hook, other, slow=None, slow_hook=None):
        """One pattern for each of the bars 1 to 13."""
        return [(slow_hook or hook) if i in hooks and i in half else hook if i in hooks else slow if slow and i in half else other
                for i in range(1, 14)]

    # the voice's own rhythm
    b.chords("harpsi", 1, bars("x.xx.xx.x.xx....", "x.xx.xx.x.x...x.") + ["X..X..X.........", "X---------------", "X---------------"],
             88 * vel, centre=70, lo=58, hi=84)
    b.chords("saw", 1, bars("X--X--X-X-X-....", "X--X--X---X--X-p", "X--X--X-X-X-X-x-") + ["X--X--X-........", "X---------------", "X---------------"],
             92 * vel, centre=67, lo=55, hi=82)
    b.bassline(1, bars("R..8..R.8.R.....", "R..8..R.8.R.5.a.", "........8.r.8.a.", "........8.r.....") + ["R..R..R.........", "R-......R-......", "R.R.R.R.R.R.R.a."],
               100 * vel, name="slap")
    b.bassline(1, bars("R-----R---R-....", "R-----R---R-----", "R--R--..R-R-R---", "R--R--..R-R-....") + ["R--R--R-........", "R---------------", "R---------------"],
               96, name="sub")
    b.chords("cut", 1, ["..x...x...x..xx.", "..x..x..x.x..xx."] * 6 + ["..x...x...x..xx."], 84 * vel, centre=72, lo=62, hi=84, top=3)
    b.hold("pad", 1, 13, (92, 100, 92, 104), centre=64, lo=54, hi=78)
    b.hold("pad", 15, 2, (84, 112), centre=66, lo=55, hi=80)
    b["strings"].mel(1, m.STR, tr=key, dyn=[x * vel for x in (88, 98, 92, 104, 96, 108, 104)])

    b.grid("kick", tutti, 1, 36, "X..X..X.........", 108 * vel)
    b.grid("kick", 15, 2, 36, ["X...............", "X...X...X.X.X.X."], 98 * vel)
    b.grid("snare", tutti, 1, 38, "X..X..X.........", 104 * vel)
    fill(b, tutti, "toms")
    b["snare"].roll(16, 0, 4, 38, 36 * vel, 96 * vel, step=0.25)
    for i in range(1, 14):
        slow, last = i in half, i % 4 == 0
        b.grid("kick", i, 1, 36, ("X..x..X...x....." if i % 2 else "X.....X...x..x..") if slow else FOUR_X if last else FOUR, 104 * vel)
        b.grid("snare", i, 1, 38, "........X......." if slow else BACK if i % 2 else "....X..g....X..g", (110 if slow else 102) * vel)
        b.grid("clap", i, 1, 39, "........X......." if slow else BACK, 98)
        if slow:
            b.grid("trap", i, 1, 42, HATS[i % 4], 88)
        else:
            b.grid("hats", i, 1, 46, OFF, 92 * vel), b.grid("hats", i, 1, 42, HAT, 68 * vel)
    b.grid("tamb", 1, 13, 54, ["xogoxogoxogoxogo"], 82)
    b.breaks(1, 13, 90 * vel, busy=stage == 2)
    for i, k in ((1, 49), (5, 57), (9, 49), (13, 57), (15, 49)):
        b.crash(i, vel=(102 if k == 49 else 86) * vel, key=k)
    b.crash(tutti, 1.5, 96 * vel, 55, 1)
    b.rise(15, 1.98, 96)
    b.laugh(12, key, ("E4", "G4", "C#5"), beat=2.5)
    # さきに, caught in the sampler
    b.use("chop", level=-7, synth=dict(words="に", base=70))
    b["chop"].mel(tutti, "r:2 D5:.25 D5:.25 F5:.25 F5:.25 G5:.125 G5 G5 G5 A5 A5 C6 C6 |", tr=key, vel=96)

    if stage == 1:
        b["celesta"].mel(3, "r:2.75 D6:.25 B5:.25 G5:.25 D6:.5 |", tr=key, vel=100)       # the ice cream van
        b.crowd(7, "r:2.5 G4:.25 G4:.25 B4:.5 D5:.5 |", "はんどる", key, who=(3,))
    if stage == 2:
        b["trumpet"].mel(3, "r:2.75 B5:.25 D6:.25 B5:.25 G5:.5 | ", tr=key, vel=108)
        b["trumpet"].mel(11, "r:3 D5:.25 G5:.25 B5:.25 D6:.25 | C#6:.5> r:3.5 |", tr=key, vel=108)
        b.crowd(7, "r:2.5 G4:.25 G4:.25 B4:.5 D5:.5 |", "おてほん", key, who=(3,))
        b.fade("saw", [(31.9, 0), (32, 3), (56, 3), (56.1, 0)])
        b.drop_noise(9, 1.2, 80)
    if stage == 3:
        b["celesta"].mel(3, "r:2.75 D6:.25 E6:.25 G6:.25 B6:.5 |", tr=key, vel=100)
        b.crowd(7, "r:2.5 G4:.25 G4:.25 B4:.5 D5:.5 |", "ちずなら", key, who=(3,))
    b.crowd(6, "r:3 B4:.25 B4:.25 D5:.5 |", "ぱっぱ", key, who=(1, 2))
    if stage > 1:
        b.chords("brass", 1, [NONE, "............x.xx", NONE, "..............x.", NONE, "............x.x.", "........x.x.....", "............x.xx",
                              NONE, "............x.xx", NONE, "x...............", "..x...x...x...x.", "X..X..X.........", "X---------------", "X-------X-------"],
                 96 * vel, centre=70, lo=58, hi=83)
        for i in hooks:
            b.crowd(i, "r:1.5 C5:.5 E5:.5 D5:.25 C5:.25 r:1 |", "ぶるうむ", key, who=(1, 2))
        b.grid("bell", 1, 13, 56, ["x..x..x...x.x...", "..x..x..x..x..x."], 80)
        b.chords("organ", 1, ["..x...x...x...x."] * 13, 84, centre=66, lo=56, hi=80)
    if stage > 2:
        b.crowd(15, [m.BLOOM, m.BLOOM_H, m.BLOOM_LOW], m.BLOOM_L, key, 92)
        b["strings2"].mel(1, m.STR, tr=key - 12, dyn=[x * vel for x in (88, 98, 92, 104, 96, 108, 104)])
        b.eddy("chip", 1, 13, 74, centre=78, lo=66, hi=92)
    # On beat four the two handclaps replace the backbeat. Keep the string answer.
    for name in ("kick", "snare", "clap", "hats", "trap", "brk", "tamb", "bell", "cut", "organ", "chip"):
        if name in b.parts:
            p = b.parts[name]
            p.notes = [n for n in p.notes if n.t // 4 + 1 not in hooks or n.t % 4 < 3]
    b.trim(brk=-2, cut=-1, sub=-1.3, slap=-.6)
    # The end of the chorus steps back, so that the next downbeat is the loudest thing around.
    for name in ("saw", "pad", "strings", "harpsi", "sub", "slap", "kick", "snare", "brass", "strings2"):
        if name in b.parts:
            b.fade(name, [(55.9, 0), (56, -4), (63.9, -1.5), (64, 0)])


def drop(b, key, bars, *, vel=1.0, tune=m.SCAT, chops=True, last="fill"):
    """Half time: big saws in the rhythm of the chops, 808, one snare to the bar."""
    b.use("saw", level=-2.5, synth=dict(bright=0.85, decay=0.22, dark=1500, trem=[(12, 14, 4), (28, 30, 3), (44, 46, 4)]))
    forms = ["X--X--X-X-X-X---", "X--X--X-X-X-X-x-", "X--X--X-X-X-X---", "X-------X-X-X-x-"]
    b.chords("saw", 1, [forms[i % 4] for i in range(bars)], 98 * vel, centre=67, lo=54, hi=82)
    b.bassline(1, [["R--R--..R-R-R---", "R--R--..R-R-R-a-", "R--R--..R-R-R---", "R-------R-R-R-a-"][i % 4] for i in range(bars)], 104 * vel, name="sub")
    b.bassline(1, [["........8.r.8...", "..........r.8.a.", "........8.r.8...", "R.8...8.r.8.r.8."][i % 4] for i in range(bars)], 96 * vel, name="slap")
    if chops:
        for i in range(1, bars + 1, 8):
            b["chop"].mel(i, tune, tr=key + 12, vel=104 * vel)
            if bars - i >= 7:
                b["chop"].mel(i + 4, tune, tr=key + 12, vel=104 * vel)
    b.grid("kick", 1, bars, 36, ["X.....X...x.....", "X..x..X...x.....", "X.....X...x..x..", "X.....X...x.x..."], 108 * vel)
    b.grid("snare", 1, bars, 38, ["........X......."], 112 * vel)
    b.grid("clap", 1, bars, 39, ["........X......."], 104)
    b.grid("trap", 1, bars, 42, HATS, 88 * vel)
    b.grid("trap", 1, bars, 46, ["....x...........", "..............x."], 84 * vel)
    for i in range(3, bars + 1, 4):
        b["trap"].roll(i, 3, 1, 42, 50, 96, step=1 / 6)
    b.breaks(1, bars, 78 * vel, busy=True)
    b.trim(brk=-3, kick=.8, sub=-.6)
    b.eddy("chip", 1, bars, 78 * vel, centre=79, lo=67, hi=94, cell=(0, 3, 1, 4, 2, 5))
    b.hold("strings", 1, bars, (96, 104, 96, 108), centre=74, lo=64, hi=88, pick=(-1, -2))
    b.trim(strings=-3)
    for i in range(1, bars + 1, 4):
        b.crash(i, vel=(106 if i % 8 == 1 else 88) * vel, key=49 if i % 8 == 1 else 57)
    b.drop_noise(1, vel=96)
    if last == "fill":
        fill(b, bars, "roll", 0.9)
