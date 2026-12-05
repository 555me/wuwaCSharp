using System;
using System.Collections.Generic;

public class TargetEmitter
{
	protected readonly WeakMap<object, NumberEvent> Emitters = new WeakMap<object, NumberEvent>();

	private readonly Dictionary<long, string> EnumMapping = new Dictionary<long, string>();

	private readonly string Name;

	public TargetEmitter(string name)
	{
		Name = name;
	}

	private void MarkEnum(long key)
	{
		if (!EnumMapping.ContainsKey(key))
		{
			EnumMapping[key] = $"{Name}_{key}";
		}
	}

	public void Add(object target, long key, Delegate callback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		MarkEnum(key);
		NumberEvent val = default;
		if (!Emitters.TryGetValue(target, ref val))
		{
			val = new NumberEvent();
			Emitters.Set(target, val);
		}
		val.Add(key, callback);
	}

	public void Emit(object target, long key)
	{
		MarkEnum(key);
		NumberEvent val = default;
		if (Emitters.TryGetValue(target, ref val))
		{
			if (val.IsEmitting(key))
			{
				Log.Instance.Warn((ELogModule)10, (ELogAuthor)86, "技能事件重复发送", new ReadOnlySpan<(string, object)>(("name", (object)EnumMapping[key])));
			}
			else
			{
				val.Emit(key);
			}
		}
	}

	public void Emit<T1>(object target, long key, T1 p1)
	{
		MarkEnum(key);
		NumberEvent val = default;
		if (Emitters.TryGetValue(target, ref val))
		{
			if (val.IsEmitting(key))
			{
				Log.Instance.Warn((ELogModule)10, (ELogAuthor)86, "技能事件重复发送", new ReadOnlySpan<(string, object)>(("name", (object)EnumMapping[key])));
			}
			else
			{
				val.Emit<T1>(key, p1);
			}
		}
	}

	public void Emit<T1, T2>(object target, long key, T1 p1, T2 p2)
	{
		MarkEnum(key);
		NumberEvent val = default;
		if (Emitters.TryGetValue(target, ref val))
		{
			if (val.IsEmitting(key))
			{
				Log.Instance.Warn((ELogModule)10, (ELogAuthor)86, "技能事件重复发送", new ReadOnlySpan<(string, object)>(("name", (object)EnumMapping[key])));
			}
			else
			{
				val.Emit<T1, T2>(key, p1, p2);
			}
		}
	}

	public void Emit<T1, T2, T3>(object target, long key, T1 p1, T2 p2, T3 p3)
	{
		MarkEnum(key);
		NumberEvent val = default;
		if (Emitters.TryGetValue(target, ref val))
		{
			if (val.IsEmitting(key))
			{
				Log.Instance.Warn((ELogModule)10, (ELogAuthor)86, "技能事件重复发送", new ReadOnlySpan<(string, object)>(("name", (object)EnumMapping[key])));
			}
			else
			{
				val.Emit<T1, T2, T3>(key, p1, p2, p3);
			}
		}
	}

	public void Emit<T1, T2, T3, T4>(object target, long key, T1 p1, T2 p2, T3 p3, T4 p4)
	{
		MarkEnum(key);
		NumberEvent val = default;
		if (Emitters.TryGetValue(target, ref val))
		{
			if (val.IsEmitting(key))
			{
				Log.Instance.Warn((ELogModule)10, (ELogAuthor)86, "技能事件重复发送", new ReadOnlySpan<(string, object)>(("name", (object)EnumMapping[key])));
			}
			else
			{
				val.Emit<T1, T2, T3, T4>(key, p1, p2, p3, p4);
			}
		}
	}

	public void Emit<T1, T2, T3, T4, T5>(object target, long key, T1 p1, T2 p2, T3 p3, T4 p4, T5 p5)
	{
		MarkEnum(key);
		NumberEvent val = default;
		if (Emitters.TryGetValue(target, ref val))
		{
			if (val.IsEmitting(key))
			{
				Log.Instance.Warn((ELogModule)10, (ELogAuthor)86, "技能事件重复发送", new ReadOnlySpan<(string, object)>(("name", (object)EnumMapping[key])));
			}
			else
			{
				val.Emit<T1, T2, T3, T4, T5>(key, p1, p2, p3, p4, p5);
			}
		}
	}

	public void Remove(object target, long key, Delegate callback)
	{
		MarkEnum(key);
		NumberEvent val = default;
		if (Emitters.TryGetValue(target, ref val))
		{
			val.Remove(key, callback);
		}
	}
}
