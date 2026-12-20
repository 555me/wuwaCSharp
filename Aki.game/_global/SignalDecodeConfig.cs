using System;
using Aki.Config;

[Config(0)]
public class SignalDecodeConfig : ConfigBase
{
	private static SignalDecodeConfig? _Instance;

	public static SignalDecodeConfig Instance => _Instance;

	public Nullable GetGameplayConfig(string id)
	{
		Nullable config = ConfigCatchSignalGameplayById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "无法找到捕捉信号的配置", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetDifficultyConfig(int id)
	{
		Nullable config = ConfigCatchSignalDifficultyById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "无法找到捕捉信号难度的配置", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static SignalDecodeConfig GetOrCreateInstance()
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
		_Instance = new SignalDecodeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SignalDecodeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
