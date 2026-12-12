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
