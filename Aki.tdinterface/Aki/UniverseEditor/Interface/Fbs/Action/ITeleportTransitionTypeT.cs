namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionTypeT
{
	public ETeleportTransitionType Type { get; set; }

	public ITeleportTransitionTypeT()
	{
		Type = ETeleportTransitionType.PlayMp4;
	}
}
