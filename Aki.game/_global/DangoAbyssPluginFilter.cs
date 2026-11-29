using System;
using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class DangoAbyssPluginFilter : CommonFilter
{
	protected object GetDangoAbyssPluginQuality(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((AbyssPluginItemInfo)data).GetQuality();
	}

	protected object GetDangoAbyssPluginProp(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ConfigPropValue[] prop = ((AbyssPluginItemInfo)data).GetProp();
		List<int> list = new List<int>();
		ConfigPropValue[] array = prop;
		for (int i = 0; i < array.Length; i++)
		{
			ConfigPropValue val = array[i];
			list.Add(val.Id);
		}
		return list.ToArray();
	}

	protected object GetDangoAbyssPluginTag(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((AbyssPluginItemInfo)data).GetConfig().As<AbyssItem>();
		List<int> list = new List<int>();
		AbyssItem value = val.Value;
		foreach (int key in value.AddTag().Keys)
		{
			list.Add(key);
		}
		return list.ToArray();
	}

	protected object GetDangoAbyssPluginEquipState(object data, Dictionary<int, string> currentSelectMap)
	{
		return (((AbyssPluginItemInfo)data).GetRoleId() > 0) ? 1 : (-1);
	}

	protected object GetDangoAbyssPluginLockState(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((AbyssPluginItemInfo)data).GetIsLock() ? 1 : (-1);
	}

	protected object GetDangoAbyssPluginDeprecateState(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((AbyssPluginItemInfo)data).GetIsDeprecated() ? 1 : (-1);
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.DangoAbyssPluginQuality, GetDangoAbyssPluginQuality);
		FilterMap.Add(FilterDefine.EFilterType.DangoAbyssPluginProp, GetDangoAbyssPluginProp);
		FilterMap.Add(FilterDefine.EFilterType.DangoAbyssPluginTag, GetDangoAbyssPluginTag);
		FilterMap.Add(FilterDefine.EFilterType.DangoAbyssPluginEquipState, GetDangoAbyssPluginEquipState);
		FilterMap.Add(FilterDefine.EFilterType.DangoAbyssPluginLockState, GetDangoAbyssPluginLockState);
		FilterMap.Add(FilterDefine.EFilterType.DangoAbyssPluginDeprecateState, GetDangoAbyssPluginDeprecateState);
	}
}
