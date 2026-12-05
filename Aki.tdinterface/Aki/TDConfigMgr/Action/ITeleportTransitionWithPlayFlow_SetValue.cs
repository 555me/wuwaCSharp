namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithPlayFlow_SetValue
{
	public ETeleportTransitionType Type;

	public PlayFlow Flow;

	public IFadeBackgroundFadeInEffect? FadeInEffect;

	public IFadeBackgroundFadeOutEffect? FadeOutEffect;
}
