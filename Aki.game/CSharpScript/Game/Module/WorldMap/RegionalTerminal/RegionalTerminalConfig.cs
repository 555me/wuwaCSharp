using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal;

public class RegionalTerminalConfig : ConfigBase
{
	private static RegionalTerminalConfig? _Instance;

	public static RegionalTerminalConfig Instance => _Instance;

	public Nullable GetAreaTerminalByGameplayId(int gameplayId)
	{
		return ConfigAreaTerminalById.GetConfig(gameplayId, true);
	}

	public IReadOnlyList<AreaTerminal> GetAreaTerminalByCountryId(int countryId)
	{
		return ConfigAreaTerminalByCountry.GetConfigList(countryId, true) ?? new List<AreaTerminal>();
	}

	public IReadOnlyList<AreaTerminal> GetAllAreaTerminal()
	{
		return ConfigAreaTerminalAll.GetConfigList(true) ?? new List<AreaTerminal>();
	}

	public Nullable GetAreaTerminalGroup(int groupId)
	{
		return ConfigAreaTerminalGroupById.GetConfig(groupId, true);
	}

	public IReadOnlyList<AreaMapGroup> GetAllAreaMapGroup()
	{
		return ConfigAreaMapGroupAll.GetConfigList(true) ?? new List<AreaMapGroup>();
	}

	public Nullable GetAreaMapGroup(int groupId)
	{
		return ConfigAreaMapGroupById.GetConfig(groupId, true);
	}

	public static RegionalTerminalConfig GetOrCreateInstance()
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
		_Instance = new RegionalTerminalConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RegionalTerminalConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
