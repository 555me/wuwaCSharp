using System;
using Aki.Config;

[Config(0)]
public class LevelPlayConfig : ConfigBase
{
	private static LevelPlayConfig? _Instance;

	public static LevelPlayConfig Instance => _Instance;

	public Nullable GetExchangeRewardInfo(int id)
	{
		Nullable config = ConfigExchangeRewardById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("配置表路径", "Source/Config/Raw/Tables/d.兑换奖励配置");
			buffer[1] = ("Id", id);
			instance.Error((ELogModule)103, (ELogAuthor)19, "找不到兑换奖励表配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public static LevelPlayConfig GetOrCreateInstance()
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
		_Instance = new LevelPlayConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelPlayConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
