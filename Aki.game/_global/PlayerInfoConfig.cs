using System;
using Aki.Config;

[Config(0)]
public class PlayerInfoConfig : ConfigBase
{
	private static PlayerInfoConfig? _Instance;

	public static PlayerInfoConfig Instance => _Instance;

	public bool GetIsUseAccountName()
	{
		return ConfigCommonParamById.GetBoolConfig("player_use_accountname") ?? true;
	}

	public string? GetMaleIconPath()
	{
		return ConfigCommonParamById.GetStringConfig("player_male_headicon");
	}

	public string? GetFemaleIconPath()
	{
		return ConfigCommonParamById.GetStringConfig("player_female_headicon");
	}

	public string? GetMaleStandPath()
	{
		return ConfigCommonParamById.GetStringConfig("player_male_stand");
	}

	public string? GetFemaleStandPath()
	{
		return ConfigCommonParamById.GetStringConfig("player_female_stand");
	}

	public string GetPlayerBigIconPath(int iconId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		HeadIcon value = ConfigHeadIconById.GetConfig(iconId, true).Value;
		return value.BigIconPath;
	}

	public string? GetPlayerIconPath(int iconId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHeadIconById.GetConfig(iconId, true);
		if (!config.HasValue)
		{
			return null;
		}
		HeadIcon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.IconPath;
	}

	public static PlayerInfoConfig GetOrCreateInstance()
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
		_Instance = new PlayerInfoConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlayerInfoConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
