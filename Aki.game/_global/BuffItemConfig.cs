using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.World.Model;

[Config(0)]
public class BuffItemConfig : ConfigBase
{
	private static BuffItemConfig? _Instance;

	public static BuffItemConfig Instance => _Instance;

	public Nullable GetDamageConfig(int entityId, int damageId)
	{
		return DamageModel.Instance?.GetDamageConfigById(damageId);
	}

	public Buff[]? GetBuffItemBuffConfig(int itemConfigId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffItemConfig = GetBuffItemConfig(itemConfigId);
		if (buffItemConfig.HasValue)
		{
			BuffItem value = buffItemConfig.Value;
			if (value.BuffsLength != 0)
			{
				List<Buff> list = new List<Buff>();
				value = buffItemConfig.Value;
				long[] buffsArray = value.GetBuffsArray();
				for (int i = 0; i < buffsArray.Length; i++)
				{
					Nullable config = ConfigBuffById.GetConfig(buffsArray[i], true);
					if (config.HasValue)
					{
						list.Add(config.Value);
					}
				}
				return list.ToArray();
			}
		}
		return null;
	}

	public Nullable GetBuffConfig(int entityId, long buffId)
	{
		return ConfigBuffById.GetConfig(buffId, true);
	}

	public Buff[]? GetBuffConfigs(int entityId, IList<long> buffs)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (buffs.Count == 0)
		{
			return null;
		}
		List<Buff> list = new List<Buff>();
		foreach (long buff in buffs)
		{
			Nullable config = ConfigBuffById.GetConfig(buff, true);
			if (config.HasValue)
			{
				list.Add(config.Value);
			}
		}
		return list.ToArray();
	}

	public bool IsResurrectionItem(int itemConfigId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Buff[] buffItemBuffConfig = GetBuffItemBuffConfig(itemConfigId);
		if (buffItemBuffConfig == null)
		{
			return false;
		}
		Buff[] array = buffItemBuffConfig;
		for (int i = 0; i < array.Length; i++)
		{
			Buff val = array[i];
			if (val.ExtraEffectID == 101)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTeamBuffItem(int itemConfigId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigItemInfoById.GetConfig(itemConfigId, true);
		if (!config.HasValue)
		{
			return false;
		}
		ItemInfo value = config.Value;
		if (!value.IsBuffItem)
		{
			return false;
		}
		Nullable buffItemConfig = GetBuffItemConfig(itemConfigId);
		if (!buffItemConfig.HasValue)
		{
			return false;
		}
		BuffItem value2 = buffItemConfig.Value;
		return value2.Share;
	}

	public int GetBuffItemTotalCdTime(int itemConfigId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffItemConfig = GetBuffItemConfig(itemConfigId);
		if (!buffItemConfig.HasValue)
		{
			return 0;
		}
		BuffItem value = buffItemConfig.Value;
		int publicCdGroup = value.PublicCdGroup;
		if (publicCdGroup > 0)
		{
			Nullable buffItemCdGroup = GetBuffItemCdGroup(publicCdGroup);
			if (buffItemCdGroup.HasValue)
			{
				BuffItemCdGroup value2 = buffItemCdGroup.Value;
				return value2.CoolDownTime;
			}
		}
		value = buffItemConfig.Value;
		return value.Cd;
	}

	public Nullable GetBuffItemConfig(int itemConfigId)
	{
		return ConfigBuffItemById.GetConfig(itemConfigId, true);
	}

	public IReadOnlyList<BuffItem>? GetBuffItemConfigByPublicCdGroup(int publicCdGroup)
	{
		return ConfigBuffItemByPublicCdGroup.GetConfigList(publicCdGroup, true);
	}

	public Nullable GetBuffItemCdGroup(int publicCdGroup)
	{
		return ConfigBuffItemCdGroupById.GetConfig(publicCdGroup, true);
	}

	public bool IsBuffItem(int itemConfigId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigItemInfoById.GetConfig(itemConfigId, true);
		if (!config.HasValue)
		{
			return false;
		}
		ItemInfo value = config.Value;
		if (!value.IsBuffItem)
		{
			return false;
		}
		return GetBuffItemConfig(itemConfigId).HasValue;
	}

	public bool IsEquipBuffItem(int itemConfigId)
	{
		if (!ConfigItemInfoById.GetConfig(itemConfigId, true).HasValue)
		{
			return false;
		}
		return GetBuffEquipItemByItemId(itemConfigId).Count > 0;
	}

	public IReadOnlyList<BuffEquipItem> GetBuffEquipItemByRoleId(int roleId)
	{
		return ConfigBuffEquipItemByRoleId.GetConfigList(roleId, true) ?? Array.Empty<BuffEquipItem>();
	}

	public IReadOnlyList<BuffEquipItem> GetBuffEquipItemByItemId(int itemConfigId)
	{
		return ConfigBuffEquipItemByItemId.GetConfigList(itemConfigId, true) ?? Array.Empty<BuffEquipItem>();
	}

	public int GetBuffEquipItemCategory(int itemConfigId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<BuffEquipItem> buffEquipItemByItemId = GetBuffEquipItemByItemId(itemConfigId);
		if (buffEquipItemByItemId.Count > 0)
		{
			BuffEquipItem val = buffEquipItemByItemId[0];
			return val.WearPos;
		}
		return 0;
	}

	public static BuffItemConfig GetOrCreateInstance()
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
		_Instance = new BuffItemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuffItemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
