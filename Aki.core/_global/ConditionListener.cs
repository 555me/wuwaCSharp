using System;
using System.Collections.Generic;

public class ConditionListener<TParamType> : IConditionListener
{
	private readonly Dictionary<TParamType, List<EventHandleEntry>> Handles = new Dictionary<TParamType, List<EventHandleEntry>>();

	private Dictionary<TParamType, List<EventHandleEntry>>? PendingAddHandlesInternal;

	private Dictionary<TParamType, List<Delegate>>? PendingRemoveHandlesInternal;

	public Dictionary<TParamType, List<EventHandleEntry>>? PendingAddHandles => PendingAddHandlesInternal;

	public Dictionary<TParamType, List<Delegate>>? PendingRemoveHandles => PendingRemoveHandlesInternal;

	public bool IsHandlesEmpty()
	{
		return Handles.Count == 0;
	}

	public bool Has(TParamType param, Delegate eventHandle)
	{
		if (!Handles.TryGetValue(param, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.ContainsHandle(eventHandle);
	}

	public bool IsInPendingAdd(TParamType conditionParam, Delegate handle)
	{
		if (PendingAddHandlesInternal == null)
		{
			return false;
		}
		if (!PendingAddHandlesInternal.TryGetValue(conditionParam, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.ContainsHandle(handle);
	}

	public bool IsInPendingRemove(TParamType conditionParam, Delegate handle)
	{
		if (PendingRemoveHandlesInternal == null)
		{
			return false;
		}
		if (!PendingRemoveHandlesInternal.TryGetValue(conditionParam, out List<Delegate> value))
		{
			return false;
		}
		return value.Contains(handle);
	}

	public List<EventHandleEntry>? GetHandlesByParam(TParamType param)
	{
		Handles.TryGetValue(param, out List<EventHandleEntry> value);
		return value;
	}

	public bool DeleteHandlesByParam(TParamType param)
	{
		return Handles.Remove(param);
	}

	public bool Add(TParamType param, Delegate eventHandle, EHandleType handleType)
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

	public bool Remove(TParamType param, Delegate eventHandle)
	{
		if (!Handles.TryGetValue(param, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.RemoveHandle(eventHandle);
	}

	public bool AddToPendingAddHandles(TParamType conditionParam, Delegate handle, EHandleType handleType)
	{
		if (PendingAddHandlesInternal == null)
		{
			PendingAddHandlesInternal = new Dictionary<TParamType, List<EventHandleEntry>>();
		}
		if (PendingAddHandlesInternal.TryGetValue(conditionParam, out List<EventHandleEntry> value) && value.ContainsHandle(handle))
		{
			return false;
		}
		if (value == null)
		{
			value = new List<EventHandleEntry>();
			PendingAddHandlesInternal[conditionParam] = value;
		}
		value.Add(new EventHandleEntry(handle, handleType));
		return true;
	}

	public bool AddToPendingRemoveHandles(TParamType conditionParam, Delegate handle)
	{
		if (PendingRemoveHandlesInternal == null)
		{
			PendingRemoveHandlesInternal = new Dictionary<TParamType, List<Delegate>>();
		}
		if (PendingRemoveHandlesInternal.TryGetValue(conditionParam, out List<Delegate> value) && value.Contains(handle))
		{
			return false;
		}
		if (value == null)
		{
			value = new List<Delegate>();
			PendingRemoveHandlesInternal[conditionParam] = value;
		}
		value.Add(handle);
		return true;
	}

	public bool RemoveFromPendingAddHandles(TParamType conditionParam, Delegate handle)
	{
		if (PendingAddHandlesInternal == null)
		{
			return false;
		}
		if (!PendingAddHandlesInternal.TryGetValue(conditionParam, out List<EventHandleEntry> value))
		{
			return false;
		}
		return value.RemoveHandle(handle);
	}

	public bool RemoveFromPendingMoveHandles(TParamType conditionParam, Delegate handle)
	{
		if (PendingRemoveHandlesInternal == null)
		{
			return false;
		}
		if (!PendingRemoveHandlesInternal.TryGetValue(conditionParam, out List<Delegate> value))
		{
			return false;
		}
		return value.Remove(handle);
	}
}
