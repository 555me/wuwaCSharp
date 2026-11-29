namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowTeamT
{
	public ETeamType Type { get; set; }

	public IFlowTeamT()
	{
		Type = ETeamType.Current;
	}
}
