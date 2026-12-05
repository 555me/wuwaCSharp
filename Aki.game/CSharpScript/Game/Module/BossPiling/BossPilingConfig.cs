using System;
using Aki.Config;

namespace CSharpScript.Game.Module.BossPiling;

[Config(0)]
public class BossPilingConfig : ConfigBase
{
	protected (int, int)? RateConfig;

	private static BossPilingConfig? _Instance;

	public static BossPilingConfig Instance => _Instance;

	public Nullable GetLevelInfo(int id)
	{
		Nullable config = ConfigBossPilingLevelsById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)331, (ELogAuthor)78, "BossPilingLevels数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetBuffInfo(int id)
	{
		Nullable config = ConfigBossPilingBuffById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)331, (ELogAuthor)78, "BossPilingBuff数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetTaskInfo(int id)
	{
		Nullable config = ConfigBossPilingTaskById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)331, (ELogAuthor)78, "BossPilingTask数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public (int, int) GetTipsPlayRate()
	{
		if (!RateConfig.HasValue)
		{
			int item = (ConfigCommonParamById.GetIntConfig("BossPilingBuffTipsNormalPlayRate") ?? 1000) / 1000;
			int item2 = (ConfigCommonParamById.GetIntConfig("BossPilingBuffTipsFastPlayRate") ?? 2000) / 1000;
			RateConfig = (item, item2);
		}
		return RateConfig.Value;
	}

	public static BossPilingConfig GetOrCreateInstance()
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
		_Instance = new BossPilingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BossPilingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
