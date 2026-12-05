using System;
using System.Collections.Generic;

internal static class EventHandleListExtensions
{
	public static int IndexOfHandle(this List<EventHandleEntry> handles, Delegate handle)
	{
		ArgumentNullException.ThrowIfNull(handle, "handle");
		for (int i = 0; i < handles.Count; i++)
		{
			if (handles[i].Handle == handle)
			{
				return i;
			}
		}
		return -1;
	}

	public static bool ContainsHandle(this List<EventHandleEntry> handles, Delegate handle)
	{
		return handles.IndexOfHandle(handle) >= 0;
	}

	public static bool RemoveHandle(this List<EventHandleEntry> handles, Delegate handle)
	{
		int num = handles.IndexOfHandle(handle);
		if (num < 0)
		{
			return false;
		}
		handles.RemoveAt(num);
		return true;
	}
}
