namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithCustomScreenT
{
	public ETeleportTransitionType Type { get; set; }

	public TCustomScreenUnion ScreenType { get; set; }

	public IFadeBackgroundFadeInEffectT FadeInEffect { get; set; }

	public IFadeBackgroundFadeOutEffectT FadeOutEffect { get; set; }

	public float KeepTime { get; set; }

	public ICustomShowUiT CustomShowUi { get; set; }

	public string StartAkEvent { get; set; }

	public byte NullMask { get; set; }

	public ITeleportTransitionWithCustomScreenT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		ScreenType = null;
		FadeInEffect = null;
		FadeOutEffect = null;
		KeepTime = 0f;
		CustomShowUi = null;
		StartAkEvent = null;
		NullMask = 0;
	}
}
