Part 1 implementation

Preserve PlayerController and Level1 movement settings; preserve approved Level1 wave order and existing weapon identities. No boss, food, disk persistence, full UI, audio or effects.

Phases
1. Pool lifecycle and damage contracts.
2. Input, three weapon patterns, bomb and gift pickups, player damage.
3. Curved entry, formations, eggs, dives, asteroids and round progression.
4. Configure existing assets, temporary sprites, three levels and minimal start/transition flow.
5. Compile, verify serialized references, run automated gameplay checks and document evidence.

Transient runtime state remains on instances and GameManager. Configuration remains in existing ScriptableObjects with focused additional fields. Scene-local pools are cleared on scene unload. Scene names come from LevelDataSO. Part 1 progresses after its five/seven/ten waves; no boss implementation or damage handling is included. Final completion returns to MainMenu. Zero lives disables combat until a new run; no game-over UI or retry policy.
