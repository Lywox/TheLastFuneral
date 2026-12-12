# Riverhill recording credits

The contributors below released the source recordings under [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The compositions, edits and combinations for The Last Funeral are specific to this game. These credits describe the source recordings, without making any licensing claim about the game itself.

| Recording and contributor | Keys in the sample bank |
|---|---|
| [Mechanical Sounds](https://opengameart.org/content/mechanical-sounds) by Brian MacIntosh (BMacZero) | clank1, lightclunk1–2, mechanical1–2, rattle1, typewriter, squeakyclick2 |
| [Book Flip Sounds](https://opengameart.org/content/book-flip-sounds) by Voltiment555 | BookFlip8, BookFlip11 |
| [Scorcher’s Foley Sounds](https://opengameart.org/content/scorchers-foley-sounds) by scorcher24 | paper_rustling |
| [Sound Effects Pack](https://opengameart.org/content/sound-effects-pack) by OwlishMedia | grass1–4, hard1–4, garden, clock, cloth, breath |
| [Door Open, Door Close Set](https://opengameart.org/content/door-open-door-close-set) by qubodup | Open03, Open04, Open07, Close03, Close08, Close09 |
| [Steps in wood floor](https://opengameart.org/content/steps-in-wood-floor) by mikeask | floor |
| [Footsteps](https://opengameart.org/content/footsteps-0) by GboxMikeFozzy | concrete1–6 |
| [Different Steps on Wood, Stone, Leaves, Gravel and Mud](https://opengameart.org/content/different-steps-on-wood-stone-leaves-gravel-and-mud) by TinyWorlds | wood01–03, leaves01, gravel, mud02 |
| [Water Splash and Sand Footsteps](https://opengameart.org/content/water-splash-and-sand-footsteps) by [Peludo](https://rnan.itch.io) | water |
| [Crow](https://opengameart.org/content/crow) by fvcalderan, a performed crow call | crow_0 |
| [Do You Remember Laughter?](https://opengameart.org/content/do-you-remember-laughter) by Supergeek | laugh |
| [VSCO 2 Community Edition](https://versilian-studios.com/vsco-community/) by Versilian Studios, [sample repository](https://github.com/sgossner/VSCO-2-CE/tree/440300901dfe9275fd84e0b7763af1f8443ae62e) | p10, p16, p22, p28 (upright piano), c40–60 (bowed cellos), z43–53 (pizzicato cellos), h45–65 (harp), o51 and o63 (quiet organ), bell (Nepalese bell) |

## How the recordings were edited

[Takes.json](Takes.json) lists each key with the source file name or archive member, start in seconds, maximum excerpt length in seconds, high-pass cutoff in Hz and SHA-256 of the original audio file before processing. For archives the hash identifies the individual extracted recording.

The excerpts in Takes.npz were filtered with two-pole high-pass and 9.2 kHz low-pass filters, converted to mono at 24 kHz, peak-normalized and stored as signed 16-bit PCM. The game ships rendered clips. The bank stays outside Unity’s Assets folder.

[render.py](render.py) trims, layers, filters, tunes and mixes the performances. [riverhill.py](riverhill.py) arranges the instrumental samples into an original chamber score. See [Levels.md](Levels.md) for the peak and RMS of each game clip.
