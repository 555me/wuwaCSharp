using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class LoginConfig : ConfigBase
{
	private static LoginConfig? _Instance;

	public static LoginConfig Instance => _Instance;

	public IReadOnlyList<InstanceDungeon>? GetAllInstanceDungeon()
	{
		return ConfigInstanceDungeonAll.GetConfigList(true);
	}

	public string GetInstanceDungeonNameById(string id)
	{
		return ConfigMultiTextLang.GetLocalTextNew(id, (string)null) ?? "";
	}

	public int? GetLoginFailResetTime()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("login_fail_reset_time");
		if (intConfig == 0)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)8, "登录失败次数重置参数错误", new ReadOnlySpan<(string, object)>(("loginFailResetTime", (object)intConfig)));
		}
		return intConfig;
	}

	public int GetLoginFailParam(int loginFailCount)
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("login_fail_params");
		string[] array = stringConfig?.Split(',', '|');
		if (array == null || array.Length == 0 || array.Length % 2 != 0)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)8, "登录失败重试参数错误, 请检查个数", new ReadOnlySpan<(string, object)>(("params", (object)stringConfig)));
			return 0;
		}
		int result = 0;
		for (int i = 0; i < array.Length; i += 2)
		{
			if (!int.TryParse(array[i], out var result2) || result2 <= 0 || !int.TryParse(array[i + 1], out var result3) || result3 <= 0)
			{
				Log.Instance.Error((ELogModule)57, (ELogAuthor)8, "登录失败重试参数错误, ", new ReadOnlySpan<(string, object)>(("params", (object)stringConfig)));
				return 0;
			}
			if (loginFailCount >= result2)
			{
				result = result3;
			}
		}
		return result;
	}

	public int? GetDefaultSingleMapId()
	{
		return ConfigCommonParamById.GetIntConfig("default_single_map_id");
	}

	public int? GetDefaultMultiMapId()
	{
		return ConfigCommonParamById.GetIntConfig("default_multi_map_id");
	}

	public int? GetSdkReloginTime()
	{
		return ConfigCommonParamById.GetIntConfig("sdk_relogin_time");
	}

	public string? GetDevLoginServerIp()
	{
		return ConfigCommonParamById.GetStringConfig("dev_sdk_loginserver_ip");
	}

	public string? GetMainlineLoginServerIp()
	{
		return ConfigCommonParamById.GetStringConfig("mainline_sdk_loginserver_ip");
	}

	public string[] GetLoginViewNoExitButtonPackageIdList()
	{
		return ConfigCommonParamById.GetStringConfig("LoginViewNoShowExitButtonPackageIdList").Split(',');
	}

	public string[] GetLoginViewNoAccountButtonPackageIdList()
	{
		return ConfigCommonParamById.GetStringConfig("LoginViewNoAccountButtonPackageIdList").Split(',');
	}

	public Nullable GetServerLimitConfig(string region)
	{
		return ConfigServerLimitById.GetConfig(region, true);
	}

	public static LoginConfig GetOrCreateInstance()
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
		_Instance = new LoginConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoginConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
