namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityRewardT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public byte NullMask { get; set; }

	public ICheckEntityRewardT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
		NullMask = 0;
	}
}
