using System;
using System.Collections.Generic;
using System.Reflection;

public class NumberEvent : IStaticVariableResetter
{
	private static Dictionary<string, Stat>? _nameStateMap;

	private static Dictionary<MethodInfo, Stat>? _handleStatMap;

	private readonly Dictionary<long, List<EventHandleEntry>> Handles = new Dictionary<long, List<EventHandleEntry>>();

	private Dictionary<long, List<EventHandleEntry>>? PendingAddHandlesInternal;

	private Dictionary<long, List<Delegate>>? PendingRemoveHandlesInternal;

	private readonly HashSet<long> EmittingMaskSet = new HashSet<long>();

	private readonly Dictionary<long, Dictionary<object, object>> HoldKeyHandles = new Dictionary<long, Dictionary<object, object>>();

	private static Dictionary<string, Stat> NameStateMap => _nameStateMap;

	private static Dictionary<MethodInfo, Stat> HandleStatMap => _handleStatMap;

	private Dictionary<long, List<EventHandleEntry>> PendingAddHandles
	{
		get
		{
			if (PendingAddHandlesInternal == null)
			{
				PendingAddHandlesInternal = new Dictionary<long, List<EventHandleEntry>>();
			}
			return PendingAddHandlesInternal;
		}
	}

	private Dictionary<long, List<Delegate>> PendingRemoveHandles
	{
		get
		{
			if (PendingRemoveHandlesInternal == null)
			{
				PendingRemoveHandlesInternal = new Dictionary<long, List<Delegate>>();
			}
			return PendingRemoveHandlesInternal;
		}
	}

	static NumberEvent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private void AddHoldKeyValueToMapInternal(long name, object holdKey, object objectKey, Dictionary<long, Dictionary<object, object>> keyMap)
	{
		if (!keyMap.TryGetValue(name, out Dictionary<object, object> value))
		{
			value = (keyMap[name] = new Dictionary<object, object>());
		}
		value[objectKey] = holdKey;
	}

	private void RemoveHoldKeyValueFromMapInternal(long name, object holdKey, Dictionary<long, Dictionary<object, object>> keyMap)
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

	private object? GetHoldKeyValueOfMapInternal(long name, object holdKey, Dictionary<long, Dictionary<object, object>> keyMap)
	{
		if (!keyMap.TryGetValue(name, out Dictionary<object, object> value))
		{
			return null;
		}
		return value.GetValueOrDefault(holdKey);
	}

	public void AddHoldKeyHandle(long name, object objectKey, object handle)
	{
		AddHoldKeyValueToMapInternal(name, handle, objectKey, HoldKeyHandles);
	}

	public void RemoveHoldKeyHandle(long name, object handle)
	{
		RemoveHoldKeyValueFromMapInternal(name, handle, HoldKeyHandles);
	}

	public object? GetHoldKeyByHandle(long name, object handle)
	{
		return GetHoldKeyValueOfMapInternal(name, handle, HoldKeyHandles);
	}

	public bool Has(long name, Delegate handle)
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

	public bool HasAny(long name)
	{
		if (!Handles.ContainsKey(name))
		{
			return PendingAddHandles.ContainsKey(name);
		}
		return true;
	}

	public bool Add(long name, Delegate handle)
	{
		return AddInternal(name, handle, EHandleType.Forever);
	}

	public bool Once(long name, Delegate handle)
	{
		return AddInternal(name, handle, EHandleType.Once);
	}

	public bool Remove(long name, Delegate handle)
	{
		if (IsRegistered(name, handle))
		{
			return RemoveInternal(name, handle);
		}
		return false;
	}

	private bool IsRegistered(long name, Delegate handle)
	{
		if (!Handles.TryGetValue(name, out List<EventHandleEntry> value) || !value.ContainsHandle(handle))
		{
			if (PendingAddHandlesInternal != null && PendingAddHandlesInternal.TryGetValue(name, out List<EventHandleEntry> value2))
			{
				return value2.ContainsHandle(handle);
			}
			return false;
		}
		return true;
	}

	public bool ClearObject(long name)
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

	public bool Emit(long name)
	{
		return EmitInternal(name, default(EventArgs));
	}

	public bool Emit<T1>(long name, T1 p1)
	{
		return EmitInternal(name, new EventArgs<T1>(p1));
	}

	public bool Emit<T1, T2>(long name, T1 p1, T2 p2)
	{
		return EmitInternal(name, new EventArgs<T1, T2>(p1, p2));
	}

	public bool Emit<T1, T2, T3>(long name, T1 p1, T2 p2, T3 p3)
	{
		return EmitInternal(name, new EventArgs<T1, T2, T3>(p1, p2, p3));
	}

	public bool Emit<T1, T2, T3, T4>(long name, T1 p1, T2 p2, T3 p3, T4 p4)
	{
		return EmitInternal(name, new EventArgs<T1, T2, T3, T4>(p1, p2, p3, p4));
	}

	public bool Emit<T1, T2, T3, T4, T5>(long name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5)
	{
		return EmitInternal(name, new EventArgs<T1, T2, T3, T4, T5>(p1, p2, p3, p4, p5));
	}

	private bool EmitInternal(long name, IEventArgs args)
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
		if (Handles.TryGetValue(name, out List<EventHandleEntry> value))
		{
			Stat stat = null;
			List<Delegate> value2 = null;
			foreach (EventHandleEntry item in value)
			{
				Delegate handle = item.Handle;
				if (value2 == null)
				{
					PendingRemoveHandles.TryGetValue(name, out value2);
				}
				if (value2 == null || !value2.Contains(handle))
				{
					if (item.HandleType == EHandleType.Once)
					{
						RemoveInternal(name, handle);
					}
					Stat stat2 = null;
					try
					{
						args.Invoke(name, handle);
					}
					catch (Exception ex)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("name", name);
						buffer2[1] = ("error", ex.Message);
						instance2.ErrorWithStack((ELogModule)10, (ELogAuthor)1, "事件处理方法执行异常", ex, buffer2);
					}
				}
			}
		}
		SetEmitting(name, isEmitting: false);
		if (PendingRemoveHandles.TryGetValue(name, out List<Delegate> value3))
		{
			foreach (Delegate item2 in value3)
			{
				DoRemove(name, item2);
			}
			value3.Clear();
			PendingRemoveHandles.Remove(name);
		}
		if (PendingAddHandles.TryGetValue(name, out List<EventHandleEntry> value4))
		{
			foreach (EventHandleEntry item3 in value4)
			{
				DoAdd(name, item3.Handle, item3.HandleType);
			}
			value4.Clear();
			PendingAddHandles.Remove(name);
		}
		return true;
	}

	private bool AddInternal(long name, Delegate handle, EHandleType handleType)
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

	private bool DoAdd(long name, Delegate handle, EHandleType handleType)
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

	private bool RemoveInternal(long name, Delegate handle)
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

	private bool DoRemove(long name, Delegate handle)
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

	public bool IsEmitting(long name)
	{
		return EmittingMaskSet.Contains(name);
	}

	private void SetEmitting(long name, bool isEmitting)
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

	public static void CreateStaticDefaultValue()
	{
		_nameStateMap = new Dictionary<string, Stat>();
		_handleStatMap = new Dictionary<MethodInfo, Stat>();
	}

	public static void ResetStaticDefaultValue()
	{
		_nameStateMap = null;
		_handleStatMap = null;
	}
}
