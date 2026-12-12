# The Riverhill score and effects

All 81 mono 24 kHz PCM files are original synthesis for this game. The character sounds use pitched oscillators and noise shaped by vowel resonances. No external samples, recordings or voice models are required. Python 3 and NumPy 2.5.5 reproduce the clips and Levels.md.

    python -B Tools/Media/render.py
    python -B Tools/Media/verify.py

The original waltz and four alternate arrangements use the same 16 bars at 90 BPM. Heartbeats and sustained strings build suspense, plucked strings accompany the chase, a dancing reed line plays during chaos and organ chords carry the ceremony. Victory and defeat have dedicated eight-second loops. The first downbeat of all tracks is scheduled on one DSP sample. Each track stays in time through crossfades. An exterior loop carries wind and trees. A separate fire and draft loop takes over indoors.

## Unity integration

- Call `NightAudio.Begin()` when the menu camera has a listener. Batch mode skips playback.
- Call `NightAudio.UpdateMix(mood, listenerPosition, indoors)` each frame. Modes are waltz, suspense, chase, chaos, ceremony, win and lose. The exterior schedules a crow at a changing position every 13 to 25 seconds.
- Use `NightAudio.Levels(master,music,sfx)` with gains from 0 to 1. SFX includes ambience. `NightAudio.Mute(bool)` changes all channels immediately. Preserve settings in the caller.
- Use `NightAudio.Play(cue)` for local UI and results. Use `NightAudio.At(cue,point)` for positional interactions. Both use the 16-source pool. Four voices are reserved for local sounds. Footsteps cannot interrupt another playing sound.
- Request a bank by its base name, such as `stepMud`, `stepStone`, `stepWood`, `boneStep`, `rattle`, `creak`, `door`, `laugh`, `guest`, `panic` or `crow`. Variations never repeat immediately. Single effects in Levels.md use the exact name.

The verifier checks unique GUIDs and audio hashes, exact loop durations, seam continuity and levels. NightAudio.cs also compiles offline against Unity 6000.3.5f2 CoreModule, AudioModule and netstandard 2.1. Verify spatial orientation, transitions and volume sliders in a standalone Windows session.

## Riverhill gameplay capture

Run the QA player in a visible window with -parishHost -four -film and three other QA players with -parishJoin -four on this computer. Wait for the host to finish its menu recording before joining. The host writes numbered JPEGs to Frames in its working directory. Use EvidenceLocal as working directory. The cut uses FFmpeg and the Windows Georgia Bold font. Frame indices depend on hardware. For the included four-player recording the command from the repo root was

    python Tools/Media/cut.py 10-118 208-300 301-409 1010-1179 480-624 630-753 2220-2392 1185-1310

The edit combines different burials and remixes the game's music and cues. No desktop recording is used.
