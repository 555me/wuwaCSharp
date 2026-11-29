namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTrafficBlockedT
{
	public ECondition Type { get; set; }

	public bool IsBlocked { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public ITrafficMatchTargetT MatchTarget { get; set; }

	public ICheckTrafficBlockedT()
	{
		Type = ECondition.CompareVar;
		IsBlocked = false;
		Target = null;
		MatchTarget = null;
	}
}
