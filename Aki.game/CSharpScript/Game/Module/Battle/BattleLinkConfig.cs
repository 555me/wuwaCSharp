using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Battle;

public class BattleLinkConfig : ConfigBase
{
	private static BattleLinkConfig? _Instance;

	public static BattleLinkConfig Instance => _Instance;

	public Nullable GetLinkDataConfig(int id)
	{
		if (id == 0)
		{
			return null;
		}
		return ConfigLinkDataById.GetConfig(id, true);
	}

	public Nullable GetRoleConfig(int id)
	{
		if (id == 0)
		{
			return null;
		}
		return ConfigLinkCharacterById.GetConfig(id, true);
	}

	public Nullable GetLinkParam(int id)
	{
		if (id == 0)
		{
			return null;
		}
		return ConfigLinkParamById.GetConfig(id, true);
	}

	public Nullable GetLinkPreloadConfig(int id)
	{
		if (id == 0)
		{
			return null;
		}
		return ConfigLinkPreloadById.GetConfig(id, true);
	}

	public static BattleLinkConfig GetOrCreateInstance()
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
		_Instance = new BattleLinkConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleLinkConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
