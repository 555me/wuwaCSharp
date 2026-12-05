namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFailureConditionArbitraryStateT
{
	public ETargetGearGroupFailureCondition Type { get; set; }

	public string State { get; set; }

	public IFailureConditionArbitraryStateT()
	{
		Type = ETargetGearGroupFailureCondition.ArbitraryState;
		State = null;
	}
}
