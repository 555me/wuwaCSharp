namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithCustomScreen_SetValue
{
	public ETeleportTransitionType Type;

	public ICustomScreenTypeBase ScreenType;

	public IFadeBackgroundFadeInEffect? FadeInEffect;

	public IFadeBackgroundFadeOutEffect? FadeOutEffect;

	public float? KeepTime;

	public ICustomShowUi? CustomShowUi;

	public string? StartAkEvent;
}
