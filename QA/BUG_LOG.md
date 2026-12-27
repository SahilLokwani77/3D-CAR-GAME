# QA Bug Log: 3D Car Game (Unity)

Found by code review and test planning. Verified by the author (Sahil Lokwani) by running the project in the Unity editor. Status values: Open, Fixed, Verified, Cannot reproduce.

| ID | Severity | Type | Title | Status |
|---|---|---|---|---|
| CAR-01 | Medium | bug | NullReferenceException spam when theRB or groundRayPoint is not assigned | Verified |
| CAR-02 | Medium | bug | Car steers while stationary and cannot steer while coasting | Verified |
| CAR-03 | Medium | bug | maxSpeed is declared and documented as a speed cap but never enforced | Verified |
| CAR-04 | Low | bug | Repository contains Unity build/cache folders and has an empty .gitignore | Fixed (separate PR) |
| CAR-05 | Low | documentation | README: Unity version mismatch and missing instruction for which scene to open | Fixed |

## CAR-01: NullReferenceException spam when theRB or groundRayPoint is not assigned

- **Severity:** Medium
- **Type:** bug
- **Status:** Verified
- **Verification:** Manual run in the Unity editor (TC-CAR-14).
- **Found by:** Code review: `Start()` dereferences `theRB` and `FixedUpdate()` dereferences `groundRayPoint` every physics step; README requires assigning them manually.

**Steps to reproduce**

1. Open `Assets/Scenes/Track.unity`.
2. Select the car object and clear the `groundRayPoint` field.
3. Press Play and watch the Console.

**Expected:** One clear error message and the script disables itself.

**Actual:** A NullReferenceException on every FixedUpdate.

**Proposed fix:** Validate both references in `Start()`, log a descriptive error and set `enabled = false`.

## CAR-02: Car steers while stationary and cannot steer while coasting

- **Severity:** Medium
- **Type:** bug
- **Status:** Verified
- **Verification:** Manual run in the Unity editor (TC-CAR-05, 06, 07).
- **Found by:** Code review: steering in `Update()` is multiplied by `Input.GetAxis("Vertical")` (throttle input), not by vehicle speed.

**Steps to reproduce**

A) Hold W + A while the car is pressed against a wall (speed near 0).
B) Drive at speed, release W and keep holding A.

**Expected:** A) No rotation without forward speed. B) Steering still works while coasting.

**Actual:** A) Car rotates in place at `turnStrength` degrees/s. B) No steering once W is released.

**Proposed fix:** Scale steering by signed forward speed: `Mathf.Clamp(Vector3.Dot(velocity, forward) / minSpeedToTurn, -1, 1)`. This also reverses steering automatically when rolling backwards.

## CAR-03: maxSpeed is declared and documented as a speed cap but never enforced

- **Severity:** Medium
- **Type:** bug
- **Status:** Verified
- **Verification:** Manual run in the Unity editor (TC-CAR-11, 12).
- **Found by:** Code review: the identifier `maxSpeed` appears only in its declaration. Scene values (Track.unity): mass 70, drag 3, forwardAccel 8 (8000 N), so terminal speed is roughly 8000 / (70 x 3) = 38 m/s, below 50, which hides the bug at default settings. Above forwardAccel of about 10.5 the car exceeds 50.

**Steps to reproduce**

1. Set `forwardAccel` to 20 in the Inspector.
2. Add `Debug.Log(theRB.velocity.magnitude)` temporarily.
3. Hold W on a long flat straight.

**Expected:** Speed never exceeds `maxSpeed` (50).

**Actual:** Speed rises above 50.

**Proposed fix:** Clamp `theRB.velocity` to `maxSpeed` while grounded.

## CAR-04: Repository contains Unity build/cache folders and has an empty .gitignore

- **Severity:** Low
- **Type:** bug
- **Status:** Fixed (separate PR)
- **Found by:** Repository tree: `Library/` (~12,900 files), `obj/`, `.vs/`, `Logs/` and `UserSettings/` are committed; `.gitignore` is 0 bytes; repo is hundreds of MB.

**Steps to reproduce**

1. Clone the repository.
2. Check clone size and folder list.

**Expected:** Only Assets, Packages and ProjectSettings (plus solution files if wanted) are tracked.

**Actual:** Large clone with generated files.

**Proposed fix:** Use the standard Unity .gitignore, then `git rm -r --cached Library obj .vs Logs UserSettings` and commit. History keeps the old files; creating a fresh repository gives a truly small clone.

## CAR-05: README: Unity version mismatch and missing instruction for which scene to open

- **Severity:** Low
- **Type:** documentation
- **Status:** Fixed
- **Verification:** README reviewed after the edit.
- **Found by:** ProjectSettings/ProjectVersion.txt says Unity 2019.3.9f1 while README recommends 2021.3 LTS or later; the only scene with `CarController` attached is `Assets/Scenes/Track.unity`, which the README never mentions.

**Steps to reproduce**

1. Read README Setup.
2. Compare with ProjectVersion.txt and the Scenes folder.

**Expected:** README states the project Unity version and the scene to open.

**Actual:** Version mismatch and no scene instruction.

**Proposed fix:** Update README: "Made with Unity 2019.3.9f1. Open Assets/Scenes/Track.unity and press Play."

## Enhancements (not counted as bugs)

- Camera follow script
- Lap timer and checkpoints
- Surface-based grip (ice, sand, asphalt)

## Checked, no issue found

- Rigidbody interpolation is enabled in `Track.unity` (m_Interpolate: 2), so no visual jitter is expected from `transform.position = theRB.transform.position`. Not tested (TC-CAR-16).
