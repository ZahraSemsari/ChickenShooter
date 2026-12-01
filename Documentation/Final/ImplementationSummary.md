# HW3 implementation summary

The existing Unity project and Part 1 gameplay were retained. MainMenu and the three gameplay scenes use their original scene assets and 5/7/10 ordinary wave lists.

| Area | Changes |
|---|---|
| Data and flow | LevelDataSO holds a stage boss prefab and music. SceneFlow runs the existing wave loop and gates the last numbered round on the boss encounter. Successful stage completion writes the next stage checkpoint. Final defeat of the Galactic Emperor displays Victory and deletes the checkpoint. |
| Bosses | Three prefabs use StageBoss with title, art, HP, projectile spread and movement tuning. The FSM enters the arena, alternates egg barrage and dive volleys, then enrages below 30% HP, firing faster and summoning chickens. Bombs clear existing eggs and chickens and deal 18% of boss maximum HP. |
| Rewards | Food dropped by defeated chickens uses the existing pool. Each pickup awards 25 points. Collecting ten resets the meter and grants a bomb. |
| Checkpoints | Versioned JSON in Application.persistentDataPath/savegame.json, written through a temporary file. Checkpoint stores level, zero-based wave, lives, score, bombs, weapon level and food progress. Continue restores those values. Defeat writes wave zero of the current stage with three lives, preserving other stats. New Game and Victory clear the previous checkpoint. |
| UI | CampaignUI supplies an event-driven HUD with ship life icons, boss health and phase, New Game, Continue, master volume, Exit, Escape pause, Resume, Main Menu, Retry and Victory. Pause offers neither manual save nor round restart. |
| Presentation | Scene-local background layers scroll at different speeds. Distinct stage panoramas, chicken and boss sprites, exhaust, feather and egg bursts, bomb shockwave and shake, URP bloom and a shader-based white hit flash are connected. A music clip is assigned per stage, and audio cues are routed from combat and pickups. |

Modified scenes: MainMenu, Level1, Level2, Level3. Modified data: all three LevelDataSO instances. Modified prefabs: three existing chicken prefabs, Asteroid and LaserBullet. Added prefabs: Boss_Level1, Boss_Level2, Boss_Level3 and Food. Assets/Art/Final contains the added sprite, panorama, particle-support material, shader and audio assets. Runtime changes are under Assets/Scripts and the Unity check entry point is Assets/Editor/FinalEditorChecks.cs.

Sources: existing Kenney Space Shooter Remastered art and the reused Laser/Pickup effects are from https://www.kenney.nl/assets/space-shooter-redux (see bundled license). Added art, stage music and other audio were authored for this project. Assignment source: project-root HW3.pdf.

Submission follow-up: capture screenshots, generate the required Windows x86_64 standalone build, publish the repository if needed, include its link, and prepare and upload the assignment archive. Those steps were excluded from this task.

## Source and asset inventory

- Modified `Assets/Prefabs/Enemies/Chicken_Level1_TEMP.prefab`
- Modified `Assets/Prefabs/Enemies/Chicken_Level2_TEMP.prefab`
- Modified `Assets/Prefabs/Enemies/Chicken_Level3_TEMP.prefab`
- Modified `Assets/Prefabs/Environment/Asteroid.prefab`
- Modified `Assets/Prefabs/Weapons/Projectiles/LaserBullet.prefab`
- Modified `Assets/Scenes/Level1.unity`
- Modified `Assets/Scenes/Level2.unity`
- Modified `Assets/Scenes/Level3.unity`
- Modified `Assets/Scenes/MainMenu.unity`
- Modified `Assets/ScriptableObjects/Levels/Level1_Data.asset`
- Modified `Assets/ScriptableObjects/Levels/Level2_Data.asset`
- Modified `Assets/ScriptableObjects/Levels/Level3_Data.asset`
- Modified `Assets/Scripts/Combat/HealthTarget.cs`
- Modified `Assets/Scripts/Core/GameManager.cs`
- Modified `Assets/Scripts/Data/LevelDataSO.cs`
- Modified `Assets/Scripts/Enemies/ChickenController.cs`
- Modified `Assets/Scripts/Enemies/EggProjectile.cs`
- Modified `Assets/Scripts/Events/GameEvents.cs`
- Modified `Assets/Scripts/LevelManagement/SceneFlow.cs`
- Modified `Assets/Scripts/Pickups/WeaponGiftPickup.cs`
- Modified `Assets/Scripts/Player/PlayerCombat.cs`
- Modified `Assets/Scripts/Waves/WaveController.cs`
- Added `Assets/Art/Final/Boss1.png`
- Added `Assets/Art/Final/Boss2.png`
- Added `Assets/Art/Final/Boss3.png`
- Added `Assets/Art/Final/Chicken1.png`
- Added `Assets/Art/Final/Chicken2.png`
- Added `Assets/Art/Final/Chicken3.png`
- Added `Assets/Art/Final/ChickenChirp.wav`
- Added `Assets/Art/Final/CombatSprite.shader`
- Added `Assets/Art/Final/DamageFlash.mat`
- Added `Assets/Art/Final/Explosion.wav`
- Added `Assets/Art/Final/FarStars.png`
- Added `Assets/Art/Final/FoodDrumstick.png`
- Added `Assets/Art/Final/Laser.ogg`
- Added `Assets/Art/Final/LaserGlow.mat`
- Added `Assets/Art/Final/NearStars.png`
- Added `Assets/Art/Final/OrbitScore1.wav`
- Added `Assets/Art/Final/OrbitScore2.wav`
- Added `Assets/Art/Final/OrbitScore3.wav`
- Added `Assets/Art/Final/Pickup.ogg`
- Added `Assets/Art/Final/Stage1.png`
- Added `Assets/Art/Final/Stage2.png`
- Added `Assets/Art/Final/Stage3.png`
- Added `Assets/Editor/FinalEditorChecks.cs`
- Added `Assets/Prefabs/Enemies/Boss_Level1.prefab`
- Added `Assets/Prefabs/Enemies/Boss_Level2.prefab`
- Added `Assets/Prefabs/Enemies/Boss_Level3.prefab`
- Added `Assets/Prefabs/Weapons/Food.prefab`
- Added `Assets/Scripts/Core/RunCheckpoint.cs`
- Added `Assets/Scripts/Enemies/StageBoss.cs`
- Added `Assets/Scripts/Events/GameCue.cs`
- Added `Assets/Scripts/LevelManagement/CampaignUI.cs`
- Added `Assets/Scripts/LevelManagement/GamePresentation.cs`
- Added `Assets/Scripts/Pickups/FoodPickup.cs`
- Added `Assets/Scripts/Verification/FinalPlayChecks.cs`

Unity metadata accompanies new assets.
