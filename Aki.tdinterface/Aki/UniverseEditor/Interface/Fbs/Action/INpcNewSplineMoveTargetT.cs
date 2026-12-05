namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcNewSplineMoveTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public int NpcId { get; set; }

	public INpcNewSplineMoveTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
		NpcId = 0;
	}
}
