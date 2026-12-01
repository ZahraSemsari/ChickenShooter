# Final HW3 test results

Unity Editor 6000.6.3f1 compiled the completed project and ran the Editor-side asset checks and the actual Play Mode campaign checks in a copy of the existing project. All 56 changed or added non-metadata Unity files matched the tested copy byte-for-byte. The isolated JSON file was under the validation project's Library/HW3-tests directory.

- Editor checks: PASS. Four enabled scenes opened. Missing script checks, round counts, boss and music references, wave prefabs, pooled food, parallax and audio cue references passed.
- Actual Play Mode: 43 passed, 0 failed. No C# compiler error, Unity shader compiler error, or NullReferenceException recorded in the passing log.
- Build/package: no standalone output was generated.

Entry point: Assets/Editor/FinalEditorChecks.cs / FinalEditorChecks.Run, via the Unity Editor executable with -batchmode -executeMethod FinalEditorChecks.Run and an editor log path. Use an isolated copy. Leave off -quit because the runner exits with a status code after the Play Mode checks.

Earlier attempts exposed startup assembly reloads interrupting UI callbacks, editor input focus affecting the synthetic keyboard, and test assertions that assumed no incidental combat score or pickups. The runner now waits for import/reload, routes synthetic input to Game View, checks score deltas and compares the state at the scene boundary. The final test uses a real Unity process, colliders, Input System, events, pooled objects, view models and scene loading. It invokes UI callbacks directly and advances rounds by damaging targets rather than simulating a human playthrough. It does not assess the subjective visual/audio result or physical mouse input.

## Passing Play Mode checks

- Menu and missing-save Continue
- Volume slider updates saved master setting
- Stage music, exhaust and both parallax layers connected
- Movement from synthetic D (2.47)
- Held Space fires repeated volleys
- Trigger weapon upgrade
- Food collision and pooling
- Food meter grants bomb
- Egg hit, downgrade and invulnerability
- HUD life icons update after damage
- Pause overlay
- Resume button
- Isolated checkpoint write
- Continue enabled
- Continue restores every statistic and round
- Game Over immediately writes retry checkpoint
- Retry in current stage
- New Game resets run
- Stats persist at stage start 1
- Automatic round checkpoint 1
- Boss gate after last ordinary wave 1
- Barrage projectiles and dive 1
- Boss bomb percentage and egg clear 1
- Rage and minions 1
- Bomb clears summoned chickens 1
- Stats persist at stage start 2
- Automatic round checkpoint 2
- Boss gate after last ordinary wave 2
- Barrage projectiles and dive 2
- Boss bomb percentage and egg clear 2
- Rage and minions 2
- Bomb clears summoned chickens 2
- Stats persist at stage start 3
- Automatic round checkpoint 3
- Boss gate after last ordinary wave 3
- Barrage projectiles and dive 3
- Boss bomb percentage and egg clear 3
- Rage and minions 3
- Bomb clears summoned chickens 3
- All 22 round starts
- Victory, persistent score and checkpoint reset
- Malformed JSON rejected
- Invalid checkpoint rejected
