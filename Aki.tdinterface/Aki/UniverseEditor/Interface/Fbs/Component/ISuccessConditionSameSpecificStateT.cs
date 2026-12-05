namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISuccessConditionSameSpecificStateT
{
	public ETargetGearGroupSuccessCondition Type { get; set; }

	public string State { get; set; }

	public ISuccessConditionSameSpecificStateT()
	{
		Type = ETargetGearGroupSuccessCondition.SameSpecificState;
		State = null;
	}
}
