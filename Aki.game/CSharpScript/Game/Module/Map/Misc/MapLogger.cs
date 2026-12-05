using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.Misc;

public static class MapLogger
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<object, int> LogCounterMap = new Dictionary<object, int>();

	public static void Clear()
	{
		LogCounterMap.Clear();
	}

	public static void Debug(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void DebugOnce(object key, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLogExceedsLimit(key))
		{
			Debug(author, message, pairs);
			CountLog(key);
		}
	}

	public static void Info(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)57, author, message, pairs);
	}

	public static void InfoOnce(object key, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLogExceedsLimit(key))
		{
			Info(author, message, pairs);
			CountLog(key);
		}
	}

	public static void Warn(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Warn((ELogModule)57, author, message, pairs);
	}

	public static void WarnOnce(object key, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLogExceedsLimit(key))
		{
			Warn(author, message, pairs);
			CountLog(key);
		}
	}

	public static void Error(ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Error((ELogModule)57, author, message, pairs);
	}

	public static void ErrorOnce(object key, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLogExceedsLimit(key))
		{
			Error(author, message, pairs);
			CountLog(key);
		}
	}

	private static bool IsLogExceedsLimit(object key, int limit = 1)
	{
		if (!LogCounterMap.TryGetValue(key, out var value))
		{
			return false;
		}
		return value >= limit;
	}

	private static void CountLog(object key)
	{
		int valueOrDefault = LogCounterMap.GetValueOrDefault(key, 0);
		valueOrDefault = (LogCounterMap[key] = valueOrDefault + 1);
	}
}
