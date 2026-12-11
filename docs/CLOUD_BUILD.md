# Cloud Build (GitHub Actions)

This builds the APK in the cloud (no local Unity needed).

## 1) Create a GitHub repo and push
From a machine with Git installed (or GitHub Desktop):

```powershell
cd C:\Users\Vader\nepal-yeti-run
git init
git add .
git commit -m "Initial Nepal Yeti Run project"
git branch -M main
git remote add origin https://github.com/<YOUR_USER>/<YOUR_REPO>.git
git push -u origin main
```

If this PC has no Git, upload the folder via GitHub Desktop or the GitHub web "upload files" (include hidden `.github` folder).

## 2) Add Unity license secrets (repo Settings > Secrets and variables > Actions)
Required by GameCI Unity builder:
- `UNITY_LICENSE` - contents of your Unity license file (`.ulf`)
- `UNITY_EMAIL` - Unity account email
- `UNITY_PASSWORD` - Unity account password

How to get `UNITY_LICENSE` (one-time):
- Use GameCI activation: https://game.ci/docs/github/activation
- Or run the GameCI activation workflow locally/online to generate a `.ulf`, then paste its full contents into the `UNITY_LICENSE` secret.

## 3) Run the build
- GitHub repo > Actions > **Android Build** > **Run workflow**
- When finished, download the `NepalYetiRun-APK` artifact (contains the `.apk`).

## Notes
- Workflow: `.github/workflows/android-build.yml`
- Build method: `NepalYetiRun.Editor.BuildUtility.BuildAndroid` (auto-creates scenes/placeholders before build)
- This produces a debug-style APK (no release keystore). For Play Store release, add a keystore as GitHub secrets and configure signing in Unity/CI.
- The CI runner does the Unity/Android SDK work; your local Windows version is not a blocker for cloud builds.
