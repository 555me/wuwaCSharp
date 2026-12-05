namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcNewSplineStopTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public int NpcId { get; set; }

	public INpcNewSplineStopTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
		NpcId = 0;
	}
}
