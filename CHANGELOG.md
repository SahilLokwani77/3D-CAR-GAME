# Changelog

## 2026-12-27: QA pass

### Fixed
- **CAR-01** `CarController` now checks that `theRB` and `groundRayPoint` are assigned. If not, it logs one clear error and disables itself instead of throwing a NullReferenceException every physics step.
- **CAR-02** Steering now scales with signed forward speed (`Vector3.Dot(velocity, forward)` divided by the new `minSpeedToTurn` parameter, clamped to -1..1). The car no longer turns while standing still, can steer while coasting, and steering reverses automatically when rolling backwards.
- **CAR-03** `maxSpeed` is now enforced: velocity is clamped to it while grounded. Before, the field existed but was never used.

### Verification
- Tested manually in the Unity editor: TC-CAR-05, 06, 07, 11, 12 and 14 (see `QA/TEST_CASES.md`).

### Documentation
- **CAR-05** README: states the Unity version the project was made with (2019.3.9f1), names the demo scene (`Assets/Scenes/Track.unity`), documents `minSpeedToTurn`.

### Added
- `QA/` folder with test cases and a bug log.

### Pending
- **CAR-04** Unity cache/build folders (`Library`, `obj`, `.vs`, `Logs`, `UserSettings`) are committed and `.gitignore` is empty. Fixed in a separate PR.
