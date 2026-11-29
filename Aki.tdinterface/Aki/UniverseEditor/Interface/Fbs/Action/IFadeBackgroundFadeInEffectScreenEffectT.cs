namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundFadeInEffectScreenEffectT
{
	public EFadeBackgroundFadeInEffectType Type { get; set; }

	public string ScreenEffect { get; set; }

	public IFadeBackgroundFadeInEffectScreenEffectT()
	{
		Type = EFadeBackgroundFadeInEffectType.Black;
		ScreenEffect = null;
	}
}
