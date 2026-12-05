using System;
using Aki.Config;

[Config(0)]
public class ActivitySevenDaySignConfig : ConfigBase
{
	private static ActivitySevenDaySignConfig? _Instance;

	public static ActivitySevenDaySignConfig Instance => _Instance;

	public Nullable GetActivitySignById(int actId)
	{
		return ConfigActivitySignById.GetConfig(actId, true);
	}

	public Nullable GetActivityRewardByDay(int actId, int day)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigActivitySignById.GetConfig(actId, true);
		if (!config.HasValue)
		{
			return null;
		}
		ActivitySign valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.SignRewards(day);
	}

	public static ActivitySevenDaySignConfig GetOrCreateInstance()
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
		_Instance = new ActivitySevenDaySignConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivitySevenDaySignConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
