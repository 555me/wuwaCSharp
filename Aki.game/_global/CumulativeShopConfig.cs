using System;
using Aki.Config;

[Config(0)]
public class CumulativeShopConfig : ConfigBase
{
	private static CumulativeShopConfig? _Instance;

	public static CumulativeShopConfig Instance => _Instance;

	public Nullable GetCumulativeShopTaskConfig(int taskId)
	{
		return ConfigConsumptiveTaskById.GetConfig(taskId, true);
	}

	public Nullable GetCumulativeShopTaskTabConfig(int tabId)
	{
		return ConfigConsumptiveTaskTabById.GetConfig(tabId, true);
	}

	public static CumulativeShopConfig GetOrCreateInstance()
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
		_Instance = new CumulativeShopConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CumulativeShopConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
