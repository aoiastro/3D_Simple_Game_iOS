# 3D_Simple_Game

Unity 6 URP 3D mobile walking prototype.

## Gameplay

- The scene bootstraps a small walkable terrain at runtime.
- Move with the on-screen joystick.
- Jump with the on-screen button.
- Drag on the empty right side of the screen to rotate the camera.

## Unsigned IPA for AltStore

The workflow at `.github/workflows/ios-unsigned-altstore.yml` builds an unsigned iOS app bundle with GameCI, packages it as `3D_Simple_Game-unsigned.ipa`, and uploads it as a GitHub Actions artifact.

Configure these repository secrets before running the workflow:

- `UNITY_LICENSE`
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

Run the workflow manually from GitHub Actions, download the artifact, then import the IPA into AltStore. AltStore will sign it during installation with your Apple ID.
