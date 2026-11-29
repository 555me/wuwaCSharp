using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay.TuningStand;

[Config(0)]
public class TuningStandConfig : ConfigBase
{
	protected Dictionary<string, string>? CacheMap;

	private static TuningStandConfig? _Instance;

	public static TuningStandConfig Instance => _Instance;

	public string? GetEvent(string node)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (CacheMap == null)
		{
			CacheMap = new Dictionary<string, string>();
			IReadOnlyList<TuningNode> configList = ConfigTuningNodeByAll.GetConfigList(true);
			if (configList != null)
			{
				foreach (TuningNode item in configList)
				{
					TuningNode current = item;
					CacheMap[current.Desc] = current.AkEvent;
				}
			}
		}
		if (!CacheMap.TryGetValue(node, out string value))
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)78, "No TuningNode Config", new ReadOnlySpan<(string, object)>(("TuningNode", (object)node)));
			return null;
		}
		return value;
	}

	public static TuningStandConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TuningStandConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TuningStandConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
