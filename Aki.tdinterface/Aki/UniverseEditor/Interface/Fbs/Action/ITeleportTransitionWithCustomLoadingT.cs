namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithCustomLoadingT
{
	public ETeleportTransitionType Type { get; set; }

	public int ConfigId { get; set; }

	public ITeleportTransitionWithCustomLoadingT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		ConfigId = 0;
	}
}
