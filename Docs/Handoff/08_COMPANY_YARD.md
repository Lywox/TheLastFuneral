# Company yard · 13 December 2026

The owner requested removal of all quests and a discussion before implementing new jobs. The only entry after ready-up is free exploration. The playable build has no contract choice, quest input loop, objective screen, deadline, compensation or staged win. Previous simulation helpers and historical tests remain in source for reference. Use the new `-yard` fixture. Prior mission fixtures cannot validate this branch.

Retain Riverhill, four interchangeable roles, crew readiness, equipment, costumes, voice and emotes. The current job titles are placeholders inherited from the last build. The owner chose house calls, capturing the restless dead, a coffin in the hearse, church and burial. [First assignment proposal](../SIFARIS_IDEYASI.md). The exact mechanics and four responsibilities await approval. Do not assume approval for any proposed mission.

The earlier prototype with fee recovery, live coach and last wishes was set aside locally. Its Blender props remain available as unassigned art. No new release replaces the prior Windows download.

## Verification setup

Use the QA player only, built with ParishBuild.Check and -crewBuild. Start one -parishHost and three -parishJoin processes with -four -heist -yard -batchmode -nographics. The -heist option selects the isolated QA port. It does not choose a mission. Wait for QA YARD PASS on all four clients. This test changes roles, checks the ready countdown, enters the yard, sends two obsolete quest commands and checks that no objectives, timer or catches were created. The host returns the whole crew to the lobby.

An initial visible run did not reach the host's scripted return. In the first headless run the host returned while the three guests were still asserting active play. The revised test samples guests before the host exits. Check the visible host manually if the group has trouble returning.

Retest passed in both 2-process (visible host) and 4-process (headless) configurations on one PC. The Yard frame shows an unobstructed village without objectives, countdown or mission markers. No physical LAN or real microphone test.
