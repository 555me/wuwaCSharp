using System;
using Aki.Config;

[Config(0)]
public class GachaAccumulateConfig : ConfigBase
{
	private static GachaAccumulateConfig? _Instance;

	public static GachaAccumulateConfig Instance => _Instance;

	public Nullable GetGachaAccumulateConfig(int accumulateId)
	{
		return ConfigGachaAccumulateById.GetConfig(accumulateId, true);
	}

	public string GetGachaAccumulateTipsPrefabPath(int accumulateId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GachaAccumulate value = ConfigGachaAccumulateById.GetConfig(accumulateId, true).Value;
		return value.TipsPrefabPath;
	}

	public string GetGachaAccumulatePrefabPath(int accumulateId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GachaAccumulate value = ConfigGachaAccumulateById.GetConfig(accumulateId, true).Value;
		return value.GachaAccumulatePrefabPath;
	}

	public EGachaAccumulateShowType GetShowType(int accumulateId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGachaAccumulateById.GetConfig(accumulateId, true);
		if (!config.HasValue)
		{
			return EGachaAccumulateShowType.Default;
		}
		GachaAccumulate valueOrDefault = config.GetValueOrDefault();
		return (EGachaAccumulateShowType)valueOrDefault.ShowType;
	}

	public int GetHelpId(int accumulateId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGachaAccumulateById.GetConfig(accumulateId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		GachaAccumulate valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.HelpId;
	}

	public Nullable GetSelectRolePerformanceConfig(int itemId)
	{
		return ConfigSelectRolePerformanceById.GetConfig(itemId, true);
	}

	public Nullable GetSelectRoleItemPerformance(int itemId)
	{
		return ConfigSelectRoleItemPerformanceById.GetConfig(itemId, true);
	}

	public static GachaAccumulateConfig GetOrCreateInstance()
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
		_Instance = new GachaAccumulateConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GachaAccumulateConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
