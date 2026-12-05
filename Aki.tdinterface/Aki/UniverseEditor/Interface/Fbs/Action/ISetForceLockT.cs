namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetForceLockT
{
	public int EntityId { get; set; }

	public bool IsLocked { get; set; }

	public ISetForceLockT()
	{
		EntityId = 0;
		IsLocked = false;
	}
}
