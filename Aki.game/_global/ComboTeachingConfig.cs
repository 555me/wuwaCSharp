using System;
using Aki.Config;

[Config(0)]
public class ComboTeachingConfig : ConfigBase
{
	private static ComboTeachingConfig? _Instance;

	public static ComboTeachingConfig Instance => _Instance;

	public Nullable GetComboTeachingConfig(int comboId)
	{
		return ConfigComboTeachingById.GetConfig(comboId, true);
	}

	public Nullable GetComboTeachingConditionConfig(int comboConditionId)
	{
		return ConfigComboTeachingConditionById.GetConfig(comboConditionId, true);
	}

	public static ComboTeachingConfig GetOrCreateInstance()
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
		_Instance = new ComboTeachingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComboTeachingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
