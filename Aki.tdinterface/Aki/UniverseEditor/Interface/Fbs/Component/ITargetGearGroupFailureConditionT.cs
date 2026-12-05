namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITargetGearGroupFailureConditionT
{
	public ETargetGearGroupFailureCondition Type { get; set; }

	public ITargetGearGroupFailureConditionT()
	{
		Type = ETargetGearGroupFailureCondition.ArbitraryState;
	}
}
