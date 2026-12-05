using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.BattleUiSet;

public class BattleUiSetConfig : ConfigBase
{
	private static BattleUiSetConfig? _Instance;

	public static BattleUiSetConfig Instance => _Instance;

	public static IReadOnlyList<MobileBattleUiSet>? GetMobileBattleUiSetConfigList(int panelIndex)
	{
		return ConfigMobileBattleUiSetByPanelIndex.GetConfigList(panelIndex, true);
	}

	public static BattleUiSetConfig GetOrCreateInstance()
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
		_Instance = new BattleUiSetConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleUiSetConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
