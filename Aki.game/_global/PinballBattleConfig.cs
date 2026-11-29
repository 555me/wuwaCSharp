using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class PinballBattleConfig : ConfigBase
{
	private static PinballBattleConfig? _Instance;

	public static PinballBattleConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public Nullable GetWorldConfig(int id)
	{
		return ConfigPinballWorldConfigById.GetConfig(id, true);
	}

	public Nullable GetWorldConfigByMapId(int mapId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPinballWorldConfigByMapId.GetConfigList(mapId, true)?[0];
	}

	public IReadOnlyList<PinballEntityTest>? GetWorldEntities(int mapId)
	{
		return ConfigPinballEntityTestByMapId.GetConfigList(mapId, true);
	}

	public Nullable GetWorldEntityById(int configId)
	{
		return ConfigPinballEntityTestById.GetConfig(configId, true);
	}

	public Nullable GetCreatureConfigById(int configId)
	{
		return ConfigPinballCreatureById.GetConfig(configId, true);
	}

	public IReadOnlyList<PinballCreature>? GetAllCreatureConfigs()
	{
		return ConfigPinballCreatureAll.GetConfigList(true);
	}

	public IReadOnlyList<PinballDamage>? GetAllDamageConfigs()
	{
		return ConfigPinballDamageAll.GetConfigList(true);
	}

	public Nullable GetAttrConfig(int attrId)
	{
		return ConfigPinballAttrById.GetConfig(attrId, true);
	}

	public IReadOnlyList<PinballAttr>? GetAllAttrConfigs()
	{
		return ConfigPinballAttrAll.GetConfigList(true);
	}

	public IReadOnlyList<PinballMonsterAttr>? GetAllMonsterAttrConfigs()
	{
		return ConfigPinballMonsterAttrAll.GetConfigList(true);
	}

	public Nullable GetRoleConfig(int configId)
	{
		return ConfigPinballRoleConfigById.GetConfig(configId, true);
	}

	public Nullable GetLevelConfig(int groupId, int level)
	{
		return ConfigPinballRoleLevelConfigByGroupIdAndLevel.GetConfig(groupId, level, true);
	}

	public Nullable GetRoleLevelConfig(int configId)
	{
		return ConfigPinballRoleLevelConfigById.GetConfig(configId, true);
	}

	public Nullable GetWeaponConfig(int configId)
	{
		return ConfigPinballWeaponConfigById.GetConfig(configId, true);
	}

	public Nullable GetWeaponMainEntryConfig(int configId)
	{
		return ConfigPinballWeaponMainEntryById.GetConfig(configId, true);
	}

	public Nullable GetWeaponSubEntryConfig(int configId)
	{
		return ConfigPinballWeaponSubEntryById.GetConfig(configId, true);
	}

	public Nullable GetWeaponAttrConfig(int configId)
	{
		return ConfigPinballWeaponAttrById.GetConfig(configId, true);
	}

	public Nullable GetCommonItemConfigByConfigId(int configId)
	{
		return ConfigPinballCommonItemById.GetConfig(configId, true);
	}

	public Nullable GetDeathrattleConfig(int configId)
	{
		return ConfigPinballDeathrattleById.GetConfig(configId, true);
	}

	public Nullable GetEffectConfig(int configId)
	{
		return ConfigPinballEffectById.GetConfig(configId, true);
	}

	public static PinballBattleConfig GetOrCreateInstance()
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
		_Instance = new PinballBattleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PinballBattleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
