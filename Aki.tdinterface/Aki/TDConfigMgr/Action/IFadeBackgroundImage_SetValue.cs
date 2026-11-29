namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundImage_SetValue
{
	public EFadeBackgroundType Type;

	public string BackgroundImage;

	public IFadeBackgroundFadeInEffect? FadeInEffect;

	public IFadeBackgroundFadeOutEffect? FadeOutEffect;
}
