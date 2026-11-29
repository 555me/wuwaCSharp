using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity;

[Config(0)]
public class GuQinActivityConfig : ConfigBase
{
	private static GuQinActivityConfig? _Instance;

	public static GuQinActivityConfig Instance => _Instance;

	public GuQinActivityParam GetGuQinActivityParamById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuQinActivityParamById.GetConfig(id, true).Value;
	}

	public GuQinActivityTask GetGuQinActivityTaskById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuQinActivityTaskById.GetConfig(id, true).Value;
	}

	public static GuQinActivityConfig GetOrCreateInstance()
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
		_Instance = new GuQinActivityConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuQinActivityConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
