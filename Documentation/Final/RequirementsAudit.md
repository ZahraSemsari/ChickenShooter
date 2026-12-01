# HW3 requirements audit

Baseline: clean Git checkout at 5f3f171e. Read all six PDF pages, including the cover, printed pages 1?5 and submission directions. The inventory covers Assets scripts, the four build scenes, sample/template scenes, serialized prefabs and data, package configuration and existing Part 1 checks.

| PDF requirement | Baseline | Supporting project evidence |
|---|---|---|
| Unity 2D, four registered scenes, 5/7/10 rounds | Complete | ProjectSettings/EditorBuildSettings.asset; Assets/Scenes/{MainMenu,Level1,Level2,Level3}.unity; Assets/ScriptableObjects/Levels/Level{1,2,3}_Data.asset |
| Theme, distinct enemies, stage difficulty | Partial | SceneFlow only sets solid colors; Chicken_Level{1,2,3}_TEMP prefabs and stage wave assets vary appearance, HP, rates, curves and dive tuning |
| Stage-specific bosses, FSM, three phases, rage below 30%, boss HUD | Missing | No boss prefab, behavior or data in Assets |
| Boss-gated transitions and victory | Incorrect for final HW3 | SceneFlow.Start transitions directly after ordinary waves and returns to menu after Level3 |
| Persistent score/lives/bombs/weapon | Complete | GameManager.Awake, SetCurrentLevel and scene initialization |
| New Input System, movement clamp, WASD/arrows, Space/X | Complete | PlayerInputActions.inputactions, PlayerController and PlayerCombat; player scene references |
| Three lives, invulnerability/blink/downgrade | Complete | PlayerCombat and GameManager.TryLoseLife; 1.5s in gameplay scenes |
| Weapon levels and gifts | Complete | Three WeaponDataSO assets, ShotPattern, LaserBullet and WeaponGift prefabs |
| Bomb stock and normal clears | Partial | PlayerCombat.UseBomb clears active chickens/eggs, but boss/boss minion handling is absent |
| Curves, formations, eggs, shootable eggs and dives | Complete | WaveController, FormationCalculator, ChickenController, EggProjectile and PlayerProjectile |
| Destructible asteroid rounds | Complete | Asteroid prefab and WaveDataSO references, one intermediate asteroid wave per stage |
| Food drops/score/meter/reward bomb | Missing | ChickenController only drops gifts; GameManager has no food progress |
| JSON checkpoint, autosave, continue, retry policy, victory reset | Missing | SceneFlow and GameManager have no disk persistence; no save service |
| Main menu with Continue, settings and Exit | Partial | SceneFlow.OnGUI only exposes New Game |
| Pause, HUD, defeat/retry and victory | Missing | No gameplay overlays or pause action; at zero lives only input is disabled |
| Level, wave and weapon ScriptableObjects | Complete foundation | Assets/Scripts/Data and Assets/ScriptableObjects |
| Pool lasers, eggs, asteroids and food | Partial | PoolService/PooledObject already used by lasers, eggs, asteroids and chickens; food absent |
| Event-driven UI/gameplay | Partial | GameEvents and PlayerCombat subscriptions exist; no HUD consumer |
| Parallax, exhaust, feathers, egg break, shockwave, shake, bloom, white damage flashes | Missing | No such scene systems; background only solid colors |
| Distinct stage music, shots, explosion, cluck, pickup sounds and volume | Missing | All LevelDataSO.backgroundMusic references null; no gameplay audio routing |
| Existing verification | Partial | Part1Smoke and Documentation/Part1/runtime-final.log cover earlier gameplay only; not evidence for full HW3 |
| Submission | Deferred by request | Windows x86_64 build, repository/link, archive, screenshots and course upload remain future submission steps; credit external assets |

Retain the 22 ordinary rounds. Each boss follows the ordinary encounter in its stage's last numbered round, so checkpoints can resume that entire round without adding a numbered round. Add scene-local presentation to the existing SceneFlow objects, use existing pool and state events, and verify in Unity with a separate checkpoint path.
