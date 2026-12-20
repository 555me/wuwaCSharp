using System;
using System.Collections.Generic;

public class Event<TName> : IClear where TName : Enum
{
	private readonly Dictionary<TName, List<EventHandleEntry>> Handles = new Dictionary<TName, List<EventHandleEntry>>();

	private readonly Dictionary<TName, List<EventHandleEntry>> PendingAddHandles = new Dictionary<TName, List<EventHandleEntry>>();

	private readonly Dictionary<TName, List<Delegate>> PendingRemoveHandles = new Dictionary<TName, List<Delegate>>();

	private readonly HashSet<TName> EmittingMaskSet = new HashSet<TName>();

	private readonly Dictionary<TName, Dictionary<object, object>> HoldKeyHandles = new Dictionary<TName, Dictionary<object, object>>();

	private readonly Dictionary<TName, IConditionListener> ConditionHandles = new Dictionary<TName, IConditionListener>();

	private void AddHoldKeyValueToMapInternal(TName name, object holdKey, object objectKey, Dictionary<TName, Dictionary<object, object>> keyMap)
	{
		if (!keyMap.TryGetValue(name, out Dictionary<object, object> value))
		{
			value = (keyMap[name] = new Dictionary<object, object>());
		}
		value[objectKey] = holdKey;
	}

	private void RemoveHoldKeyValueFromMapInternal(TName name, object holdKey, Dictionary<TName, Dictionary<object, object>> keyMap)
	{
		if (keyMap.TryGetValue(name, out Dictionary<object, object> value))
		{
			value.Remove(holdKey);
			if (value.Count == 0)
			{
				keyMap.Remove(name);
			}
		}
	}

	private object? GetHoldKeyValueOfMapInternal(TName name, object holdKey, Dictionary<TName, Dictionary<object, object>> keyMap)
	{
		if (!keyMap.TryGetValue(name, out Dictionary<object, object> value))
		{
			return null;
		}
		return value.GetValueOrDefault(holdKey);
	}

	public void AddHoldKeyHandle(TName name, object objectKey, object handle)
	{
		AddHoldKeyValueToMapInternal(name, handle, objectKey, HoldKeyHandles);
	}

	public void RemoveHoldKeyHandle(TName name, object handle)
	{
		RemoveHoldKeyValueFromMapInternal(name, handle, HoldKeyHandles);
	}

	public object? GetHoldKeyByHandle(TName name, object handle)
	{
		return GetHoldKeyValueOfMapInternal(name, handle, HoldKeyHandles);
	}

	public bool Has(TName name, Delegate handle)
	{
		if (Handles.TryGetValue(name, out List<EventHandleEntry> value) && value.ContainsHandle(handle))
		{
			if (PendingRemoveHandles.TryGetValue(name, out List<Delegate> value2))
			{
				return !value2.Contains(handle);
			}
			return true;
		}
		if (PendingAddHandles.TryGetValue(name, out List<EventHandleEntry> value3))
		{
			return value3.ContainsHandle(handle);
		}
		return false;
	}

	public bool HasAny(TName name)
	{
		if (!Handles.ContainsKey(name))
		{
			return PendingAddHandles.ContainsKey(name);
		}
		return true;
	}

	public bool Add(TName name, Delegate handle)
	{
		return AddInternal(name, handle, EHandleType.Forever);
	}

	public bool Once(TName name, Delegate handle)
	{
		return AddInternal(name, handle, EHandleType.Once);
	}

	public bool Remove(TName name, Delegate handle)
	{
		if (IsRegistered(name, handle))
		{
			return RemoveInternal(name, handle);
		}
		return false;
	}

	private bool IsRegistered(TName name, Delegate handle)
	{
		if (!Handles.TryGetValue(name, out List<EventHandleEntry> value) || !value.ContainsHandle(handle))
		{
			if (PendingAddHandles.TryGetValue(name, out List<EventHandleEntry> value2))
			{
				return value2.ContainsHandle(handle);
			}
			return false;
		}
		return true;
	}

	public bool ClearObject()
	{
		Handles.Clear();
		PendingAddHandles.Clear();
		PendingRemoveHandles.Clear();
		EmittingMaskSet.Clear();
		HoldKeyHandles.Clear();
		return true;
	}

