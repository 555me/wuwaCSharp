using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayInput<TValue>
{
	private readonly Dictionary<EDropCatchGameplayInputSource, TValue> Values = new Dictionary<EDropCatchGameplayInputSource, TValue>();

	private EDropCatchGameplayInputSource? ActiveSource;

	private Action<EDropCatchGameplayInputSource?>? ActiveSourceCallback;

	public void Init(Action<EDropCatchGameplayInputSource?>? activeSourceCallback = null)
	{
		ActiveSourceCallback = activeSourceCallback;
	}

	public void Set(EDropCatchGameplayInputSource source, TValue value)
	{
		if (!Values.TryGetValue(source, out var value2) || !value2.Equals(value))
		{
			if (Values.ContainsKey(source))
			{
				Values[source] = value;
			}
			else
			{
				Values.Add(source, value);
			}
		}
	}

	public TValue Get(TValue fallback)
	{
		if (ActiveSource.HasValue && Values.TryGetValue(ActiveSource.Value, out var value))
		{
			return value;
		}
		return fallback;
	}

	public void Delete(EDropCatchGameplayInputSource source)
	{
		Values.Remove(source);
	}

	public void OnTick()
	{
		RefreshActiveSource();
	}

	public void RefreshActiveSource()
	{
		EDropCatchGameplayInputSource[] inputPriority = DropCatchDefine.Instance.InputPriority;
		foreach (EDropCatchGameplayInputSource eDropCatchGameplayInputSource in inputPriority)
		{
			if (Values.TryGetValue(eDropCatchGameplayInputSource, out var _))
			{
				ActiveSource = eDropCatchGameplayInputSource;
				break;
			}
		}
		ActiveSourceCallback?.Invoke(ActiveSource);
	}
}
