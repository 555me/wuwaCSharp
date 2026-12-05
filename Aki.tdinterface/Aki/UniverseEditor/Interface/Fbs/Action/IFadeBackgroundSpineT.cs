namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundSpineT
{
	public EFadeBackgroundType Type { get; set; }

	public int SpineId { get; set; }

	public IFadeBackgroundFadeInEffectT FadeInEffect { get; set; }

	public IFadeBackgroundFadeOutEffectT FadeOutEffect { get; set; }

	public IFadeBackgroundSpineT()
	{
		Type = EFadeBackgroundType.Spine;
		SpineId = 0;
		FadeInEffect = null;
		FadeOutEffect = null;
	}
}
