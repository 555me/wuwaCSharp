using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class TriggerEventHelper : IStaticVariableResetter
{
	private static WeakMap<object, Dictionary<EEventName, Dictionary<Delegate, Action<EEventName, IReadOnlyList<object>>>>>? ForwardListenerMap;

	private static WeakMap<object, Dictionary<EEventName, Dictionary<Delegate, Action<EEventName, IReadOnlyList<object>>>>> ForwardListenerMapAccessor => ForwardListenerMap;

	static TriggerEventHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ForwardListenerMap = new WeakMap<object, Dictionary<EEventName, Dictionary<Delegate, Action<EEventName, IReadOnlyList<object>>>>>();
	}

	public static void ResetStaticDefaultValue()
	{
		ForwardListenerMap = null;
	}

	public static void AddWithTarget(object entity, EEventName eventName, Delegate listener)
	{
		EventSystem.Instance.AddWithTarget(entity, eventName, listener);
		Action<EEventName, IReadOnlyList<object>> action = (EEventName originalEventName, IReadOnlyList<object> args) =>
		{
			if (originalEventName == eventName)
			{
				listener.DynamicInvoke((args is object[] array) ? array : new List<object>(args).ToArray());
			}
		};
		Dictionary<EEventName, Dictionary<Delegate, Action<EEventName, IReadOnlyList<object>>>> dictionary = default;
		if (!ForwardListenerMapAccessor.TryGetValue(entity, ref dictionary))
		{
			dictionary = new Dictionary<EEventName, Dictionary<Delegate, Action<EEventName, IReadOnlyList<object>>>>();
			ForwardListenerMapAccessor.Set(entity, dictionary);
		}
		if (!dictionary.TryGetValue(eventName, out var value))
		{
			value = new Dictionary<Delegate, Action<EEventName, IReadOnlyList<object>>>();
			dictionary[eventName] = value;
		}
		value[listener] = action;
		EventSystem.Instance.AddWithTarget(entity, EEventName.FollowShooterForwardEvent, action);
	}

	public static void RemoveWithTarget(object entity, EEventName eventName, Delegate listener)
	{
		EventSystem.Instance.RemoveWithTarget(entity, eventName, listener);
		Dictionary<EEventName, Dictionary<Delegate, Action<EEventName, IReadOnlyList<object>>>> dictionary = default;
		if (ForwardListenerMapAccessor.TryGetValue(entity, ref dictionary) && dictionary.TryGetValue(eventName, out var value) && value.TryGetValue(listener, out var value2))
		{
			EventSystem.Instance.RemoveWithTarget(entity, EEventName.FollowShooterForwardEvent, value2);
			value.Remove(listener);
			if (value.Count == 0)
			{
				dictionary.Remove(eventName);
			}
			if (dictionary.Count == 0)
			{
				ForwardListenerMapAccessor.Remove(entity);
			}
		}
	}

	public static bool HasWithTarget(object entity, EEventName eventName, Delegate listener)
	{
		return EventSystem.Instance.HasWithTarget(entity, eventName, listener);
	}
}
