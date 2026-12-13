# Odd Jobs test records

Selected markers from one Windows machine. For setup, caveats and reproduction see the [test report](TEST_RESULTS.md).

## Unity rule coverage

```text
ODD JOBS PASS 36 layouts / 7 chapters / late cue / tips / bank / save / replay
HEIST RULES PASS both exits / theft / snare / rescue / shriek / restart
PACT RULES PASS bytes=1112
PARISH LONG NIGHT PASS 9 plots / 9 sites / 3 jobs / reset
PARISH RELAY RULES PASS
PARISH RULES PASS
PARISH BUILD Succeeded 149842759 bytes
Exiting batchmode successfully now!
```

## Release

```text
ODD JOBS PASS 36 layouts / 7 chapters / late cue / tips / bank / save / replay
HEIST RULES PASS both exits / theft / snare / rescue / shriek / restart
PACT RULES PASS bytes=1112
PARISH LONG NIGHT PASS 9 plots / 9 sites / 3 jobs / reset
PARISH RELAY RULES PASS
PARISH RULES PASS
PARISH BUILD Succeeded 149787048 bytes
Exiting batchmode successfully now!
```

## Walking probe build

```text
ODD JOBS PASS 36 layouts / 7 chapters / late cue / tips / bank / save / replay
HEIST RULES PASS both exits / theft / snare / rescue / shriek / restart
PACT RULES PASS bytes=1112
PARISH LONG NIGHT PASS 9 plots / 9 sites / 3 jobs / reset
PARISH RELAY RULES PASS
PARISH RULES PASS
PARISH BUILD Succeeded 149849758 bytes
Exiting batchmode successfully now!
```

## Solo

```text
PARISH ROUTES 19/19
QA HEIST START 0
QA SHRIEK HIT PASS
QA SHRIEK DODGE PASS
QA SHRIEK INTERRUPT PASS
QA THREE LIDS PASS
QA PORTRAITS PASS
QA DROP / DECOY / DASH PASS
QA REHEARSAL PASS 0
QA PLOT 0 dig=100 fill=100 keyUps=0 target=(, 0)
QA PLOT 1 dig=100 fill=100 keyUps=0 target=(, 0)
QA PLOT 2 dig=100 fill=100 keyUps=0 target=(, 0)
QA PUMPKIN PASS 3 goals / fees 90
QA HEIST THREE BURIALS PASS
QA SEVEN CHAPTERS PASS
QA HEIST WIN seal=0
QA HEIST RESTART PASS
```

## Pair host

```text
QA SWAP PASS
QA READY CANCEL PASS
PARISH ROUTES 19/19
QA ALL READY START 2
QA HEIST START 0
QA SHRIEK HIT PASS
QA SHRIEK DODGE PASS
QA SHRIEK INTERRUPT PASS
QA THREE LIDS PASS
QA PORTRAITS PASS
QA LIGHT PASS / COLLECTOR / RESCUE PASS
QA REHEARSAL PASS 0
QA PUMPKIN PASS 3 goals / fees 110
QA HEIST THREE BURIALS PASS
QA SEVEN CHAPTERS PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Pair guest

```text
QA SWAP PASS
PARISH ROUTES 19/19
QA ALL READY START 2
QA HEIST START 1
QA GUEST RECOVERED PASS
QA REHEARSAL PASS 1
QA SEVEN CHAPTERS PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Four, process 0

```text
QA SWAP PASS
QA LOBBY EMOTES PASS
QA READY CANCEL PASS
PARISH ROUTES 19/19
QA ALL READY START 4
QA HEIST START 0
QA SHRIEK HIT PASS
QA SHRIEK DODGE PASS
QA SHRIEK INTERRUPT PASS
QA THREE LIDS PASS
QA PORTRAITS PASS
QA LIGHT PASS / COLLECTOR / RESCUE PASS
QA REHEARSAL PASS 0
QA PLOT 0 dig=100 fill=100 keyUps=0 target=(, 0)
QA PLOT 1 dig=100 fill=100 keyUps=0 target=(, 0)
QA PLOT 2 dig=100 fill=100 keyUps=0 target=(, 0)
QA PUMPKIN PASS 3 goals / fees 120
QA HEIST THREE BURIALS PASS
QA HEIST FPS 59.9 1600x900 64.35s
QA SEVEN CHAPTERS PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Four, process 1

```text
QA SWAP PASS
QA LOBBY EMOTES PASS
PARISH ROUTES 19/19
QA ALL READY START 4
QA HEIST START 1
QA PHOTOBOMB PASS
QA GUEST RECOVERED PASS
QA REHEARSAL PASS 1
QA SEVEN CHAPTERS PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Four, process 2

