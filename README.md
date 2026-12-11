# ROVA Studio

![ROVA Studio logo](docs/branding/rova-studio-logo.jpg)

An original 3D open-world driving and exploration game in development. The long-term plan is a large connected world with multiple distinct cities. All prototype geometry and game code are original; no existing game map, model, character, or other asset is included.

## Current milestone: Harbor District and Ridge Heights

The prototype defines two small original 200 m road grids connected by Bay Bridge in one scene. Pick up a parcel in Harbor District, drive across the bridge without a loading screen, and drop it off in Ridge Heights. The vehicle, chase camera, and procedural scenery are prototype source. The separate test harness exercises bridge continuity, road boundaries, and the ordered delivery independently of Unity.

**Build status:** Unity Play Mode, a compiled Android APK, and an Android run have not yet been verified. The repository does not currently offer a game download or gameplay screenshot.

The on-screen delivery HUD shows the current stop and straight-line distance to it. It switches to Delivered after drop-off and resets when the route is restarted.

## Unity setup

1. Open `unity/` in Unity 6.0 with the Built-In Render Pipeline. The project records editor version 6000.0.40f1.
2. In Project Settings → Player, use the old Input Manager or Both for Active Input Handling. Allow Unity to restart if the setting changes.
3. Choose **ROVA Studio → Create or Open Harbor District**. Unity will write the scene to `Assets/Scenes/`. Press Play to attempt a local run.
4. Use WASD or the arrow keys, and Space to brake. Stop near the beacon to pick up the parcel, then follow the northbound road across Bay Bridge and deliver it at Ridge Heights. R restarts the route. Mobile touch controls are implemented but still need device testing.

## Checks and Android

Run `dotnet run --project qa/RovaSmoke.csproj --configuration Release` with .NET 8 to check the CPU-only driving and delivery rules. A pass is not a Unity or Android build.

For Android, add Android Build Support, the SDK/NDK and OpenJDK through Unity Hub. Open the project with Android active, create the scene, and use Unity Build Profiles or the optional editor method `RovaStudio.Editor.MakeAndroidPreview.Build` to attempt a development APK. Install on a separate test device only after a successful build. This project does not set app-store credentials or publish an APK.
