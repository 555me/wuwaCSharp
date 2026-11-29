using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Dango.DangoLogic;

[Config(0)]
public class DangoConfig : ConfigBase
{
	private static DangoConfig? _Instance;

	public static DangoConfig Instance => _Instance;

	public Nullable GetDangoById(int id)
	{
		return ConfigDangoById.GetConfig(id, true);
	}

	public Nullable GetDiceById(int id)
	{
		return ConfigDiceById.GetConfig(id, true);
	}

	public Nullable GetDangoSkillById(int id)
	{
		return ConfigDangoSkillById.GetConfig(id, true);
	}

	public Nullable GetDangoSkillEffectById(int id)
	{
		return ConfigDangoSkillEffectById.GetConfig(id, true);
	}

	public static DangoConfig GetOrCreateInstance()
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
		_Instance = new DangoConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DangoConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
