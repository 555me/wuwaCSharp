using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;

namespace CSharpScript.Game.Controller;

public class CustomKeyActionData
{
	private readonly Dictionary<string, HashSet<string>> CustomKeyActionMap = new Dictionary<string, HashSet<string>>();

	private readonly HashSet<string> CacheReasonSet = new HashSet<string>();

	private readonly HashSet<string> DisableActionSet = new HashSet<string>();

	public void SetCustomAction(string keyName, string actionName)
	{
		if (!CustomKeyActionMap.TryGetValue(keyName, out HashSet<string> value))
		{
			value = new HashSet<string>();
			CustomKeyActionMap.Add(keyName, value);
		}
		value.Add(actionName);
	}

	public void ResetAllCustomAction(string keyName)
	{
		CustomKeyActionMap.Remove(keyName);
	}

	public void ResetCustomAction(string keyName, string actionName)
	{
		if (CustomKeyActionMap.TryGetValue(keyName, out HashSet<string> value))
		{
			value.Remove(actionName);
		}
	}

	public IReadOnlySet<string>? GetCustomActionName(string keyName)
	{
		if (CacheReasonSet.Count > 0)
		{
			return null;
		}
		if (!CustomKeyActionMap.TryGetValue(keyName, out HashSet<string> value))
		{
			return null;
		}
		return value;
	}

	public List<string>? GetCurrentPlatformCustomActionKeyNameList(string actionName)
	{
		if (CustomKeyActionMap == null)
		{
			return null;
		}
		bool flag = Info.Instance.IsInKeyBoard();
		bool flag2 = Info.Instance.IsInGamepad();
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, HashSet<string>> item in CustomKeyActionMap)
		{
			string key = item.Key;
			if (item.Value.Contains(actionName))
			{
				if (flag && InputSettings.Instance.IsKeyboardKey(key))
				{
					list.Add(key);
				}
				else if (flag2 && InputSettings.Instance.IsGamepadKey(key))
				{
					list.Add(key);
				}
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	public void SetActionEnable(string actionName, bool bEnable)
	{
		if (bEnable)
		{
			DisableActionSet.Remove(actionName);
		}
		else
		{
			DisableActionSet.Add(actionName);
		}
	}

	public bool IsActionEnable(string actionName)
	{
		if (CacheReasonSet.Count > 0)
		{
			return true;
		}
		return !DisableActionSet.Contains(actionName);
	}

	public void DisableCustomInputData(string reason)
	{
		CacheReasonSet.Add(reason);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("CacheReasonSet", CacheReasonSet);
		instance.Info((ELogModule)32, (ELogAuthor)10, "[CustomAction]临时禁用自定义输入数据", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void EnableCustomInputData(string reason)
	{
		CacheReasonSet.Remove(reason);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("CacheReasonSet", CacheReasonSet);
		instance.Info((ELogModule)32, (ELogAuthor)10, "[CustomAction]恢复使用自定义输入数据", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void Clear()
	{
		CustomKeyActionMap.Clear();
		CacheReasonSet.Clear();
		DisableActionSet.Clear();
	}
}
