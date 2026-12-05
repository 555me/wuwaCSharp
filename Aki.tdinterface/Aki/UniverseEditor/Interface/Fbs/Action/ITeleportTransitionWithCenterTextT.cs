namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithCenterTextT
{
	public ETeleportTransitionType Type { get; set; }

	public IPlayFlowT CenterTextFlow { get; set; }

	public ITeleportTransitionWithCenterTextT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		CenterTextFlow = null;
	}
}
