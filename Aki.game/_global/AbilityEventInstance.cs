using System;
using System.Collections.Generic;

public class AbilityEventInstance
{
	private readonly Dictionary<EAbilityEventName, TargetEmitter> EmitterHolders = new Dictionary<EAbilityEventName, TargetEmitter>();

	public void Add(object target, EAbilityEventName eventType, long key, Delegate callback)
	{
		if (!EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value = new TargetEmitter($"Event{(int)eventType}");
			EmitterHolders[eventType] = value;
		}
		value.Add(target, key, callback);
	}

	public void Emit(object target, EAbilityEventName eventType, long key)
	{
		if (EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value.Emit(target, key);
		}
	}

	public void Emit<T1>(object target, EAbilityEventName eventType, long key, T1 arg1)
	{
		if (EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value.Emit(target, key, arg1);
		}
	}

	public void Emit<T1, T2>(object target, EAbilityEventName eventType, long key, T1 arg1, T2 arg2)
	{
		if (EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value.Emit(target, key, arg1, arg2);
		}
	}

	public void Emit<T1, T2, T3>(object target, EAbilityEventName eventType, long key, T1 arg1, T2 arg2, T3 arg3)
	{
		if (EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value.Emit(target, key, arg1, arg2, arg3);
		}
	}

	public void Emit<T1, T2, T3, T4>(object target, EAbilityEventName eventType, long key, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		if (EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value.Emit(target, key, arg1, arg2, arg3, arg4);
		}
	}

	public void Emit<T1, T2, T3, T4, T5>(object target, EAbilityEventName eventType, long key, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		if (EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value.Emit(target, key, arg1, arg2, arg3, arg4, arg5);
		}
	}

	public void Remove(object target, EAbilityEventName eventType, long key, Delegate callback)
	{
		if (EmitterHolders.TryGetValue(eventType, out TargetEmitter value))
		{
			value.Remove(target, key, callback);
		}
	}

	public bool HasListener(EAbilityEventName eventType)
	{
		return EmitterHolders.ContainsKey(eventType);
	}
}
