namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSystemFunctionT
{
	public ECondition Type { get; set; }

	public int SystemId { get; set; }

	public ECompare Compare { get; set; }

	public ICheckSystemFunctionT()
	{
		Type = ECondition.CompareVar;
		SystemId = 0;
		Compare = ECompare.Eq;
	}
}
