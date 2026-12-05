namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeamTypeT
{
	public ETeamType Type { get; set; }

	public ITeamTypeT()
	{
		Type = ETeamType.Current;
	}
}
