using System;
using System.Collections.Generic;

namespace CSharpScript.Core.Config;

public class ConfigReloadHub : IStaticVariableResetter
{
	private static readonly Dictionary<string, HashSet<Action>> Callbacks;

	static ConfigReloadHub()
	{
		Callbacks = new Dictionary<string, HashSet<Action>>();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Callbacks.Clear();
	}

	public static void RegisterReloadCallback(string dbName, Action callback)
	{
		if (string.IsNullOrWhiteSpace(dbName))
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)103, "[ConfigReloadHub] RegisterReloadCallback dbName 无效", ("dbName", (object)dbName));
			return;
		}
		if (!Callbacks.TryGetValue(dbName, out HashSet<Action> value))
		{
			value = new HashSet<Action>();
			Callbacks[dbName] = value;
		}
		value.Add(callback);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("db", dbName);
		buffer[1] = ("当前回调数量", value.Count);
		instance.Info((ELogModule)13, (ELogAuthor)103, "[热更] 已注册热更回调", buffer);
	}

	public static void UnregisterReloadCallback(string dbName, Action callback)
	{
		bool flag = Callbacks.TryGetValue(dbName, out HashSet<Action> value);
		if (flag)
		{
			value.Remove(callback);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("db", dbName);
		buffer[1] = ("剩余回调数量", flag ? value.Count : (-1));
		instance.Info((ELogModule)13, (ELogAuthor)103, "[热更] 已注销热更回调", buffer);
	}

	public static void EmitReload(string dbName)
	{
		bool flag = Callbacks.TryGetValue(dbName, out HashSet<Action> value);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("db", dbName);
		buffer[1] = ("待执行回调数量", flag ? value.Count : 0);
		instance.Info((ELogModule)13, (ELogAuthor)103, "[热更] 开始触发热更回调", buffer);
		if (!flag || value.Count == 0)
		{
			return;
		}
		foreach (Action item in value)
		{
			try
			{
				item();
			}
			catch (Exception ex)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("dbName", dbName);
				buffer2[1] = ("error", ex.ToString());
				instance2.Error((ELogModule)13, (ELogAuthor)103, "[ConfigReloadHub] 重载回调执行失败", buffer2);
			}
		}
		Log.Instance.Info((ELogModule)13, (ELogAuthor)103, "[ConfigReloadHub] 已触发重载回调", ("dbName", (object)dbName));
	}
}
