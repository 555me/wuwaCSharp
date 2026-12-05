namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISuccessConditionCountDownStateT
{
	public ETargetGearGroupSuccessCondition Type { get; set; }

	public ISuccessConditionCountDownStateT()
	{
		Type = ETargetGearGroupSuccessCondition.SameSpecificState;
	}
}
