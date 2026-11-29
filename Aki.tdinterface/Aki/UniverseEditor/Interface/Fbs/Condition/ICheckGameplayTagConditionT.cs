namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckGameplayTagConditionT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public string GameplayTag { get; set; }

	public ECompare Compare { get; set; }

	public ICheckGameplayTagConditionT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		GameplayTag = null;
		Compare = ECompare.Eq;
	}
}
