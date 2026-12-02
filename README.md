# ShellWhiteRepro

Reproduction for a .NET MAUI 11 Android bug: if Shell's root view attaches to the window after the activity has stopped, Shell
never adds its first item fragment, and the window stays blank permanently.

The project is the unmodified `dotnet new maui` template (MAUI pinned to 11.0.10) with two changes:

- `Platforms/Android/MainActivity.cs` holds back the window's first content view and sets it from the first `OnStop`. Shell's
  `MauiDrawerLayout` therefore attaches while `FragmentManager.IsStateSaved` is true. In the wild, the same ordering happens
  when the activity's pause and stop are queued before its first traversal, e.g. a launch while the device is asleep.
- `MainPage` logs `MainPage constructed` (logcat tag `ShellWhiteRepro`).

## Steps

1. `dotnet build -c Release -f net11.0-android -t:Install` (or deploy from Visual Studio) to an Android device or emulator.
2. Launch the app. The window is blank because the content is held back.
3. After a few seconds, press Home, then return to the app (launcher icon or Recents).

Expected: the template's MainPage is shown.

Actual: the window stays white permanently.

- logcat shows `Content view set after OnStop, IsStateSaved=True` but never `MainPage constructed`.
- `adb shell dumpsys activity top` shows the activity resumed, `navigationlayout_content` with no children and the activity's
  `FragmentManager` with no fragments.

Leaving and returning to the app again does not recover it.

## Cause

`ShellHandler` (`src/Controls/src/Core/Handlers/Shell/ShellHandler.Android.cs`) defers the first `SwitchToItem` to
`MauiDrawerLayout.ViewAttachedToWindow`. When that runs with the state saved, `FragmentManagerExtensions.RunOrWaitForResume`
parks the transaction until `OnFragmentResumed` is raised for a fragment in the activity's `FragmentManager`. Shell's item
fragment would be the first one, so no fragment is ever resumed and the transaction never runs.
