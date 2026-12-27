# Test Cases: 3D Car Game (Unity)

Results are for the fixed build, run manually by the author in the Unity editor. Cases marked Not run have not been executed.

| ID | Area | Steps | Expected | Result | Linked bug |
|---|---|---|---|---|---|
| TC-CAR-01 | Project setup | Open the project in Unity 2019.3.9f1, open Assets/Scenes/Track.unity | No compile errors; scene loads with the car | Not run | CAR-05 |
| TC-CAR-02 | Throttle | Press Play, hold W / Up Arrow | Car accelerates forward | Not run | - |
| TC-CAR-03 | Reverse | Hold S / Down Arrow | Car reverses, slower than forward acceleration | Not run | - |
| TC-CAR-04 | Steering at speed | Drive forward and hold A, then D | Car turns left, then right | Not run | - |
| TC-CAR-05 | Steering at standstill | Hold W + A while the car is pressed against a wall | Car does not rotate without forward speed | Pass (manual) | CAR-02 |
| TC-CAR-06 | Steering while coasting | Drive at speed, release W, hold A | Car still steers while rolling | Pass (manual) | CAR-02 |
| TC-CAR-07 | Reverse steering | Reverse and hold A | Steering direction is inverted like a real car | Pass (manual) | CAR-02 |
| TC-CAR-08 | Ground detection | Drive on the track and watch `grounded` in the Inspector (debug) | Grounded while on the track; drag applies | Not run | - |
| TC-CAR-09 | Airborne | Drive off a ledge or ramp | Extra gravity applies; car cannot steer in the air | Not run | - |
| TC-CAR-10 | Slope alignment | Drive up and over a ramp | Car body aligns to the surface normal | Not run | - |
| TC-CAR-11 | Speed cap (defaults) | Hold W on a long straight and log `theRB.velocity.magnitude` | Speed never exceeds maxSpeed (50); note the highest value reached | Pass (manual) | CAR-03 |
| TC-CAR-12 | Speed cap (high accel) | Set forwardAccel to 20 and repeat TC-CAR-11 | Speed never exceeds maxSpeed (50) | Pass (manual) | CAR-03 |
| TC-CAR-13 | Inspector tuning | Change turnStrength and dragOnGround at runtime | Handling changes accordingly | Not run | - |
| TC-CAR-14 | Missing references | Clear groundRayPoint (and separately theRB) and press Play | One clear error and the script disables itself | Pass (manual) | CAR-01 |
| TC-CAR-15 | Collision at speed | Drive at top speed into walls and track edges | Car does not pass through geometry (Collision Detection is Discrete in the scene; record the result) | Not run | - |
| TC-CAR-16 | Visual smoothness | Drive for 30 s and watch the car model | No visible jitter between the car model and the Rigidbody | Not run | - |
| TC-CAR-17 | Stability | Play for 5 minutes | No errors or repeated warnings in the Console | Not run | - |
