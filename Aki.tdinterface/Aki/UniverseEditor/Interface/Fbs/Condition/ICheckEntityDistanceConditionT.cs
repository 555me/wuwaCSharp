namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityDistanceConditionT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion TargetA { get; set; }

	public TTargetEntityUnion TargetB { get; set; }

	public ECompare Compare { get; set; }

	public int Distance { get; set; }

	public ICheckEntityDistanceConditionT()
	{
		Type = ECondition.CompareVar;
		TargetA = null;
		TargetB = null;
		Compare = ECompare.Eq;
		Distance = 0;
	}
}
