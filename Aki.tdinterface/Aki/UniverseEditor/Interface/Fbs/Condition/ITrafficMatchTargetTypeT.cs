namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITrafficMatchTargetTypeT
{
	public ETrafficMatchTargetType Type { get; set; }

	public ITrafficMatchTargetTypeT()
	{
		Type = ETrafficMatchTargetType.MatchByEntityLogic;
	}
}
