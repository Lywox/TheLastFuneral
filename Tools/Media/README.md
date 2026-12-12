# The graveyard waltz

The score and effects are original for this game. No external samples, voices or music were used. Run `python Tools/Media/render.py` with Python 3 and NumPy (tested with 2.5.5) to reproduce the WAVs and Levels.md. The 16-bar loop at 90 BPM wraps note tails and reflections into the start. The renderer verifies headroom, sample continuity and finite levels.

Call `NightAudio.Begin()` once the menu camera has an AudioListener. Call `NightAudio.Play(cue)` for a local event and `NightAudio.Mute(true)` to mute both layers. The beds and effects are 2D. Batch mode skips playback. Sound starts again on the next Begin call after scene unloading. Names are case-sensitive and listed in Levels.md. Reserve waltz for the loop.

Tested offline with a Unity 6000.3.5f2 Roslyn compilation against its CoreModule, AudioModule and netstandard 2.1. In the Windows player verify the music loops, other players' interactions play once, and mute affects both layers.

## Riverhill gameplay capture

Run the QA player in a visible window with -parishHost -four -film and three other QA players with -parishJoin -four on this computer. Wait for the host to finish its menu recording before joining. The host writes numbered JPEGs to Frames in its working directory. Use EvidenceLocal as working directory. The cut uses FFmpeg and the Windows Georgia Bold font. Frame indices depend on hardware. For the included four-player recording the command from the repo root was

    python Tools/Media/cut.py 10-118 208-300 301-409 1010-1179 480-624 630-753 2220-2392 1185-1310

The edit combines different burials and remixes the game's music and cues. No desktop recording is used.
