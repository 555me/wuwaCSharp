namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithSpecialCustomLoadingT
{
	public ETeleportTransitionType Type { get; set; }

	public IHonamiStoryCustomLoadingT LoadingType { get; set; }

	public ITeleportTransitionWithSpecialCustomLoadingT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		LoadingType = null;
	}
}
