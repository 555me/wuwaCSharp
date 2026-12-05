using System;
using System.Collections.Generic;
using Aki.Config;

public class WeaponTrialData : WeaponDataBase
{
	protected int TrialId;

	protected Nullable TrialConfig;

	protected WeaponTrialData? FullLevelWeaponData;

	protected int RoleId;

	protected int BreachLevel;

	public void SetTrialId(int trialId, bool needFullLevelWeaponData = true)
	{
		TrialId = trialId;
		TrialConfig = WeaponConfig.Instance.GetTrialWeaponConfig(TrialId);
		InitWeaponBreachLevel();
		if (needFullLevelWeaponData)
		{
			InitFullLevelWeaponData();
		}
		else
		{
			FullLevelWeaponData = null;
		}
	}

	protected void InitWeaponBreachLevel()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WeaponBreach>? breachConfigList = GetBreachConfigList();
		int level = GetLevel();
		foreach (WeaponBreach item in breachConfigList)
		{
			WeaponBreach current = item;
			if (level <= current.LevelLimit)
			{
				BreachLevel = current.Level;
				break;
			}
		}
	}

	protected void InitFullLevelWeaponData()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		TrialWeaponInfo value = TrialConfig.Value;
		int fullLevelTrialId = value.FullLevelTrialId;
		if (fullLevelTrialId > 0)
		{
			Nullable trialWeaponConfig = WeaponConfig.Instance.GetTrialWeaponConfig(fullLevelTrialId);
			if (!trialWeaponConfig.HasValue)
			{
				FullLevelWeaponData = null;
				return;
			}
			FullLevelWeaponData = new WeaponTrialData();
			WeaponTrialData? fullLevelWeaponData = FullLevelWeaponData;
			value = trialWeaponConfig.Value;
			fullLevelWeaponData.SetTrialId(value.Id, needFullLevelWeaponData: false);
		}
	}

	public override int GetItemId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TrialWeaponInfo value = TrialConfig.Value;
		return value.WeaponId;
	}

	public int GetSkinId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		TrialWeaponInfo value = TrialConfig.Value;
		if (value.WeaponSkinId > 0)
		{
			value = TrialConfig.Value;
			return value.WeaponSkinId;
		}
		return -1;
	}

	public override int GetLevel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TrialWeaponInfo value = TrialConfig.Value;
		return value.WeaponLevel;
	}

	public override int GetResonanceLevel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TrialWeaponInfo value = TrialConfig.Value;
		return value.WeaponResonanceLevel;
	}

	public override int GetBreachLevel()
	{
		return BreachLevel;
	}

	public override bool HasRole()
	{
		return RoleId != 0;
	}

	public override void SetRoleId(int roleId)
	{
		RoleId = roleId;
	}

	public override int GetRoleId()
	{
		return RoleId;
	}

	public override bool IsTrial()
	{
		return true;
	}

	public override bool CanGoBreach()
	{
		return false;
	}

	public Nullable GetTrialConfig()
	{
		return TrialConfig;
	}

	public WeaponTrialData? GetFullLevelWeaponData()
	{
		return FullLevelWeaponData;
	}
}
