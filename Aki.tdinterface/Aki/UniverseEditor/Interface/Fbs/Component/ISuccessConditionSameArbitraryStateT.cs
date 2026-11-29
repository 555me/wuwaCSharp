namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISuccessConditionSameArbitraryStateT
{
	public ETargetGearGroupSuccessCondition Type { get; set; }

	public ISuccessConditionSameArbitraryStateT()
	{
		Type = ETargetGearGroupSuccessCondition.SameSpecificState;
	}
}
