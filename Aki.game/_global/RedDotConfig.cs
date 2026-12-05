using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RedDotConfig : ConfigBase
{
	private static RedDotConfig? _Instance;

	public static RedDotConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	public static Dictionary<ERedDotName, ERedDotName?> GetRelativeNameMap()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ERedDotName, ERedDotName?> dictionary = new Dictionary<ERedDotName, ERedDotName?>();
		foreach (RedDot config in ConfigRedDotByRelativeName.GetConfigList(true))
		{
			RedDot current = config;
			if (Enum.TryParse<ERedDotName>(current.Name, out var result) && Enum.TryParse<ERedDotName>(current.RelativeName, out var result2))
			{
				dictionary.Add(result, result2);
			}
		}
		return dictionary;
	}

	public static RedDotConfig GetOrCreateInstance()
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
		_Instance = new RedDotConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RedDotConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
