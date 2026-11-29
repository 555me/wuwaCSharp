using System;
using Aki.Config;

[Config(0)]
public class MonthCardConfig : ConfigBase
{
	private static MonthCardConfig? _Instance;

	public static MonthCardConfig Instance => _Instance;

	public Nullable GetConfig(int key)
	{
		Nullable config = ConfigMonthCardContentById.GetConfig(key, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)10, "获取物品配置错误", new ReadOnlySpan<(string, object)>(("MonthCardConfig", (object)key)));
			return null;
		}
		return config;
	}

	public static MonthCardConfig GetOrCreateInstance()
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
		_Instance = new MonthCardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonthCardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
