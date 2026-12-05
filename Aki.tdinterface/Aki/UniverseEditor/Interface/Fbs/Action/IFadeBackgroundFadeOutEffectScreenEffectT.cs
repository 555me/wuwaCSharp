namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundFadeOutEffectScreenEffectT
{
	public EFadeBackgroundFadeOutEffectType Type { get; set; }

	public string ScreenEffect { get; set; }

	public IFadeBackgroundFadeOutEffectScreenEffectT()
	{
		Type = EFadeBackgroundFadeOutEffectType.Black;
		ScreenEffect = null;
	}
}
