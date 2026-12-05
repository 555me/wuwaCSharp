namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareLiftConditionT
{
	public ECondition Type { get; set; }

	public bool IsSelf { get; set; }

	public int EntityId { get; set; }

	public ECompare Compare { get; set; }

	public int Location { get; set; }

	public byte NullMask { get; set; }

	public ICompareLiftConditionT()
	{
		Type = ECondition.CompareVar;
		IsSelf = false;
		EntityId = 0;
		Compare = ECompare.Eq;
		Location = 0;
		NullMask = 0;
	}
}
