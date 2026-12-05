using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Common.Event;

public class EventSystem : Singleton
{
	private readonly Event<EEventName, Delegate> EventInstance = new Event<EEventName, Delegate>();

	private readonly WeakMap<object, Event<EEventName, Delegate>> TargetEvents = new WeakMap<object, Event<EEventName, Delegate>>();

	private readonly WeakMap<object, List<IEventSystemCacheKeyNode>> TargetToEventsKeyCache = new WeakMap<object, List<IEventSystemCacheKeyNode>>();

	private readonly Stat RemoveStat = Stat.Create("EventSystem.RemoveWithTargetUseKey", "", "");

	private static EventSystem? _instance;

	public static EventSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EventSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Has(EEventName name, Delegate handle)
	{
		return EventInstance.Has(name, handle);
	}

	public bool Has(EEventName name, Action handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool Has<T1>(EEventName name, Action<T1> handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool Has<T1, T2>(EEventName name, Action<T1, T2> handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool Has<T1, T2, T3>(EEventName name, Action<T1, T2, T3> handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool Has<T1, T2, T3, T4>(EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool Has<T1, T2, T3, T4, T5>(EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool Has<T1, T2, T3, T4, T5, T6>(EEventName name, Action<T1, T2, T3, T4, T5, T6> handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool Has<T1, T2, T3, T4, T5, T6, T7>(EEventName name, Action<T1, T2, T3, T4, T5, T6, T7> handle)
	{
		return Has(name, (Delegate)handle);
	}

	public bool HasAny(EEventName name)
	{
		return EventInstance.HasAny(name);
	}

	public bool HasAnyWithTarget(object target, EEventName name)
	{
		return GetTargetEvent(target)?.HasAny(name) ?? false;
	}

	public void RemoveTargetEvents(object target)
	{
		TargetEvents.Remove(target);
	}

	public bool HasWithTarget(object target, EEventName name, Delegate handle)
	{
		return GetTargetEvent(target)?.Has(name, handle) ?? false;
	}

	public bool HasWithTarget(object target, EEventName name, Action handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool HasWithTarget<T1>(object target, EEventName name, Action<T1> handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool HasWithTarget<T1, T2>(object target, EEventName name, Action<T1, T2> handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool HasWithTarget<T1, T2, T3>(object target, EEventName name, Action<T1, T2, T3> handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool HasWithTarget<T1, T2, T3, T4>(object target, EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool HasWithTarget<T1, T2, T3, T4, T5>(object target, EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool HasWithTarget<T1, T2, T3, T4, T5, T6>(object target, EEventName name, Action<T1, T2, T3, T4, T5, T6> handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool HasWithTarget<T1, T2, T3, T4, T5, T6, T7>(object target, EEventName name, Action<T1, T2, T3, T4, T5, T6, T7> handle)
	{
		return HasWithTarget(target, name, (Delegate)handle);
	}

	public bool Add(EEventName name, Delegate handle)
	{
		return EventInstance.Add(name, handle);
	}

	public bool Add(EEventName name, GenericEventHandler handle)
	{
		return EventInstance.Add(name, (Delegate)(object)handle);
	}

	public bool AddWithTargetUseHoldKey(object key, object target, EEventName name, Delegate handle)
	{
		Event<EEventName, Delegate> orCreateTargetEvent = GetOrCreateTargetEvent(target);
		if (!orCreateTargetEvent.Add(name, handle))
		{
			return false;
		}
		List<IEventSystemCacheKeyNode> list = default;
		TargetToEventsKeyCache.TryGetValue(key, ref list);
		if (list == null)
		{
			list = new List<IEventSystemCacheKeyNode>();
			TargetToEventsKeyCache.Set(key, list);
		}
		orCreateTargetEvent.AddHoldKeyHandle<EEventName>(name, key, (object)handle);
		list.Add(new EventSystemCacheKeyNode
		{
			Key = key,
			Handle = handle,
			Target = target,
			EventName = name
		});
		return true;
	}

	public bool AddWithTarget(object target, EEventName name, Delegate handle)
	{
		return GetOrCreateTargetEvent(target).Add(name, handle);
	}

	public bool Once(EEventName name, Delegate handle)
	{
		return EventInstance.Once(name, handle);
	}

	public bool Once(EEventName name, Action handle)
	{
		return Once(name, (Delegate)handle);
	}

	public bool Once<T1>(EEventName name, Action<T1> handle)
	{
		return Once(name, (Delegate)handle);
	}

	public bool Once<T1, T2>(EEventName name, Action<T1, T2> handle)
	{
		return Once(name, (Delegate)handle);
	}

	public bool Once<T1, T2, T3>(EEventName name, Action<T1, T2, T3> handle)
	{
		return Once(name, (Delegate)handle);
	}

	public bool Once<T1, T2, T3, T4>(EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return Once(name, (Delegate)handle);
	}

	public bool Once<T1, T2, T3, T4, T5>(EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return Once(name, (Delegate)handle);
	}

	public bool OnceWithTarget(object target, EEventName name, Delegate handle)
	{
		return GetOrCreateTargetEvent(target).Once(name, handle);
	}

	public bool OnceWithTarget<T1>(object target, EEventName name, Action<T1> handle)
	{
		return OnceWithTarget(target, name, (Delegate)handle);
	}

	public bool OnceWithTarget<T1, T2>(object target, EEventName name, Action<T1, T2> handle)
	{
		return OnceWithTarget(target, name, (Delegate)handle);
	}

	public bool OnceWithTarget<T1, T2, T3>(object target, EEventName name, Action<T1, T2, T3> handle)
	{
		return OnceWithTarget(target, name, (Delegate)handle);
	}

	public bool OnceWithTarget<T1, T2, T3, T4>(object target, EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return OnceWithTarget(target, name, (Delegate)handle);
	}

	public bool OnceWithTarget<T1, T2, T3, T4, T5>(object target, EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return OnceWithTarget(target, name, (Delegate)handle);
	}

	public bool Remove(EEventName name, Delegate handle)
	{
		return EventInstance.Remove(name, handle);
	}

	public bool Remove(EEventName name, GenericEventHandler handle)
	{
		return Remove(name, (Delegate)(object)handle);
	}

	public bool Remove(EEventName name, Action handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool Remove<T1>(EEventName name, Action<T1> handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool Remove<T1, T2>(EEventName name, Action<T1, T2> handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool Remove<T1, T2, T3>(EEventName name, Action<T1, T2, T3> handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool Remove<T1, T2, T3, T4>(EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool Remove<T1, T2, T3, T4, T5>(EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool Remove<T1, T2, T3, T4, T5, T6>(EEventName name, Action<T1, T2, T3, T4, T5, T6> handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool Remove<T1, T2, T3, T4, T5, T6, T7>(EEventName name, Action<T1, T2, T3, T4, T5, T6, T7> handle)
	{
		return Remove(name, (Delegate)handle);
	}

	public bool RemoveWithTarget(object target, EEventName name, Delegate handle)
	{
		return GetTargetEvent(target)?.Remove(name, handle) ?? false;
	}

	public bool RemoveWithTarget(object target, EEventName name, Action handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	public bool RemoveWithTarget<T1>(object target, EEventName name, Action<T1> handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	public bool RemoveWithTarget<T1, T2>(object target, EEventName name, Action<T1, T2> handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	public bool RemoveWithTarget<T1, T2, T3>(object target, EEventName name, Action<T1, T2, T3> handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	public bool RemoveWithTarget<T1, T2, T3, T4>(object target, EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	public bool RemoveWithTarget<T1, T2, T3, T4, T5>(object target, EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	public bool RemoveWithTarget<T1, T2, T3, T4, T5, T6>(object target, EEventName name, Action<T1, T2, T3, T4, T5, T6> handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	public bool RemoveWithTarget<T1, T2, T3, T4, T5, T6, T7>(object target, EEventName name, Action<T1, T2, T3, T4, T5, T6, T7> handle)
	{
		return RemoveWithTarget(target, name, (Delegate)handle);
	}

	private bool RemoveWithTargetUseKeyInternal(object key, object target, EEventName name, Delegate handle)
	{
		List<IEventSystemCacheKeyNode> list = default;
		TargetToEventsKeyCache.TryGetValue(key, ref list);
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IEventSystemCacheKeyNode eventSystemCacheKeyNode = list[i];
			if (eventSystemCacheKeyNode.Handle == handle && eventSystemCacheKeyNode.EventName.Equals(name) && eventSystemCacheKeyNode.Target == target)
			{
				list.RemoveAt(i);
				Event<EEventName, Delegate> targetEvent = GetTargetEvent(target);
				if (targetEvent != null)
				{
					targetEvent.Remove(name, handle);
					targetEvent.RemoveHoldKeyHandle(name, (object)handle);
				}
				if (list.Count == 0)
				{
					TargetToEventsKeyCache.Remove(key);
				}
				return true;
			}
		}
		return false;
	}

	public bool RemoveWithTargetUseKey(object key, object target, EEventName name, Delegate handle)
	{
		return RemoveWithTargetUseKeyInternal(key, target, name, handle);
	}

	public bool RemoveWithTargetUseKey<T1>(object key, object target, EEventName name, Action<T1> handle)
	{
		return RemoveWithTargetUseKey(key, target, name, (Delegate)handle);
	}

	public bool RemoveWithTargetUseKey<T1, T2>(object key, object target, EEventName name, Action<T1, T2> handle)
	{
		return RemoveWithTargetUseKey(key, target, name, (Delegate)handle);
	}

	public bool RemoveWithTargetUseKey<T1, T2, T3>(object key, object target, EEventName name, Action<T1, T2, T3> handle)
	{
		return RemoveWithTargetUseKey(key, target, name, (Delegate)handle);
	}

	public bool RemoveWithTargetUseKey<T1, T2, T3, T4>(object key, object target, EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return RemoveWithTargetUseKey(key, target, name, (Delegate)handle);
	}

	public bool RemoveWithTargetUseKey<T1, T2, T3, T4, T5>(object key, object target, EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return RemoveWithTargetUseKey(key, target, name, (Delegate)handle);
	}

	public bool RemoveAllTargetUseKey(object key)
	{
		List<IEventSystemCacheKeyNode> list = default;
		TargetToEventsKeyCache.TryGetValue(key, ref list);
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IEventSystemCacheKeyNode eventSystemCacheKeyNode = list[i];
			Event<EEventName, Delegate> targetEvent = GetTargetEvent(eventSystemCacheKeyNode.Target);
			if (targetEvent != null)
			{
				targetEvent.Remove(eventSystemCacheKeyNode.EventName, eventSystemCacheKeyNode.Handle);
				targetEvent.RemoveHoldKeyHandle(eventSystemCacheKeyNode.EventName, (object)eventSystemCacheKeyNode.Handle);
			}
		}
		TargetToEventsKeyCache.Remove(key);
		return true;
	}

	public bool Emit(EEventName name)
	{
		try
		{
			return EventInstance.Emit(name);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool Emit<T1>(EEventName name, T1 p1)
	{
		try
		{
			return EventInstance.Emit<T1>(name, p1);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit<T>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool Emit<T1, T2>(EEventName name, T1 p1, T2 p2)
	{
		try
		{
			return EventInstance.Emit<T1, T2>(name, p1, p2);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit<T1,T2>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool Emit<T1, T2, T3>(EEventName name, T1 p1, T2 p2, T3 p3)
	{
		try
		{
			return EventInstance.Emit<T1, T2, T3>(name, p1, p2, p3);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit<T1,T2,T3>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool Emit<T1, T2, T3, T4>(EEventName name, T1 p1, T2 p2, T3 p3, T4 p4)
	{
		try
		{
			return EventInstance.Emit<T1, T2, T3, T4>(name, p1, p2, p3, p4);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit<T1,T2,T3,T4>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool Emit<T1, T2, T3, T4, T5>(EEventName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5)
	{
		try
		{
			return EventInstance.Emit<T1, T2, T3, T4, T5>(name, p1, p2, p3, p4, p5);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit<T1,T2,T3,T4,T5>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool Emit<T1, T2, T3, T4, T5, T6>(EEventName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6)
	{
		try
		{
			return EventInstance.Emit<T1, T2, T3, T4, T5, T6>(name, p1, p2, p3, p4, p5, p6);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit<T1,T2,T3,T4,T5,T6>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool Emit<T1, T2, T3, T4, T5, T6, T7>(EEventName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6, T7 p7)
	{
		try
		{
			return EventInstance.Emit<T1, T2, T3, T4, T5, T6, T7>(name, p1, p2, p3, p4, p5, p6, p7);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::Emit<T1,T2,T3,T4,T5,T6,T7>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget(object target, EEventName name)
	{
		try
		{
			return GetTargetEvent(target)?.Emit(name) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget<T1>(object target, EEventName name, T1 p1)
	{
		try
		{
			return GetTargetEvent(target)?.Emit<T1>(name, p1) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget<T1>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget<T1, T2>(object target, EEventName name, T1 p1, T2 p2)
	{
		try
		{
			return GetTargetEvent(target)?.Emit<T1, T2>(name, p1, p2) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget<T1,T2>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget<T1, T2, T3>(object target, EEventName name, T1 p1, T2 p2, T3 p3)
	{
		try
		{
			return GetTargetEvent(target)?.Emit<T1, T2, T3>(name, p1, p2, p3) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget<T1,T2,T3>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget<T1, T2, T3, T4>(object target, EEventName name, T1 p1, T2 p2, T3 p3, T4 p4)
	{
		try
		{
			return GetTargetEvent(target)?.Emit<T1, T2, T3, T4>(name, p1, p2, p3, p4) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget<T1,T2,T3,T4>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget<T1, T2, T3, T4, T5>(object target, EEventName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5)
	{
		try
		{
			return GetTargetEvent(target)?.Emit<T1, T2, T3, T4, T5>(name, p1, p2, p3, p4, p5) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget<T1,T2,T3,T4,T5>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget<T1, T2, T3, T4, T5, T6>(object target, EEventName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6)
	{
		try
		{
			return GetTargetEvent(target)?.Emit<T1, T2, T3, T4, T5, T6>(name, p1, p2, p3, p4, p5, p6) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget<T1,T2,T3,T4,T5,T6>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public bool EmitWithTarget<T1, T2, T3, T4, T5, T6, T7>(object target, EEventName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6, T7 p7)
	{
		try
		{
			return GetTargetEvent(target)?.Emit<T1, T2, T3, T4, T5, T6, T7>(name, p1, p2, p3, p4, p5, p6, p7) ?? false;
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "[EventSystem::EmitWithTarget<T1,T2,T3,T4,T5,T6,T7>]throw exception", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public void EmitWithTargets(object[]? targetList, EEventName name)
	{
		if (targetList != null && targetList.Length != 0)
		{
			foreach (object target in targetList)
			{
				GetTargetEvent(target)?.Emit(name);
			}
		}
	}

	public void EmitWithTargets<T1>(object[]? targetList, EEventName name, T1 p1)
	{
		if (targetList != null && targetList.Length != 0)
		{
			foreach (object target in targetList)
			{
				GetTargetEvent(target)?.Emit<T1>(name, p1);
			}
		}
	}

	public void EmitWithTargets<T1, T2>(object[]? targetList, EEventName name, T1 p1, T2 p2)
	{
		if (targetList != null && targetList.Length != 0)
		{
			foreach (object target in targetList)
			{
				GetTargetEvent(target)?.Emit<T1, T2>(name, p1, p2);
			}
		}
	}

	public void EmitWithTargets<T1, T2, T3>(object[]? targetList, EEventName name, T1 p1, T2 p2, T3 p3)
	{
		if (targetList != null && targetList.Length != 0)
		{
			foreach (object target in targetList)
			{
				GetTargetEvent(target)?.Emit<T1, T2, T3>(name, p1, p2, p3);
			}
		}
	}

	public void EmitWithTargets<T1, T2, T3, T4>(object[]? targetList, EEventName name, T1 p1, T2 p2, T3 p3, T4 p4)
	{
		if (targetList != null && targetList.Length != 0)
		{
			foreach (object target in targetList)
			{
				GetTargetEvent(target)?.Emit<T1, T2, T3, T4>(name, p1, p2, p3, p4);
			}
		}
	}

	public void EmitWithTargets<T1, T2, T3, T4, T5>(object[]? targetList, EEventName name, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5)
	{
		if (targetList != null && targetList.Length != 0)
		{
			foreach (object target in targetList)
			{
				GetTargetEvent(target)?.Emit<T1, T2, T3, T4, T5>(name, p1, p2, p3, p4, p5);
			}
		}
	}

	private Event<EEventName, Delegate>? GetTargetEvent(object? target)
	{
		if (target == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)1, "事件系统目标不存在，请检查目标", new ReadOnlySpan<(string, object)>(("target", target)));
			return null;
		}
		Event<EEventName, Delegate> result = default;
		TargetEvents.TryGetValue(target, ref result);
		return result;
	}

	private Event<EEventName, Delegate> GetOrCreateTargetEvent(object target)
	{
		Event<EEventName, Delegate> val = GetTargetEvent(target);
		if (val == null)
		{
			val = new Event<EEventName, Delegate>();
			TargetEvents.Set(target, val);
		}
		return val;
	}

	public bool Add(EEventName name, Action handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool Add<T1>(EEventName name, Action<T1> handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool Add<T1, T2>(EEventName name, Action<T1, T2> handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool Add<T1, T2, T3>(EEventName name, Action<T1, T2, T3> handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool Add<T1, T2, T3, T4>(EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool Add<T1, T2, T3, T4, T5>(EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool Add<T1, T2, T3, T4, T5, T6>(EEventName name, Action<T1, T2, T3, T4, T5, T6> handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool Add<T1, T2, T3, T4, T5, T6, T7>(EEventName name, Action<T1, T2, T3, T4, T5, T6, T7> handle)
	{
		return Add(name, (Delegate)handle);
	}

	public bool AddWithTarget(object target, EEventName name, Action handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTarget<T1>(object target, EEventName name, Action<T1> handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTarget<T1, T2>(object target, EEventName name, Action<T1, T2> handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTarget<T1, T2, T3>(object target, EEventName name, Action<T1, T2, T3> handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTarget<T1, T2, T3, T4>(object target, EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTarget<T1, T2, T3, T4, T5>(object target, EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTarget<T1, T2, T3, T4, T5, T6>(object target, EEventName name, Action<T1, T2, T3, T4, T5, T6> handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTarget<T1, T2, T3, T4, T5, T6, T7>(object target, EEventName name, Action<T1, T2, T3, T4, T5, T6, T7> handle)
	{
		return AddWithTarget(target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey(object key, object target, EEventName name, Action handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey<T1>(object key, object target, EEventName name, Action<T1> handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey<T1, T2>(object key, object target, EEventName name, Action<T1, T2> handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey<T1, T2, T3>(object key, object target, EEventName name, Action<T1, T2, T3> handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey<T1, T2, T3, T4>(object key, object target, EEventName name, Action<T1, T2, T3, T4> handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey<T1, T2, T3, T4, T5>(object key, object target, EEventName name, Action<T1, T2, T3, T4, T5> handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey<T1, T2, T3, T4, T5, T6>(object key, object target, EEventName name, Action<T1, T2, T3, T4, T5, T6> handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithTargetUseHoldKey<T1, T2, T3, T4, T5, T6, T7>(object key, object target, EEventName name, Action<T1, T2, T3, T4, T5, T6, T7> handle)
	{
		return AddWithTargetUseHoldKey(key, target, name, (Delegate)handle);
	}

	public bool AddWithCondition<T1>(EEventName name, Action<T1> handle, T1 conditionParam)
	{
		if (conditionParam == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "添加条件监听事件时，条件参数为空", new ReadOnlySpan<(string, object)>(("name", (object)name)));
			return false;
		}
		return EventInstance.AddWithCondition<T1>(name, (Delegate)handle, conditionParam);
	}

	public bool OnceWithCondition<T1>(EEventName name, Action<T1> handle, T1 conditionParam)
	{
		if (conditionParam == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "添加一次性条件监听事件时，条件参数为空", new ReadOnlySpan<(string, object)>(("name", (object)name)));
			return false;
		}
		return EventInstance.OnceWithCondition<T1>(name, (Delegate)handle, conditionParam);
	}

	public bool RemoveWithCondition<T1>(EEventName name, Action<T1> handle, T1 conditionParam)
	{
		if (conditionParam == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "移除条件监听事件时，条件参数为空", new ReadOnlySpan<(string, object)>(("name", (object)name)));
			return false;
		}
		return EventInstance.RemoveWithCondition<T1>(name, (Delegate)handle, conditionParam);
	}

	public bool HasWithCondition<T1>(EEventName name, Action<T1> handle, T1 conditionParam)
	{
		if (conditionParam == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)19, "检查条件监听事件时，条件参数为空", new ReadOnlySpan<(string, object)>(("name", (object)name)));
			return false;
		}
		return EventInstance.HasWithCondition<T1>(name, (Delegate)handle, conditionParam);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EventSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EventSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
