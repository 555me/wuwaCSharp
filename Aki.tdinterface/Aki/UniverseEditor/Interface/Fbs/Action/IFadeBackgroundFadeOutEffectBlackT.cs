namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundFadeOutEffectBlackT
{
	public EFadeBackgroundFadeOutEffectType Type { get; set; }

	public EFadeInScreenShowType FadeColor { get; set; }

	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public byte NullMask { get; set; }

	public IFadeBackgroundFadeOutEffectBlackT()
	{
		Type = EFadeBackgroundFadeOutEffectType.Black;
		FadeColor = EFadeInScreenShowType.White;
		FadeInTime = 0f;
		FadeOutTime = 0f;
		NullMask = 0;
	}
}
