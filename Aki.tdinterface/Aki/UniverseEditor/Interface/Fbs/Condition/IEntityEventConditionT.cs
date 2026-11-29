namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IEntityEventConditionT
{
	public int EntityId { get; set; }

	public string State { get; set; }

	public bool IsDead { get; set; }

	public bool IsLocked { get; set; }

	public byte NullMask { get; set; }

	public IEntityEventConditionT()
	{
		EntityId = 0;
		State = null;
		IsDead = false;
		IsLocked = false;
		NullMask = 0;
	}
}
