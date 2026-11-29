using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class HelpConfig : ConfigBase
{
	private static HelpConfig? _Instance;

	public static HelpConfig Instance => _Instance;

	public IReadOnlyList<HelpText>? GetHelpContentInfoByGroupId(int groupId)
	{
		return ConfigHelpTextByGroupId.GetConfigList(groupId, true);
	}

	public bool IsGroupIdValid(int groupId)
	{
		IReadOnlyList<HelpText> configList = ConfigHelpTextByGroupId.GetConfigList(groupId, true);
		if (configList != null)
		{
			return configList.Count > 0;
		}
		return false;
	}

	public static HelpConfig GetOrCreateInstance()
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
		_Instance = new HelpConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HelpConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
