using System;
using Aki.Config;

[Config(0)]
public class GolemHackingConfig : ConfigBase
{
	private static GolemHackingConfig? _Instance;

	public static GolemHackingConfig Instance => _Instance;

	public Nullable GetPlayConfig(int configId)
	{
		Nullable config = ConfigDaemonHackConfigCsvById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)333, (ELogAuthor)78, "DaemonHackConfigCsv数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)configId)));
		}
		return config;
	}

	public static GolemHackingConfig GetOrCreateInstance()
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
		_Instance = new GolemHackingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GolemHackingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
