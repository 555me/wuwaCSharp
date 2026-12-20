using System;
using System.Collections.Generic;

public class ConditionListener : IConditionListener
{
	private readonly Dictionary<object, List<EventHandleEntry>> Handles = new Dictionary<object, List<EventHandleEntry>>();

	public Dictionary<object, List<EventHandleEntry>>? PendingAddHandles;

	public Dictionary<object, List<Delegate>>? PendingRemoveHandles;

	public bool IsHandlesEmpty()
	{
		return Handles.Count == 0;
	}

	public bool Has(object param, Delegate eventHandle)
	{
		if (!Handles.TryGetValue(param, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.ContainsHandle(eventHandle);
	}

	public bool IsInPendingAdd(object conditionParam, Delegate handle)
	{
		if (PendingAddHandles == null)
		{
			return false;
		}
		if (!PendingAddHandles.TryGetValue(conditionParam, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.ContainsHandle(handle);
	}

	public bool IsInPendingRemove(object conditionParam, Delegate handle)
	{
		if (PendingRemoveHandles == null)
		{
			return false;
		}
		if (!PendingRemoveHandles.TryGetValue(conditionParam, out List<Delegate> value))
		{
			return false;
		}
		return value.Contains(handle);
	}

	public List<EventHandleEntry>? GetHandlesByParam(object param)
	{
		Handles.TryGetValue(param, out List<EventHandleEntry> value);
		return value;
	}

	public bool DeleteHandlesByParam(object param)
	{
		return Handles.Remove(param);
	}

	public bool Add(object param, Delegate eventHandle, EHandleType handleType)
	{
		if (!Handles.TryGetValue(param, out List<EventHandleEntry> value))
		{
			value = new List<EventHandleEntry>();
			Handles[param] = value;
		}
		if (value.ContainsHandle(eventHandle))
		{
			return false;
		}
		value.Add(new EventHandleEntry(eventHandle, handleType));
		return true;
	}

	public bool Remove(object param, Delegate eventHandle)
	{
		if (!Handles.TryGetValue(param, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.RemoveHandle(eventHandle);
	}

	public bool AddToPendingAddHandles(object conditionParam, Delegate handle, EHandleType handleType)
	{
		if (PendingAddHandles == null)
		{
			PendingAddHandles = new Dictionary<object, List<EventHandleEntry>>();
		}
		if (PendingAddHandles.TryGetValue(conditionParam, out List<EventHandleEntry> value) && value.ContainsHandle(handle))
		{
			return false;
		}
		if (value == null)
		{
			value = new List<EventHandleEntry>();
			PendingAddHandles[conditionParam] = value;
		}
		value.Add(new EventHandleEntry(handle, handleType));
		return true;
	}

	public bool AddToPendingRemoveHandles(object conditionParam, Delegate handle)
	{
		if (PendingRemoveHandles == null)
		{
			PendingRemoveHandles = new Dictionary<object, List<Delegate>>();
		}
		if (PendingRemoveHandles.TryGetValue(conditionParam, out List<Delegate> value) && value.Contains(handle))
		{
			return false;
		}
		if (value == null)
		{
			value = new List<Delegate>();
			PendingRemoveHandles[conditionParam] = value;
		}
		value.Add(handle);
		return true;
	}

	public bool RemoveFromPendingAddHandles(object conditionParam, Delegate handle)
	{
		if (PendingAddHandles == null)
		{
			return false;
		}
		if (!PendingAddHandles.TryGetValue(conditionParam, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.RemoveHandle(handle);
	}

	public bool RemoveFromPendingMoveHandles(object conditionParam, Delegate handle)
	{
		if (PendingRemoveHandles == null)
		{
			return false;
		}
		if (!PendingRemoveHandles.TryGetValue(conditionParam, out List<Delegate> value))
		{
			return false;
		}
		return value.Remove(handle);
	}
}
