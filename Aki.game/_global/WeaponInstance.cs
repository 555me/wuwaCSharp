using System;
using Aki.Config;
using Aki.Protocol;

public class WeaponInstance : WeaponDataBase
{
	protected WeaponItem? WeaponItem;

	public void SetWeaponItem(WeaponItem weaponItem)
	{
		WeaponItem = weaponItem;
	}

	public void SetLevel(int level)
	{
		WeaponItem.WeaponLevel = level;
	}

	public override int GetLevel()
	{
		return WeaponItem.WeaponLevel;
	}

	public void SetExp(int exp)
	{
		WeaponItem.WeaponExp = exp;
	}

	public int GetExp()
	{
		return WeaponItem.WeaponExp;
	}

	public void SetResonanceLevel(int resonanceLevel)
	{
		WeaponItem.WeaponResonLevel = resonanceLevel;
	}

	public override int GetResonanceLevel()
	{
		return WeaponItem.WeaponResonLevel;
	}

	public void SetBreachLevel(int breachLevel)
	{
		WeaponItem.WeaponBreach = breachLevel;
	}

	public override int GetBreachLevel()
	{
		return WeaponItem.WeaponBreach;
	}

	public int? GetIncId()
	{
		return WeaponItem.IncrId;
	}

	public override int GetItemId()
	{
		int? incId = GetIncId();
		return InventoryModel.Instance.GetWeaponItemData(incId.Value).GetConfigId();
	}

	public bool IsLock()
	{
		int? incId = GetIncId();
		return InventoryModel.Instance.GetWeaponItemData(incId.Value).GetIsLock();
	}

	public override bool IsTrial()
	{
		return false;
	}

	public override bool HasRole()
	{
		return GetRoleId() > 0;
	}

	public override void SetRoleId(int roleId)
	{
		WeaponItem.RoleId = roleId;
	}

	public override int GetRoleId()
	{
		return WeaponItem.RoleId;
	}

	public int GetMaterialExp()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf itemConfig = GetItemConfig();
		int qualityId = itemConfig.QualityId;
		Nullable weaponQualityInfo = WeaponConfig.Instance.GetWeaponQualityInfo(qualityId);
		int exp = GetExp();
		int level = GetLevel();
		WeaponQualityInfo value;
		if (exp <= 0 && level == 1)
		{
			value = weaponQualityInfo.Value;
			return value.BasicExp;
		}
		float weaponExpCoefficient = WeaponConfig.Instance.GetWeaponExpCoefficient();
		value = weaponQualityInfo.Value;
		return (int)Math.Floor((float)value.BasicExp + (float)(GetLastLevelMaxExp() + exp) * weaponExpCoefficient);
	}

	public bool HasWeaponCultivated()
	{
		bool flag = GetResonanceLevel() > 1;
		bool flag2 = GetLevel() > 1;
		bool flag3 = GetExp() > 0;
		return flag | flag2 | flag3;
	}
}
