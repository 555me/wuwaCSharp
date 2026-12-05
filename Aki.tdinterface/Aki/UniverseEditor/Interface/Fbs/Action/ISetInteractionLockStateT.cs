namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetInteractionLockStateT
{
	public bool IsLock { get; set; }

	public ISetInteractionLockStateT()
	{
		IsLock = false;
	}
}
