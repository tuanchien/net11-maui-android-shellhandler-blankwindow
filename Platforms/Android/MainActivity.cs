using Android.App;
using Android.Content.PM;
using Android.OS;

namespace ShellWhiteRepro;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
	// Repro: hold back the window content so that Shell's MauiDrawerLayout attaches only after OnStop,
	// when FragmentManager.IsStateSaved is true. Launch, press Home, then return to the app.
	bool contentHeld;
	Android.Views.View? heldContent;

	public override void SetContentView(Android.Views.View? view)
	{
		if (!contentHeld && view is not null)
		{
			contentHeld = true;
			heldContent = view;
			Android.Util.Log.Info("ShellWhiteRepro", "Holding the content view until OnStop");
			return;
		}

		base.SetContentView(view);
	}

	protected override void OnStop()
	{
		base.OnStop();

		if (heldContent is { } view)
		{
			heldContent = null;
			base.SetContentView(view);
			Android.Util.Log.Info("ShellWhiteRepro", $"Content view set after OnStop, IsStateSaved={SupportFragmentManager?.IsStateSaved}");
		}
	}
}
