## House Calls · 0.12.0

Two original project skills are tracked and validated with the local skill creator. [House calls](.agents/skills/riverhill-house-calls/SKILL.md) covers repeat work, host authority and recovery. [Props](.agents/skills/riverhill-props/SKILL.md) covers Blender sources and playable dimensions. [Work orders](Docs/Handoff/09_HOUSE_CALLS.md) record their use. No third-party package was added for this iteration.

# Gameplay review • Unity 6000.3.5f2

Checked the Git trees of the six requested repositories. Staged the shortlisted text and helper sources outside the skill directory. Inspected paths, file modes, licenses, agent metadata, script imports, writes, process/network operations and compatibility with a Windows Unity NGO game. No third-party code was run. Used the local installer with pinned commits. Verified downloaded files against the reviewed Git blobs. Only Markdown, YAML, TSV and license text were added. [Per-file digests and exact revisions](Docs/SkillReview.json) cover these additions separately from the baseline CLI lock. The shared Apache license covers the existing and added awesome-gamedev skills. MIT notices travel with the other skills.

| Source | Decision and use |
|---|---|
| [qiuaoru-coder](https://github.com/qiuaoru-coder/game-design-agent-skills) | Loaded gameplay-mechanism-designer and game-design-reality-check to compare three chains and separate behavior from assumptions. |
| [gamedev-skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills) | Added audio-design and game-ai for pooled sound, hearing, interruption and recovery. Reused game-feel, level-design, performance-optimization, prototype-fast, unity-input-system and unity-physics. The Unity build, physics and input skills already matched this engine. |
| [bindaksu](https://github.com/bindaksu/gamedev-skills) | Loaded gamedev-netcode-engineer and gamedev-qa-verifier for authority, stale commands, conditional test builds and regression checks. Mobile store sections are outside the project. |
| [jamescockburn47](https://github.com/jamescockburn47/game-development-skills) | Reviewed evidence-led design, report generators and JS assets. The helpers write HTML, JSON and hashes. No top-level redistribution license found. Kept outside the project skills. |
| [jammyfu](https://github.com/jammyfu/open-game-skills) | Loaded balance-design for revisioned comparisons and guardrails. |
| [sbenson2](https://github.com/sbenson2/game-development) | Inspected general guidance, multiplayer reference and source-index script. Overlaps the selected focused packages, so left out. |

# Tooling and skills

The installed Unity plugin 0.1.10-beta exposes using-unity. Consulted new-unity-project.md, unity-cli.md, unity-package-management.md, unity-pipeline.md, craft-game-floors.md, urp-postprocessing.md and build-multiplayer-game.md under its references. Used the existing plugin instead of installing the same skills twice. The resolved NGO documentation included networkobject.md, networkvariable.md, networktransform.md, rpc.md and physics.md. The game reuses the template's NGO ownership and Input System rather than running an online account flow.

Repository skills were installed with the skills CLI for Codex. See skills-lock.json for sources and .agents/skills/LICENSE for redistribution.

| Skill | Use |
|---|---|
| game-jam, prototype-fast, game-docs | Fixed five-minute loop, one map, functional baseline and testable rules |
| unity-csharp-scripting | Scene lifecycle, script placement, GUID and compiler checks |
| unity-input-system | PlayerInput actions, mouse and keyboard gating |
| unity-physics | CharacterController movement, Rigidbody host simulation and trigger distances |
| unity-build-pipeline | Scripted Windows target, gated build report and conditional QA |
| performance-optimization, level-design, game-feel | Combined scenery, clear carrying lanes, event-driven feedback |

Local skills include gamedev-pipeline, blender-game-kit and unity-editor-bridge. Used Blender background exports and editor automation. No additional Coplay server was installed. OpenAI's archived skills catalog and the Unity skill repository were inspected for installation guidance. No dedicated GameDev Unity jam-specific network debugger was assumed. Compilation, editor output, rule tests and two-process checks are used for debugging.
