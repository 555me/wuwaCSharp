namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundImageT
{
	public EFadeBackgroundType Type { get; set; }

	public string BackgroundImage { get; set; }

	public IFadeBackgroundFadeInEffectT FadeInEffect { get; set; }

	public IFadeBackgroundFadeOutEffectT FadeOutEffect { get; set; }

	public IFadeBackgroundImageT()
	{
		Type = EFadeBackgroundType.Spine;
		BackgroundImage = null;
		FadeInEffect = null;
		FadeOutEffect = null;
	}
}
