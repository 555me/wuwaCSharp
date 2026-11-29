namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeTeamPositionT
{
	public int PositionId { get; set; }

	public TTeamTypeUnion TeamType { get; set; }

	public IChangeTeamPositionT()
	{
		PositionId = 0;
		TeamType = null;
	}
}
