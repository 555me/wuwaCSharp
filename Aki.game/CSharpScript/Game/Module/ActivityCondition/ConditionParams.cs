using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.ActivityCondition;

public sealed class ConditionParams
{
	private readonly Dictionary<string, string> Params = new Dictionary<string, string>();

	internal ConditionParams()
	{
	}

	internal void Initialize(ActivityCondition config)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Params.Clear();
		int paramsLength = config.ParamsLength;
		for (int i = 0; i < paramsLength; i++)
		{
			Nullable val = config.Params(i);
			if (val.HasValue)
			{
				DicStringString value = val.Value;
				if (!string.IsNullOrEmpty(value.Key))
				{
					Dictionary<string, string> dictionary = Params;
					value = val.Value;
					string key = value.Key;
					value = val.Value;
					dictionary[key] = value.Value ?? string.Empty;
				}
			}
		}
	}

	internal void Clear()
	{
		Params.Clear();
	}

	public bool Has(string key)
	{
		return Params.ContainsKey(key);
	}

	public string GetString(string key, string def = "")
	{
		if (Params.TryGetValue(key, out string value) && value != null)
		{
			return value;
		}
		return def;
	}

	public int GetInt(string key, int def = 0)
	{
		if (Params.TryGetValue(key, out string value) && int.TryParse(value, out var result))
		{
			return result;
		}
		return def;
	}

	public bool GetBool(string key, bool def = false)
	{
		if (!Params.TryGetValue(key, out string value) || value == null)
		{
			return def;
		}
		if (bool.TryParse(value, out var result))
		{
			return result;
		}
		if (int.TryParse(value, out var result2))
		{
			return result2 != 0;
		}
		return def;
	}

	public T GetEnum<T>(string key) where T : struct, Enum
	{
		if (Params.TryGetValue(key, out string value) && Enum.TryParse<T>(value, ignoreCase: true, out var result))
		{
			return result;
		}
		return default;
	}

	public List<int> GetIntList(string key)
	{
		List<int> list = new List<int>();
		string text = GetString(key);
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		string[] array = text.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}
}
