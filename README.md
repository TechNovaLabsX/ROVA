# ROVA Studio

![ROVA Studio logo](docs/branding/rova-studio-logo.jpg)

An original 3D open-world driving and exploration game in development. The long-term plan is a large connected world with multiple distinct cities. All prototype geometry and game code are original; no existing game map, model, character, or other asset is included.

## Current milestone: Harbor District source

The first district defines a 200 m waterfront road grid, a drivable vehicle, a chase camera and an ordered pickup/drop-off route. The district art is procedural prototype geometry. The driving core and delivery test harness are separate from Unity so the game rules can be checked independently.

**Build status:** Unity Play Mode, a compiled Android APK, and an Android run have not yet been verified. The repository does not currently offer a game download or gameplay screenshot.

## Unity setup

1. Open `unity/` in Unity 6.0 with the Built-In Render Pipeline. The project records editor version 6000.0.40f1.
2. In Project Settings → Player, use the old Input Manager or Both for Active Input Handling. Allow Unity to restart if the setting changes.
3. Choose **ROVA Studio → Create or Open Harbor District**. Unity will write the scene to `Assets/Scenes/`. Press Play to attempt a local run.
4. Use WASD or the arrow keys, and Space to brake. Stop near the beacon to pick up the parcel, then deliver it at the eastern quay. R restarts the route. Mobile touch controls are implemented but still need device testing.

## Checks and Android

Run `dotnet run --project qa/RovaSmoke.csproj --configuration Release` with .NET 8 to check the CPU-only driving and delivery rules. A pass is not a Unity or Android build.

For Android, add Android Build Support, the SDK/NDK and OpenJDK through Unity Hub. Open the project with Android active, create the scene, and use Unity Build Profiles or the optional editor method `RovaStudio.Editor.MakeAndroidPreview.Build` to attempt a development APK. Install on a separate test device only after a successful build. This project does not set app-store credentials or publish an APK.
