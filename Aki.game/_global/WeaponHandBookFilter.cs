using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class WeaponHandBookFilter : CommonFilter
{
	protected object GetWeaponType(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int itemId = (int)data;
		WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId).Value;
		return value.WeaponType;
	}

	protected object GetItemQuality(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int itemId = (int)data;
		WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId).Value;
		return value.QualityId;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Weapon, GetWeaponType);
		FilterMap.Add(FilterDefine.EFilterType.ItemQuality, GetItemQuality);
	}
}
