using System;
using Aki.Config;

[Config(0)]
public class MotorcycleArrowConfig : ConfigBase
{
	private static MotorcycleArrowConfig? _Instance;

	public static MotorcycleArrowConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public Nullable GetLevelByInstId(int id)
	{
		return ConfigMotorFightMainLevelByInstId.GetConfig(id, true);
	}

	public Nullable GetLevelByLevelId(int id)
	{
		return ConfigMotorFightMainLevelByLevelId.GetConfig(id, true);
	}

	public Nullable GetMotorFightRoleById(int id)
	{
		return ConfigMotorFightRoleById.GetConfig(id, true);
	}

	public Nullable GetSubLevelByInstId(int id)
	{
		return ConfigMotorFightSubLevelBySubLevelId.GetConfig(id, true);
	}

	public Nullable GetMotorFightWaveGroupById(int id)
	{
		return ConfigMotorFightWaveGroupById.GetConfig(id, true);
	}

	public Nullable GetMotorFightWaveById(int id)
	{
		return ConfigMotorFightWaveByWaveId.GetConfig(id, true);
	}

	public Nullable GetMonsterRefreshById(int id)
	{
		return ConfigMotorFightMonsterRefreshById.GetConfig(id, true);
	}

	public Nullable GetBossRefreshById(int id)
	{
		return ConfigMotorFightBossRefreshById.GetConfig(id, true);
	}

	public Nullable GetMonsterConfigById(int id)
	{
		return ConfigMotorMonsterById.GetConfig(id, true);
	}

	public Nullable GetBuffRefreshByRefreshId(int id)
	{
		return ConfigMotorFightBuffGateRefreshById.GetConfig(id, true);
	}

	public Nullable GetBuffGateConfigById(int id)
	{
		return ConfigMotorFightBuffGateById.GetConfig(id, true);
	}

	public Nullable GetBuffGateByRefreshId(int id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffRefreshByRefreshId = GetBuffRefreshByRefreshId(id);
		if (!buffRefreshByRefreshId.HasValue)
		{
			return null;
		}
		MotorFightBuffGateRefresh value = buffRefreshByRefreshId.Value;
		return GetBuffGateConfigById(value.BuffGateId);
	}

	public Nullable GetBuffEffectById(int id)
	{
		return ConfigMotorFightBuffEffectById.GetConfig(id, true);
	}

	public Nullable GetCollectionItemConfigById(int id)
	{
		return ConfigMotorFightItemById.GetConfig(id, true);
	}

	public Nullable GetCollectionTypeConfigById(int id)
	{
		return ConfigMotorFightItemTypeById.GetConfig(id, true);
	}

	public Nullable GetMotorFightQuality(int id)
	{
		return ConfigMotorFightQualityById.GetConfig(id, true);
	}

	public static MotorcycleArrowConfig GetOrCreateInstance()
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
		_Instance = new MotorcycleArrowConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleArrowConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
