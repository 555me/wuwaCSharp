namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithPlayFlowT
{
	public ETeleportTransitionType Type { get; set; }

	public IPlayFlowT Flow { get; set; }

	public IFadeBackgroundFadeInEffectT FadeInEffect { get; set; }

	public IFadeBackgroundFadeOutEffectT FadeOutEffect { get; set; }

	public ITeleportTransitionWithPlayFlowT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		Flow = null;
		FadeInEffect = null;
		FadeOutEffect = null;
	}
}
