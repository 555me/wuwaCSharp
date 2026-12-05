using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class WeaponSkinHandBookFilter : CommonFilter
{
	protected object GetWeaponType(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)data;
		WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(id);
		return weaponSkinConfig.WeaponSkinType;
	}

	protected object GetItemQuality(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)data;
		WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(id);
		return weaponSkinConfig.QualityId;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Weapon, GetWeaponType);
		FilterMap.Add(FilterDefine.EFilterType.ItemQuality, GetItemQuality);
	}
}
