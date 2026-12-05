using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class SurvivorsWeaponGainData : SurvivorsGainData
{
	public SurvivorsWeapon Data;

	public SurvivorsWeaponGainData(int incId, int configId, SurvivorsWeapon data, ESurvivorsRogueItemType type = ESurvivorsRogueItemType.Weapon)
		: base(incId, configId)
	{
		Data = data;
		Type = type;
	}

	public int GetCurrentEvolveId()
	{
		if (Data.Evolves.Count == 0)
		{
			return 0;
		}
		return Data.Evolves[Data.Evolves.Count - 1];
	}

	public void SetWeaponKillCount(int count)
	{
		Data.KillMonsterCount = count;
	}

	public List<ISurvivorsWeaponAttributeData> GetWeaponSpecialAttributeList()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		List<ISurvivorsWeaponAttributeData> list = new List<ISurvivorsWeaponAttributeData>();
		for (int i = 0; i < Data.Affixs.Count; i++)
		{
			int num = Data.Affixs[i];
			Nullable survivorsWeaponLv = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponLv(num);
			if (!survivorsWeaponLv.HasValue)
			{
				continue;
			}
			SurvivorsRogueConfig instance = SurvivorsRogueConfig.Instance;
			SurvivorsWeaponLv value = survivorsWeaponLv.Value;
			Nullable propertyConfig = instance.GetPropertyConfig(value.PropertyId);
			if (propertyConfig.HasValue)
			{
				SurvivorsProperty value2 = propertyConfig.Value;
				if (value2.IsSpecial)
				{
					SurvivorsWeaponAttributeData survivorsWeaponAttributeData = new SurvivorsWeaponAttributeData
					{
						WeaponLvId = num
					};
					value2 = propertyConfig.Value;
					survivorsWeaponAttributeData.AttrId = value2.Id;
					value2 = propertyConfig.Value;
					survivorsWeaponAttributeData.SortId = value2.Priority;
					list.Add(survivorsWeaponAttributeData);
				}
			}
		}
		list.Sort((ISurvivorsWeaponAttributeData a, ISurvivorsWeaponAttributeData b) => a.SortId - b.SortId);
		return list;
	}
}