```text
QA SWAP PASS
QA LOBBY EMOTES PASS
PARISH ROUTES 19/19
QA ALL READY START 4
QA HEIST START 2
QA SEVEN CHAPTERS PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Four, process 3

```text
QA SWAP PASS
QA LOBBY EMOTES PASS
PARISH ROUTES 19/19
QA ALL READY START 4
QA HEIST START 3
QA SEVEN CHAPTERS PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Short route host

```text
QA SWAP PASS
QA READY CANCEL PASS
PARISH ROUTES 19/19
QA ALL READY START 2
QA HEIST START 0
QA SHRIEK HIT PASS
QA SHRIEK DODGE PASS
QA SHRIEK INTERRUPT PASS
QA THREE LIDS PASS
QA LIGHT PASS / COLLECTOR / RESCUE PASS
QA PLOT 0 dig=100 fill=100 keyUps=0 target=(, 0)
QA PLOT 1 dig=100 fill=100 keyUps=0 target=(, 0)
QA PLOT 2 dig=100 fill=100 keyUps=0 target=(, 0)
QA HEIST THREE BURIALS PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Short route guest

```text
QA SWAP PASS
PARISH ROUTES 19/19
QA ALL READY START 2
QA HEIST START 1
QA GUEST RECOVERED PASS
QA HEIST WIN seal=1
QA HEIST RESTART PASS
```

## Walk A

```text
PARISH ROUTES 19/19
FIELD 0.0s 0.0m suspicion=0 start mode 7 role 3 pos (-3.00, 1.08, -10.00) clock 1320
FIELD 0.7s 0.0m suspicion=0 map True
FIELD 1.5s 0.0m suspicion=0 picker 2
FIELD 2.2s 0.0m suspicion=0 follow True
FIELD 2.7s 0.0m suspicion=0 chapter 1
FIELD 2.7s 0.0m suspicion=0 pos (-3.00, 1.08, -10.00) dir (0.00, 0.00, 1.00) object 2 d=9.5 turn=52.6 held=-1 action=(, 0)
FIELD 4.0s 4.9m suspicion=0 caught 1 lids 0 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 4.5s 7.8m suspicion=0 caught 1 lids 1 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 5.6s 15.7m suspicion=0 caught 2 lids 1 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 6.0s 17.1m suspicion=0 pos (-3.85, 1.08, -3.06) dir (-0.51, 0.00, -0.86) object 0 d=2.3 turn=-0.1 held=-1 action=(place, 0)
FIELD 6.1s 17.6m suspicion=0 caught 2 lids 2 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 7.3s 27.6m suspicion=0 caught 3 lids 2 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 8.9s 37.2m suspicion=0 chapter 2
FIELD 8.9s 37.2m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 1 progress 0
FIELD 12.0s 54.8m suspicion=0 pos (-0.15, 1.08, -20.84) dir (0.00, 0.00, -1.00) object 1 d=9.2 turn=-0.7 held=-1 action=(, 0)
FIELD 12.6s 59.4m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 1 progress 2
FIELD 16.4s 79.0m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 1 progress 3
FIELD 18.0s 93.2m suspicion=0 pos (21.92, 1.08, -12.55) dir (0.11, 0.00, 0.99) object 2 d=28.7 turn=-0.1 held=-1 action=(, 0)
FIELD 21.8s 117.5m suspicion=0 chapter 3
FIELD 21.8s 117.5m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 24.0s 132.5m suspicion=0 pos (30.20, 1.22, -3.51) dir (0.00, 0.00, -1.00) object 2 d=18.5 turn=0.6 held=-1 action=(, 0)
FIELD 30.0s 176.9m suspicion=0 pos (6.94, 1.08, -5.91) dir (-0.91, 0.00, 0.43) object 2 d=2.1 turn=-0.1 held=-1 action=(, 0)
FIELD 30.1s 177.3m suspicion=0 caught 3 lids 3 lights 1 buried 0 tags 0 job 0 progress 0
FIELD 36.0s 225.2m suspicion=0 pos (-9.10, 1.08, -10.56) dir (0.85, 0.00, 0.52) object 1 d=10.7 turn=0.1 held=-1 action=(, 0)
FIELD 37.5s 234.1m suspicion=0 caught 3 lids 3 lights 2 buried 0 tags 0 job 0 progress 0
FIELD 42.0s 270.6m suspicion=0 pos (-1.36, 1.08, -34.86) dir (-0.30, 0.00, 0.95) object 0 d=30.1 turn=-0.4 held=-1 action=(, 0)
FIELD 45.9s 299.6m suspicion=0 chapter 4
FIELD 45.9s 299.6m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 0
FIELD 47.1s 304.1m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 1
FIELD 48.0s 304.2m suspicion=0 pos (-1.83, 1.08, -2.80) dir (0.55, 0.00, 0.84) object -1 d=3.3 turn=0.0 held=-1 action=(, 0)
FIELD 48.6s 304.2m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 2
FIELD 50.1s 304.2m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 3
FIELD 51.6s 304.2m suspicion=0 chapter 5
FIELD 51.6s 304.2m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 0 progress 0
FIELD 54.0s 309.5m suspicion=0 pos (-3.77, 1.08, -0.69) dir (-0.73, 0.00, 0.68) object 1 d=11.3 turn=0.1 held=1 action=(, 0)
FIELD 59.6s 319.1m suspicion=0 caught 3 lids 3 lights 3 buried 1 tags 0 job 0 progress 0
FIELD 60.0s 319.4m suspicion=0 pos (-10.39, 1.84, 5.97) dir (0.71, 0.00, -0.70) object 0 d=12.2 turn=0.8 held=-1 action=(, 0)
FIELD 66.0s 355.1m suspicion=0 pos (18.56, 1.08, -4.83) dir (0.84, 0.00, -0.54) object 0 d=4.1 turn=-0.3 held=0 action=(, 0)
FIELD 70.1s 357.4m suspicion=0 caught 3 lids 3 lights 3 buried 2 tags 0 job 0 progress 0
FIELD 72.0s 369.7m suspicion=0 pos (9.76, 1.08, -4.20) dir (-0.99, 0.00, -0.16) object 2 d=4.8 turn=-0.1 held=-1 action=(, 0)
FIELD 78.0s 387.4m suspicion=0 pos (-3.75, 1.08, 5.73) dir (-0.70, 0.00, 0.71) object 2 d=1.8 turn=0.1 held=-1 action=(bury, 2)
FIELD 79.0s 387.4m suspicion=0 chapter 6
FIELD 79.0s 387.4m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 3 progress 0
FIELD 81.4s 394.8m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 3 progress 1
FIELD 82.5s 396.0m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 3 progress 2
FIELD 83.8s 397.8m suspicion=0 chapter 7
FIELD 83.8s 397.8m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 0 progress 0
FIELD 84.0s 397.9m suspicion=0 pos (-0.80, 1.08, 1.97) dir (0.05, 0.00, 1.00) object 0 d=14.5 turn=0.0 held=-1 action=(, 0)
FIELD 90.0s 442.3m suspicion=0 pos (-0.74, 1.08, -16.76) dir (-0.08, 0.00, -1.00) object 0 d=23.2 turn=0.1 held=-1 action=(, 0)
FIELD 93.1s 464.0m suspicion=0 stop page 7 phase 2 casts 3 hits 0 captures 3 secured 3 photos 0 tips 0
```

## Walk B

```text
PARISH ROUTES 19/19
FIELD 0.0s 0.0m suspicion=0 start mode 7 role 3 pos (-3.00, 1.08, -10.00) clock 1320
FIELD 0.7s 0.0m suspicion=0 map True
FIELD 1.5s 0.0m suspicion=0 picker 2
FIELD 2.2s 0.0m suspicion=0 follow True
FIELD 2.7s 0.0m suspicion=0 chapter 1
FIELD 2.7s 0.0m suspicion=0 pos (-3.00, 1.08, -10.00) dir (0.00, 0.00, 1.00) object 0 d=7.2 turn=-14.2 held=-1 action=(, 0)
FIELD 3.8s 2.5m suspicion=0 caught 1 lids 0 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 4.2s 3.8m suspicion=0 caught 1 lids 1 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 4.9s 8.6m suspicion=0 caught 2 lids 1 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 5.5s 11.6m suspicion=0 caught 2 lids 2 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 6.0s 15.8m suspicion=0 pos (2.55, 1.08, -1.59) dir (-0.25, 0.00, 0.97) object 1 d=10.3 turn=0.2 held=-1 action=(, 0)
FIELD 6.7s 22.7m suspicion=0 caught 3 lids 2 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 8.2s 31.5m suspicion=0 chapter 2
FIELD 8.2s 31.5m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 1 progress 0
FIELD 11.1s 55.8m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 1 progress 4
FIELD 12.0s 62.2m suspicion=0 pos (14.24, 1.08, -15.41) dir (-0.98, 0.00, -0.22) object 1 d=44.7 turn=-0.1 held=-1 action=(, 0)
FIELD 16.4s 105.5m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 1 progress 6
FIELD 18.0s 119.2m suspicion=0 pos (-22.21, 1.08, -6.03) dir (0.59, 0.00, 0.81) object 0 d=56.6 turn=0.2 held=-1 action=(, 0)
FIELD 24.0s 175.0m suspicion=0 pos (8.65, 1.08, 35.98) dir (0.74, 0.00, 0.68) object 0 d=4.5 turn=0.7 held=-1 action=(, 0)
FIELD 24.4s 175.0m suspicion=0 chapter 3
FIELD 24.4s 175.0m suspicion=0 caught 3 lids 3 lights 0 buried 0 tags 0 job 0 progress 0
FIELD 30.0s 215.9m suspicion=0 pos (24.52, 1.08, 8.16) dir (-0.73, 0.00, -0.69) object 1 d=27.8 turn=-0.3 held=-1 action=(, 0)
FIELD 33.6s 242.0m suspicion=0 caught 3 lids 3 lights 1 buried 0 tags 0 job 0 progress 0
FIELD 36.0s 264.1m suspicion=0 pos (0.15, 1.08, -26.14) dir (-0.04, 0.00, -1.00) object 0 d=3.9 turn=-0.2 held=-1 action=(, 0)
FIELD 39.8s 288.5m suspicion=0 caught 3 lids 3 lights 2 buried 0 tags 0 job 0 progress 0
FIELD 42.0s 307.9m suspicion=0 pos (-1.40, 1.08, -25.08) dir (-0.08, 0.00, -1.00) object 2 d=15.0 turn=0.6 held=-1 action=(, 0)
FIELD 48.0s 353.1m suspicion=0 pos (3.68, 1.08, -7.93) dir (0.41, 0.00, 0.91) object 2 d=3.2 turn=0.2 held=-1 action=(, 0)
FIELD 48.3s 354.5m suspicion=0 chapter 4
FIELD 48.3s 354.5m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 0
FIELD 49.5s 359.0m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 1
FIELD 51.0s 359.1m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 2
FIELD 52.5s 359.1m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 2 progress 3
FIELD 54.0s 359.1m suspicion=0 chapter 5
FIELD 54.0s 359.1m suspicion=0 caught 3 lids 3 lights 3 buried 0 tags 0 job 0 progress 0
FIELD 54.0s 359.1m suspicion=0 pos (1.82, 1.08, -2.80) dir (-0.63, 0.00, 0.78) object 1 d=2.9 turn=-101.3 held=-1 action=(, 0)
FIELD 60.0s 370.5m suspicion=0 pos (-4.25, 1.08, 5.42) dir (-0.43, 0.00, 0.90) object 1 d=1.7 turn=0.2 held=1 action=(bury, 1)
FIELD 61.3s 370.5m suspicion=0 caught 3 lids 3 lights 3 buried 1 tags 0 job 0 progress 0
FIELD 66.0s 391.3m suspicion=0 pos (3.81, 1.08, 5.68) dir (0.67, 0.00, 0.74) object 0 d=1.8 turn=-0.1 held=0 action=(dig, 0)
FIELD 69.2s 391.3m suspicion=0 caught 3 lids 3 lights 3 buried 2 tags 0 job 0 progress 0
FIELD 72.0s 406.3m suspicion=0 pos (-0.03, 1.08, -0.05) dir (-0.86, 0.00, 0.50) object 2 d=13.9 turn=0.2 held=2 action=(, 0)
FIELD 77.9s 418.4m suspicion=0 chapter 6
FIELD 77.9s 418.4m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 3 progress 0
FIELD 78.0s 418.4m suspicion=0 pos (-10.50, 1.08, 6.07) dir (-1.00, 0.00, -0.08) object -1 d=12.5 turn=-142.4 held=-1 action=(, 0)
FIELD 82.4s 432.4m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 3 progress 1
FIELD 83.7s 433.4m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 3 progress 2
FIELD 84.0s 433.8m suspicion=0 pos (-1.31, 1.08, 1.04) dir (0.58, 0.00, -0.82) object -1 d=2.2 turn=-106.7 held=-1 action=(, 0)
FIELD 87.4s 440.0m suspicion=0 chapter 7
FIELD 87.4s 440.0m suspicion=0 caught 3 lids 3 lights 3 buried 3 tags 0 job 0 progress 0
FIELD 90.0s 454.6m suspicion=0 pos (0.03, 1.08, 14.53) dir (0.02, 0.00, -1.00) object 0 d=54.5 turn=0.0 held=-1 action=(, 0)
FIELD 96.0s 504.3m suspicion=0 pos (1.45, 1.08, -35.00) dir (-0.28, 0.00, -0.96) object 0 d=5.2 turn=0.0 held=-1 action=(, 0)
FIELD 96.8s 507.6m suspicion=0 stop page 7 phase 2 casts 3 hits 0 captures 3 secured 3 photos 0 tips 0
```
