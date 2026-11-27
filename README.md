# VTM Character Manager

A Godot 4.7 .NET starter project for an Android character manager. The
current screen is a placeholder; character editing, persistence, and
rules are not implemented yet.

## Run locally

Open `project.godot` in Godot 4.7.2 .NET, build the C# project, and run
the main scene. The project targets the .NET 10 SDK.

## Android

Godot's C# support on Android is experimental. Install the Godot 4.7.2
.NET export templates, .NET 10 SDK and Android workload (`dotnet workload
install android`), OpenJDK 17, and the Android SDK and its tools. Configure
the Java SDK and Android SDK paths in Godot's Editor Settings. See the
official [Android export guide](https://docs.godotengine.org/en/4.7/tutorials/export/exporting_for_android.html)
for SDK components and setup.

Open the project in Godot and select **Project > Install Android Build
Template**. The generated `android/build` directory is local and is not
committed; reinstall it when setting up a checkout or changing Godot
versions. The included Android preset uses Gradle because the prebuilt
Android template does not support this project's .NET 10 target.

To build a debug APK, select **Project > Export**, choose **Android**,
and export with **Export With Debug** enabled. Godot uses its local debug
keystore; no signing credentials are included. The preset's
`com.example.vtmcharactermanager` package name is a development
placeholder, not a published identity. Set your own package name and
release signing credentials before distributing a release.

On this setup, a headless export produced an APK but reported an
`EditorSettings` shutdown error and hung afterward. Use the editor export
workflow above; an APK alone does not establish that it runs on a device.

This is an unofficial fan project and is not affiliated with the owners
of Vampire: The Masquerade.
