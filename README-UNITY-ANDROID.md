# ECHOES OF TOMORROW — Unity Android build foundation

This repository is being prepared for a Unity 6 (URP) Android build.

## Current status
- GitHub Actions workflow is a starter pipeline, not a completed game build.
- A valid Unity project, scenes, assets, Android Player settings, and a Unity Personal/Pro license activation file are still required.
- The workflow expects the GitHub Actions secret `UNITY_LICENSE`.
- No APK is produced until the workflow completes successfully.

## Android build
The workflow targets Android and requests an APK artifact. After a successful run, download the artifact from the Actions run page.

## Local project requirement
Place the complete Unity project at the repository root, including `Assets/`, `Packages/manifest.json`, and `ProjectSettings/`. Do not commit Library or Temp folders.

## Important
The current source files are a foundation only. They have not yet been compiled in Unity or tested on an Android device.
