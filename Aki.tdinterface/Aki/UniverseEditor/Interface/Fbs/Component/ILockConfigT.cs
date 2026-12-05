namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILockConfigT
{
	public bool IsInitLock { get; set; }

	public ELockType LockType { get; set; }

	public byte NullMask { get; set; }

	public ILockConfigT()
	{
		IsInitLock = false;
		LockType = ELockType.Default;
		NullMask = 0;
	}
}
