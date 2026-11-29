namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTeleControlStateT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public ECompare CompareType { get; set; }

	public ETeleControlState State { get; set; }

	public byte NullMask { get; set; }

	public ICheckTeleControlStateT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
		CompareType = ECompare.Eq;
		State = ETeleControlState.Hold;
		NullMask = 0;
	}
}
