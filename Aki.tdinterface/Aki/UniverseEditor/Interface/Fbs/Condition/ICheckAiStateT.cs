namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckAiStateT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public EAiStateType StateType { get; set; }

	public ICheckAiStateT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		StateType = EAiStateType.AnimalStandUp;
	}
}
