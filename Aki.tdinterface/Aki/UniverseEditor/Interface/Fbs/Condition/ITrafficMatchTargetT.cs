namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITrafficMatchTargetT
{
	public bool MatchPlayer { get; set; }

	public ITrafficMatchTargetByEntityLogicT MatchTargetType { get; set; }

	public ITrafficMatchTargetT()
	{
		MatchPlayer = false;
		MatchTargetType = null;
	}
}
