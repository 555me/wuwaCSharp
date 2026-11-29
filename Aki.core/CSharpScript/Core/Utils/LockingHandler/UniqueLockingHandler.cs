using System.Collections.Generic;

namespace CSharpScript.Core.Utils.LockingHandler;

public class UniqueLockingHandler<TLockReason>
{
	private readonly HashSet<TLockReason> LockSet = new HashSet<TLockReason>();

	public void Lock(TLockReason lockReason)
	{
		LockSet.Add(lockReason);
	}

	public void Unlock(TLockReason lockReason)
	{
		if (LockSet.Contains(lockReason))
		{
			LockSet.Remove(lockReason);
		}
	}

	public bool IsLocked()
	{
		return LockSet.Count > 0;
	}

	public bool IsUnlocked()
	{
		return LockSet.Count <= 0;
	}

	public bool HasLock(TLockReason lockReason)
	{
		return LockSet.Contains(lockReason);
	}

	public void Clear()
	{
		LockSet.Clear();
	}
}
