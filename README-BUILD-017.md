# ECHOES OF TOMORROW — Build 017

## Included
- Unity 6 project skeleton and package manifest.
- Procedurally generated Silent Capital blockout with Research Facility 07, abandoned towers, boulevard, transit trench and signal mast.
- Third-person explorer controller.
- Android touch movement/look zones and on-screen Echo Scan control.
- Six Echo Lens memory collectibles and basic terminal interaction.
- Editor build entrypoint that creates the initial scene and packages an Android APK.

## Android build pipeline
GitHub Actions uses GameCI Unity Builder. The repository must have a GitHub Actions secret named `UNITY_LICENSE` containing a valid activated Unity license file. The workflow creates an APK artifact if Unity compilation and Android packaging succeed.

## Honest status
This is an early playable prototype/blockout, not a finished AAA game. Visuals use Unity primitives and procedural materials. It has not been device-tested. A successful cloud build is still required before an APK can be called available.
