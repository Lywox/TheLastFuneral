# The Riverhill score and effects

Listen to [an 18-second preview](Preview.wav) of the foyer, menu, latch, footfalls and seal. This offline audition raises the overall gain for standalone listening. It measures −20.4 LUFS integrated with a −2.4 dB true peak.

The 90 mono 24 kHz PCM clips use [CC0 source recordings](CC0.md). Python 3 and NumPy 2.5.5 reproduce the clips, the preview and Levels.md offline using the included Takes.npz bank. Playing the game requires no additional audio software.

    python -B Tools/Media/render.py
    python -B Tools/Media/verify.py

The Midnight Register has six 32-second arrangements in D minor. Quiet upright piano and cellos open the foyer. Harp accompanies the waltz, pizzicato strings drive the chase, and organ chords carry the ceremony. Victory and defeat have individual eight-second loops. Shared downbeats and harmony keep transitions in time. The exterior uses a 12-second rural night recording. Indoors, the same night falls into the background behind the ticking of a clock.

## Unity integration

- Call `NightAudio.Begin()` when the menu camera has a listener. Batch mode skips playback.
- Call `NightAudio.UpdateMix(mood, listenerPosition, indoors)` each frame. Use `foyer` for menus and lobby. It selects indoor ambience automatically. Other modes are waltz, suspense, chase, chaos, ceremony, win and lose. The exterior schedules a crow at a changing position every 13 to 25 seconds.
- Use `NightAudio.Play(cue)` for hover, select, accept, back, paper, ready, cancel and depart. Hover waits at least 145 ms after the previous local cue. Depart briefly lowers the score. The earlier click cue remains available.
- Use `NightAudio.Levels(master,music,sfx)` with gains from 0 to 1. SFX includes ambience. `NightAudio.Mute(bool)` changes all channels immediately. Preserve settings in the caller.
- Use `NightAudio.Play(cue)` for local UI and results. Use `NightAudio.At(cue,point)` for positional interactions. Both use the 16-source pool. Four voices are reserved for local sounds. Footsteps cannot interrupt another playing sound.
- Request a bank by its base name, such as `stepMud`, `stepStone`, `stepWood`, `boneStep`, `rattle`, `creak`, `door`, `laugh`, `guest`, `panic` or `crow`. Variations never repeat immediately. Single effects in Levels.md use the exact name.

The verifier checks unique GUIDs and audio hashes, exact loop durations, seam continuity and levels. NightAudio.cs also compiles offline against Unity 6000.3.5f2 CoreModule, AudioModule and netstandard 2.1. Verify spatial orientation, transitions and volume sliders in a standalone Windows session.

## Riverhill gameplay capture

Run the QA player in a visible window with -parishHost -four -film and three other QA players with -parishJoin -four on this computer. Wait for the host to finish its menu recording before joining. The host writes numbered JPEGs to Frames in its working directory. Use EvidenceLocal as working directory. The cut uses FFmpeg and the Windows Georgia Bold font. Frame indices depend on hardware. For the included four-player recording the command from the repo root was

    python Tools/Media/cut.py 191-311 495-639 706-820 821-929 930-1048 1049-1155 1221-1345 2848-2950

The edit combines different burials and remixes the game's music and cues. No desktop recording is used.
