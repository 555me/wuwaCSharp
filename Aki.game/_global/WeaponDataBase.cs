using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;

public abstract class WeaponDataBase
{
	public abstract int GetLevel();

	public abstract int GetResonanceLevel();

	public abstract int GetBreachLevel();

	public abstract int GetItemId();

	public abstract bool IsTrial();

	public abstract bool HasRole();

	public abstract void SetRoleId(int roleId);

	public abstract int GetRoleId();

	public int GetModelId(int skinId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (skinId == -1)
		{
			WeaponConf itemConfig = GetItemConfig();
			return itemConfig.ModelId;
		}
		WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
		return weaponSkinConfig.ModelId;
	}

	public int[] GetModels(int skinId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (skinId == -1)
		{
			WeaponConf itemConfig = GetItemConfig();
			return itemConfig.GetModelsArray();
		}
		WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
		return weaponSkinConfig.GetModelsArray();
	}

	public int[] GetModelsIndex(int skinId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (skinId == -1)
		{
			WeaponConf itemConfig = GetItemConfig();
			return itemConfig.ModelsIndex();
		}
		WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
		return weaponSkinConfig.ModelsIndex();
	}

	public int GetTransformId(int skinId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (skinId == -1)
		{
			WeaponConf itemConfig = GetItemConfig();
			return itemConfig.TransformId;
		}
		WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
		return weaponSkinConfig.TransformId;
	}

	public Nullable GetWeaponConfig()
	{
		return WeaponConfig.Instance.GetWeaponConfigByItemId(GetItemId());
	}

	public Nullable GetBreachConfig()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfig = GetWeaponConfig();
		if (weaponConfig.HasValue)
		{
			int breachLevel = GetBreachLevel();
			WeaponConfig instance = WeaponConfig.Instance;
			WeaponConf value = weaponConfig.Value;
			return instance.GetWeaponBreach(value.BreachId, breachLevel);
		}
		return null;
	}

	public IReadOnlyList<WeaponBreach>? GetBreachConfigList()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfig = GetWeaponConfig();
		if (weaponConfig.HasValue)
		{
			WeaponConfig instance = WeaponConfig.Instance;
			WeaponConf value = weaponConfig.Value;
			return instance.GetWeaponBreachList(value.BreachId);
		}
		return null;
	}

	public Nullable GetResonanceConfig()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfig = GetWeaponConfig();
		if (weaponConfig.HasValue)
		{
			int resonanceLevel = GetResonanceLevel();
			WeaponConfig instance = WeaponConfig.Instance;
			WeaponConf value = weaponConfig.Value;
			return instance.GetWeaponResonanceConfig(value.ResonId, resonanceLevel);
		}
		return null;
	}

	public virtual bool CanGoBreach()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int level = GetLevel();
		WeaponBreach val = GetLastBreachConfig();
		int levelLimit = val.LevelLimit;
		if (level >= levelLimit)
		{
			return false;
		}
		Nullable breachConfig = GetBreachConfig();
		if (breachConfig.HasValue)
		{
			val = breachConfig.Value;
			return level >= val.LevelLimit;
		}
		return false;
	}

	public WeaponBreach GetLastBreachConfig()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf value = GetWeaponConfig().Value;
		int breachId = value.BreachId;
		IReadOnlyList<WeaponBreach>? weaponBreachList = WeaponConfig.Instance.GetWeaponBreachList(breachId);
		return weaponBreachList[weaponBreachList.Count - 1];
	}

	public Nullable GetBreachConsume()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfig = GetWeaponConfig();
		int breachLevel = GetBreachLevel();
		WeaponConfig instance = WeaponConfig.Instance;
		WeaponConf value = weaponConfig.Value;
		return instance.GetWeaponBreach(value.BreachId, breachLevel);
	}

	public int GetMaxLevel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		WeaponConfig instance = WeaponConfig.Instance;
		WeaponConf itemConfig = GetItemConfig();
		int weaponLevelLimit = instance.GetWeaponLevelLimit(itemConfig.QualityId);
		WeaponBreach lastBreachConfig = GetLastBreachConfig();
		return Math.Min(weaponLevelLimit, lastBreachConfig.LevelLimit);
	}

	public bool IsLevelMax()
	{
		int maxLevel = GetMaxLevel();
		return GetLevel() >= maxLevel;
	}

	public int GetMaterialCost()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf itemConfig = GetItemConfig();
		int qualityId = itemConfig.QualityId;
		WeaponQualityInfo value = WeaponConfig.Instance.GetWeaponQualityInfo(qualityId).Value;
		return value.Cost;
	}

	public int GetMaxExp(int weaponLevel)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		WeaponConfig instance = WeaponConfig.Instance;
		WeaponConf value = GetWeaponConfig().Value;
		IReadOnlyList<WeaponLevel>? weaponLevelList = instance.GetWeaponLevelList(value.LevelId);
		int num = 0;
		foreach (WeaponLevel item in weaponLevelList)
		{
			WeaponLevel current = item;
			if (current.Level <= weaponLevel)
			{
				num += current.Exp;
				continue;
			}
			return num;
		}
		return num;
	}

	protected int GetLevelLimitMaxExp()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int breachLevel = GetBreachLevel();
		WeaponConfig instance = WeaponConfig.Instance;
		WeaponConf value = GetWeaponConfig().Value;
		WeaponBreach value2 = instance.GetWeaponBreach(value.BreachId, breachLevel).Value;
		return GetMaxExp(value2.LevelLimit - 1);
	}

	public int GetLevelExp(int level)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (level <= 0)
		{
			return 0;
		}
		WeaponConfig instance = WeaponConfig.Instance;
		WeaponConf value = GetWeaponConfig().Value;
		Nullable weaponLevelConfig = instance.GetWeaponLevelConfig(value.LevelId, level);
		if (weaponLevelConfig.HasValue)
		{
			WeaponLevel value2 = weaponLevelConfig.Value;
			result = value2.Exp;
		}
		return result;
	}

	public int GetCurrentMaxLevel()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfig = GetWeaponConfig();
		if (weaponConfig.HasValue)
		{
			int breachLevel = GetBreachLevel();
			WeaponConfig instance = WeaponConfig.Instance;
			WeaponConf value = weaponConfig.Value;
			WeaponBreach value2 = instance.GetWeaponBreach(value.BreachId, breachLevel).Value;
			return value2.LevelLimit;
		}
		return 0;
	}

	public int GetLastLevelMaxExp()
	{
		return GetMaxExp(GetLevel() - 1);
	}

	public WeaponConf GetItemConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return InventoryConfig.Instance.GetWeaponItemConfig(GetItemId()).Value;
	}
}
