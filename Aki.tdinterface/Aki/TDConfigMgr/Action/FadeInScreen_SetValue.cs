namespace Aki.TDConfigMgr.Action;

public class FadeInScreen_SetValue
{
	public EFadeUiOverride? TypeOverride;

	public IEaseData? Ease;

	public EFadeInScreenShowType? ScreenType;

	public bool? KeepFadeAfterTreeEnd;

	public bool? KeepFadeAfterTreeRollBack;

	public IFadeBackgroundType? FadeBackground;

	public bool? OnlyLowMemoryDeviceExecute;
}
