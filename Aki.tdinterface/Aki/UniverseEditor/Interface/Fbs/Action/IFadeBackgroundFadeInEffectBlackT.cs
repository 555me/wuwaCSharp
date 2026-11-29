namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundFadeInEffectBlackT
{
	public EFadeBackgroundFadeInEffectType Type { get; set; }

	public EFadeInScreenShowType FadeColor { get; set; }

	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public byte NullMask { get; set; }

	public IFadeBackgroundFadeInEffectBlackT()
	{
		Type = EFadeBackgroundFadeInEffectType.Black;
		FadeColor = EFadeInScreenShowType.White;
		FadeInTime = 0f;
		FadeOutTime = 0f;
		NullMask = 0;
	}
}
