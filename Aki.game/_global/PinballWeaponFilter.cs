using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class PinballWeaponFilter : CommonFilter
{
	protected object GetPinballWeaponType(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		PinballWeaponData pinballWeaponData = (PinballWeaponData)data;
		PinballWeaponConfig value = PinballConfig.Instance.GetPinballWeaponConfigById(pinballWeaponData.Id).Value;
		return value.Type;
	}

	protected object GetPinballWeaponQuality(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		PinballWeaponData pinballWeaponData = (PinballWeaponData)data;
		PinballWeaponConfig value = PinballConfig.Instance.GetPinballWeaponConfigById(pinballWeaponData.Id).Value;
		return value.QualityId;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.PinballWeaponType, GetPinballWeaponType);
		FilterMap.Add(FilterDefine.EFilterType.PinballWeaponQuality, GetPinballWeaponQuality);
	}
}
