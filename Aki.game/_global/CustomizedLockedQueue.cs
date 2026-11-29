using System.Collections.Generic;

public class CustomizedLockedQueue
{
	private readonly List<LockOnInfo> LruLockedArray = new List<LockOnInfo>();

	public bool Has(LockOnInfo? info)
	{
		if (info == null)
		{
			return false;
		}
		for (int i = 0; i < LruLockedArray.Count; i++)
		{
			if (LruLockedArray[i].Equal(info))
			{
				return true;
			}
		}
		return false;
	}

	public void Push(LockOnInfo? info)
	{
		if (info != null && !Has(info))
		{
			LruLockedArray.Add(info);
		}
	}

	public LockOnInfo? Pop()
	{
		if (LruLockedArray.Count == 0)
		{
			return null;
		}
		LockOnInfo result = LruLockedArray[0];
		LruLockedArray.RemoveAt(0);
		return result;
	}

	public void Clear()
	{
		LruLockedArray.Clear();
	}
}