	public bool ClearObject(TName name)
	{
		if (!Handles.TryGetValue(name, out List<EventHandleEntry> value))
		{
			return true;
		}
		EventHandleEntry[] array = value.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			EventHandleEntry eventHandleEntry = array[i];
			RemoveInternal(name, eventHandleEntry.Handle);
		}
		return true;
	}

	public bool Emit(TName name)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, default(EventArgs), null);
	}

	public bool Emit<T1>(TName name, T1 p1)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, new EventArgs<T1>(p1), HasConditionListener(name) ? ((object)p1) : null);
	}

	public bool Emit<T1, T2>(TName name, T1 p1, T2 p2)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, new EventArgs<T1, T2>(p1, p2), HasConditionListener(name) ? ((object)p1) : null);
	}

	public bool Emit<T1, T2, T3>(TName name, T1 p1, T2 p2, T3 p3)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, new EventArgs<T1, T2, T3>(p1, p2, p3), HasConditionListener(name) ? ((object)p1) : null);
	}

	public bool Emit<T1, T2, T3, T4>(TName name, T1 p1, T2 p2, T3 p3, T4 p4)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, new EventArgs<T1, T2, T3, T4>(p1, p2, p3, p4), HasConditionListener(name) ? ((object)p1) : null);
	}

	public bool Emit<T1, T2, T3, T4, T5>(TName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, new EventArgs<T1, T2, T3, T4, T5>(p1, p2, p3, p4, p5), HasConditionListener(name) ? ((object)p1) : null);
	}

	public bool Emit<T1, T2, T3, T4, T5, T6>(TName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, new EventArgs<T1, T2, T3, T4, T5, T6>(p1, p2, p3, p4, p5, p6), HasConditionListener(name) ? ((object)p1) : null);
	}

	public bool Emit<T1, T2, T3, T4, T5, T6, T7>(TName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6, T7 p7)
	{
		if (!HasListener(name))
		{
			return false;
		}
		return EmitInternal(name, new EventArgs<T1, T2, T3, T4, T5, T6, T7>(p1, p2, p3, p4, p5, p6, p7), HasConditionListener(name) ? ((object)p1) : null);
	}

	private bool EmitInternal(TName name, IEventArgs args, object? conditionParam)
	{
		if (IsEmitting(name))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("name", name);
			buffer[1] = ("emittingEventInSet", EmittingMaskSet);
			instance.Error((ELogModule)10, (ELogAuthor)1, "事件重复派发，请检查事件链是否产生循环调用", buffer);
			return false;
		}
		SetEmitting(name, isEmitting: true);
		ConditionListener conditionListener = GetConditionListener(name);
		if (conditionListener != null && conditionParam != null)
		{
			List<EventHandleEntry> handlesByParam = conditionListener.GetHandlesByParam(conditionParam);
			if (handlesByParam != null)
			{
				ExecuteHandlesInternal(name, handlesByParam, conditionListener, args, conditionParam);
				if (handlesByParam.Count == 0)
				{
					conditionListener.DeleteHandlesByParam(conditionParam);
				}
			}
		}
		if (Handles.TryGetValue(name, out List<EventHandleEntry> value))
		{
			ExecuteHandlesInternal(name, value, null, args, null);
			if (value.Count == 0)
			{
				Handles.Remove(name);
			}
		}
		SetEmitting(name, isEmitting: false);
		if (PendingRemoveHandles.TryGetValue(name, out List<Delegate> value2))
		{
			foreach (Delegate item in value2)
			{
				DoRemove(name, item);
			}
			value2.Clear();
			PendingRemoveHandles.Remove(name);
		}
		if (PendingAddHandles.TryGetValue(name, out List<EventHandleEntry> value3))
		{
			foreach (EventHandleEntry item2 in value3)
			{
				DoAdd(name, item2.Handle, item2.HandleType);
			}
			value3.Clear();
			PendingAddHandles.Remove(name);
		}
		if (conditionListener != null)
		{
			if (conditionListener.PendingRemoveHandles != null && conditionListener.PendingRemoveHandles.Count > 0)
			{
				foreach (KeyValuePair<object, List<Delegate>> pendingRemoveHandle in conditionListener.PendingRemoveHandles)
				{
					foreach (Delegate item3 in pendingRemoveHandle.Value)
					{
						DoRemoveWithCondition(name, pendingRemoveHandle.Key, item3);
					}
				}
				conditionListener.PendingRemoveHandles.Clear();
			}
			if (conditionListener.PendingAddHandles != null && conditionListener.PendingAddHandles.Count > 0)
			{
				foreach (KeyValuePair<object, List<EventHandleEntry>> pendingAddHandle in conditionListener.PendingAddHandles)
				{
					foreach (EventHandleEntry item4 in pendingAddHandle.Value)
					{
						DoAddWithCondition(name, conditionListener, item4.Handle, item4.HandleType, pendingAddHandle.Key);
					}
				}
				conditionListener.PendingAddHandles.Clear();
			}
			if (conditionListener.IsHandlesEmpty())
			{
				ConditionHandles.Remove(name);
			}
		}
		return true;
	}

	private void ExecuteHandlesInternal(TName name, List<EventHandleEntry> handles, ConditionListener? conditionListener, IEventArgs args, object? conditionParam)
	{
		Stat stat = null;
		foreach (EventHandleEntry handle2 in handles)
		{
			Delegate handle = handle2.Handle;
			if (conditionListener?.IsInPendingRemove(conditionParam, handle) ?? CheckInPendingRemoveHandles(name, handle))
			{
				continue;
			}
			if (handle2.HandleType == EHandleType.Once)
			{
				if (conditionListener != null)
				{
					RemoveWithConditionInternal(name, handle, conditionParam);
				}
				else
				{
					RemoveInternal(name, handle);
				}
			}
			Stat stat2 = null;
			try
			{
				args.Invoke(name, handle);
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("name", name);
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)10, (ELogAuthor)1, "事件处理方法执行异常", ex, buffer);
			}
		}
	}

	private bool AddInternal(TName name, Delegate handle, EHandleType handleType)
	{
		SetupHandleStat(handle);
		if (!IsEmitting(name))
		{
			return DoAdd(name, handle, handleType);
		}
		if (Handles.TryGetValue(name, out List<EventHandleEntry> value) && value.ContainsHandle(handle))
		{
			if (!PendingRemoveHandles.TryGetValue(name, out List<Delegate> value2) || !value2.Contains(handle))
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件已存在，请检查同一个事件名同一个处理函数的注册逻辑", ("name", (object)name));
				return false;
			}
			value2.Remove(handle);
			return true;
		}
		if (PendingAddHandles.TryGetValue(name, out List<EventHandleEntry> value3) && value3.ContainsHandle(handle))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件重复注册在待修改列表，请检查同一个事件名同一个处理函数的注册逻辑", ("name", (object)name));
			return false;
		}
		if (value3 == null)
		{
			value3 = new List<EventHandleEntry>();
			PendingAddHandles[name] = value3;
		}
		value3.Add(new EventHandleEntry(handle, handleType));
		return true;
	}

	private static void SetupHandleStat(Delegate handle)
	{
	}

	private bool DoAdd(TName name, Delegate handle, EHandleType handleType)
	{
		if (!Handles.TryGetValue(name, out List<EventHandleEntry> value))
		{
			value = new List<EventHandleEntry>();
			Handles[name] = value;
		}
		else if (value.ContainsHandle(handle))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件重复注册，请检查同一个事件名同一个处理函数的注册逻辑", ("name", (object)name));
			return false;
		}
		value.Add(new EventHandleEntry(handle, handleType));
		return true;
	}

	private bool RemoveInternal(TName name, Delegate handle)
	{
		if (!IsEmitting(name))
		{
			return DoRemove(name, handle);
		}
		if (!Handles.TryGetValue(name, out List<EventHandleEntry> value) || !value.ContainsHandle(handle))
		{
			if (!PendingAddHandles.TryGetValue(name, out List<EventHandleEntry> value2) || !value2.ContainsHandle(handle))
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件不存在，请检查同一个事件名同一个处理函数的移除逻辑", ("name", (object)name));
				return false;
			}
			value2.RemoveHandle(handle);
			return true;
		}
		if (PendingRemoveHandles.TryGetValue(name, out List<Delegate> value3) && value3.Contains(handle))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件重复移除在待移除列表，请检查同一个事件名同一个处理函数的移除逻辑", ("name", (object)name));
			return false;
		}
		if (value3 == null)
		{
			value3 = new List<Delegate>();
			PendingRemoveHandles[name] = value3;
		}
		value3.Add(handle);
		return true;
	}

	private bool DoRemove(TName name, Delegate handle)
	{
		if (!Handles.TryGetValue(name, out List<EventHandleEntry> value) || !value.RemoveHandle(handle))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件不存在，请检查同一个事件名同一个处理函数的移除逻辑", ("name", (object)name));
			return false;
		}
		if (value.Count == 0)
		{
			Handles.Remove(name);
		}
		return true;
	}

	public bool IsEmitting(TName name)
	{
		return EmittingMaskSet.Contains(name);
	}

	private void SetEmitting(TName name, bool isEmitting)
	{
		if (isEmitting)
		{
			EmittingMaskSet.Add(name);
		}
		else
		{
			EmittingMaskSet.Remove(name);
		}
	}

	private bool CheckInPendingRemoveHandles(TName name, Delegate handle)
	{
		return PendingRemoveHandles.GetValueOrDefault(name)?.Contains(handle) ?? false;
	}

	public ConditionListener? GetConditionListener(TName name)
	{
		if (ConditionHandles.TryGetValue(name, out IConditionListener value) && value is ConditionListener result)
		{
			return result;
		}
		return null;
	}

	private bool HasConditionListener(TName name)
	{
		if (ConditionHandles.Count != 0)
		{
			return ConditionHandles.ContainsKey(name);
		}
		return false;
	}

	private bool HasListener(TName name)
	{
		if (!HasAny(name))
		{
			return HasConditionListener(name);
		}
		return true;
	}

	public bool HasWithCondition(TName name, Delegate handle, object param)
	{
		ConditionListener conditionListener = GetConditionListener(name);
		if (conditionListener == null)
		{
			return false;
		}
		if (conditionListener.Has(param, handle))
		{
			return !conditionListener.IsInPendingRemove(param, handle);
		}
		return conditionListener.IsInPendingAdd(param, handle);
	}

	public bool AddWithCondition(TName name, Delegate handle, object conditionParam)
	{
		return AddWithConditionInternal(name, handle, EHandleType.Forever, conditionParam);
	}

	public bool OnceWithCondition(TName name, Delegate handle, object conditionParam)
	{
		return AddWithConditionInternal(name, handle, EHandleType.Once, conditionParam);
	}

	private bool AddWithConditionInternal(TName name, Delegate handle, EHandleType handleType, object param)
	{
		SetupHandleStat(handle);
		if (!ConditionHandles.TryGetValue(name, out IConditionListener value))
		{
			value = new ConditionListener();
			ConditionHandles[name] = value;
		}
		ConditionListener conditionListener = GetConditionListener(name);
		if (!IsEmitting(name))
		{
			return DoAddWithCondition(name, conditionListener, handle, handleType, param);
		}
		if (conditionListener.Has(param, handle))
		{
			bool flag = conditionListener.RemoveFromPendingMoveHandles(param, handle);
			if (!flag)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "条件事件已存在，请检查同一个事件名同一个处理函数的注册逻辑", ("name", (object)name));
			}
			return flag;
		}
		bool flag2 = conditionListener.AddToPendingAddHandles(param, handle, handleType);
		if (!flag2)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "条件事件重复注册在待修改列表，请检查同一个事件名同一个处理函数的注册逻辑", ("name", (object)name));
		}
		return flag2;
	}

	private bool DoAddWithCondition(TName name, ConditionListener conditionListener, Delegate handle, EHandleType handleType, object param)
	{
		if (conditionListener.Has(param, handle))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "事件重复注册，请检查同一个事件名同一个处理函数的注册逻辑", ("name", (object)name));
			return false;
		}
		conditionListener.Add(param, handle, handleType);
		return true;
	}

	public bool RemoveWithCondition(TName name, Delegate handle, object param)
	{
		ConditionListener conditionListener = GetConditionListener(name);
		if (conditionListener == null || (!conditionListener.Has(param, handle) && !conditionListener.IsInPendingAdd(param, handle)))
		{
			return false;
		}
		return RemoveWithConditionInternal(name, handle, param);
	}

	private bool RemoveWithConditionInternal(TName name, Delegate handle, object param)
	{
		if (!IsEmitting(name))
		{
			return DoRemoveWithCondition(name, param, handle);
		}
		ConditionListener conditionListener = GetConditionListener(name);
		if (conditionListener == null)
		{
			return true;
		}
		if (!conditionListener.Has(param, handle))
		{
			bool flag = conditionListener.RemoveFromPendingAddHandles(param, handle);
			if (!flag)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "事件不存在，请检查同一个事件名同一个处理函数的移除逻辑", ("name", (object)name));
			}
			return flag;
		}
		bool flag2 = conditionListener.AddToPendingRemoveHandles(param, handle);
		if (!flag2)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件重复移除在待移除列表，请检查同一个事件名同一个处理函数的移除逻辑", ("name", (object)name));
		}
		return flag2;
	}

	private bool DoRemoveWithCondition(TName name, object param, Delegate handle)
	{
		ConditionListener conditionListener = GetConditionListener(name);
		if (conditionListener == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "事件不存在，请检查同一个事件名同一个处理函数的移除逻辑", ("name", (object)name));
			return false;
		}
		bool flag = conditionListener.Remove(param, handle);
		if (!flag)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "事件条件不存在，请检查同一个事件名同一个处理函数的移除逻辑", ("name", (object)name));
		}
		return flag;
	}
}
