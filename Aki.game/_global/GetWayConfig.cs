using System;
using Aki.Config;

[Config(0)]
public class GetWayConfig : ConfigBase
{
	private static GetWayConfig? _Instance;

	public static GetWayConfig Instance => _Instance;

	public string? GetWayName(int getWayId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAccessPathById.GetConfig(getWayId, true);
		if (config.HasValue)
		{
			AccessPath value = config.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Description, (string)null);
		}
		return null;
	}

	public Nullable GetConfigById(int getWayId)
	{
		return ConfigAccessPathById.GetConfig(getWayId, true);
	}

	public static GetWayConfig GetOrCreateInstance()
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
		_Instance = new GetWayConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GetWayConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
