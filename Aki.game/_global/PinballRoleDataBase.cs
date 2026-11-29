using System;
using System.Collections.Generic;
using Aki.Config;

public abstract class PinballRoleDataBase
{
	protected int Id;

	protected int Level;

	protected PinballWeaponData? WeaponData;

	protected Dictionary<EPinballAttr, int> Attributes = new Dictionary<EPinballAttr, int>();

	public PinballRoleDataBase(int id)
	{
		Id = id;
	}

	public int GetId()
	{
		return Id;
	}

	public void SetLevel(int level)
	{
		Level = level;
		UpdateAttribute();
	}

	public int GetLevel()
	{
		return Level;
	}

	public void SetWeaponData(PinballWeaponData? weaponData)
	{
		WeaponData = weaponData;
		UpdateAttribute();
	}

	public PinballWeaponData? GetWeaponData()
	{
		return WeaponData;
	}

	public Dictionary<EPinballAttr, int> GetAttributes()
	{
		return Attributes;
	}

	public int GetAttribute(EPinballAttr id)
	{
		if (!Attributes.TryGetValue(id, out var value))
		{
			return 0;
		}
		return value;
	}

	public PinballRoleConfig GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return PinballConfig.Instance.GetPinballRoleConfigById(Id).Value;
	}

	protected void UpdateAttribute()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		Attributes.Clear();
		PinballRoleConfig config = GetConfig();
		int gradeUpGroup = config.GradeUpGroup;
		Nullable pinballRoleLevelConfigByGroupIdAndLevel = PinballConfig.Instance.GetPinballRoleLevelConfigByGroupIdAndLevel(gradeUpGroup, Level);
		if (pinballRoleLevelConfigByGroupIdAndLevel.HasValue)
		{
			PinballRoleLevelConfig value = pinballRoleLevelConfigByGroupIdAndLevel.Value;
			int prop = value.Prop;
			Nullable pinballRoleAttrConfigById = PinballConfig.Instance.GetPinballRoleAttrConfigById(prop);
			if (pinballRoleAttrConfigById.HasValue)
			{
				Dictionary<EPinballAttr, int> attributes = Attributes;
				PinballAttr value2 = pinballRoleAttrConfigById.Value;
				attributes[EPinballAttr.MaxLife] = value2.LifeMax;
				Dictionary<EPinballAttr, int> attributes2 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes2[EPinballAttr.Atk] = value2.Atk;
				Dictionary<EPinballAttr, int> attributes3 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes3[EPinballAttr.Def] = value2.Def;
				Dictionary<EPinballAttr, int> attributes4 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes4[EPinballAttr.EnergyEfficiency] = value2.EnergyEfficiency;
				Dictionary<EPinballAttr, int> attributes5 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes5[EPinballAttr.Crit] = value2.Crit;
				Dictionary<EPinballAttr, int> attributes6 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes6[EPinballAttr.CritDamage] = value2.CritDamage;
				Dictionary<EPinballAttr, int> attributes7 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes7[EPinballAttr.DamageChange] = value2.DamageChange;
				Dictionary<EPinballAttr, int> attributes8 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes8[EPinballAttr.DamageChangeAuto] = value2.DamageChangeAuto;
				Dictionary<EPinballAttr, int> attributes9 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes9[EPinballAttr.DamageChangeStrong] = value2.DamageChangeStrong;
				Dictionary<EPinballAttr, int> attributes10 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes10[EPinballAttr.DamageChangeSkill] = value2.DamageChangeSkill;
				Dictionary<EPinballAttr, int> attributes11 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes11[EPinballAttr.DamageChangeSprint] = value2.DamageChangeSprint;
				Dictionary<EPinballAttr, int> attributes12 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes12[EPinballAttr.DamageChangeSummon] = value2.DamageChangeSummon;
				Dictionary<EPinballAttr, int> attributes13 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes13[EPinballAttr.HealEfficiency] = value2.HealEfficiency;
				Dictionary<EPinballAttr, int> attributes14 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes14[EPinballAttr.ProtectEfficiency] = value2.ProtectEfficiency;
				Dictionary<EPinballAttr, int> attributes15 = Attributes;
				value2 = pinballRoleAttrConfigById.Value;
				attributes15[EPinballAttr.EnergyRecoverSpeed] = value2.EnergyRecoverSpeed;
				AddWeaponAttribute();
			}
		}
	}

	protected void AddWeaponAttribute()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		PinballWeaponData weaponData = GetWeaponData();
		if (weaponData == null)
		{
			return;
		}
		int[] propList = weaponData.PropList;
		foreach (int id in propList)
		{
			Nullable pinballWeaponAttrConfigById = PinballConfig.Instance.GetPinballWeaponAttrConfigById(id);
			if (pinballWeaponAttrConfigById.HasValue)
			{
				PinballWeaponAttr value = pinballWeaponAttrConfigById.Value;
				EPinballAttr properKey = (EPinballAttr)value.ProperKey;
				int num = (Attributes.TryGetValue(properKey, out var value2) ? value2 : 0);
				Dictionary<EPinballAttr, int> attributes = Attributes;
				value = pinballWeaponAttrConfigById.Value;
				attributes[properKey] = num + (int)value.ProperVal;
			}
		}
	}

	public abstract bool IsLocked();
}
