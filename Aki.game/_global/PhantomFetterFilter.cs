using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class PhantomFetterFilter : CommonFilter
{
	protected object GetPhantomItemIdList(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup val = (PhantomFetterGroup)data;
		int[] fetterGroupMonsterIdArray = PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(val.Id);
		int[] array = new int[fetterGroupMonsterIdArray.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = fetterGroupMonsterIdArray[i];
		}
		return array;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity1, GetPhantomItemIdList);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity2, GetPhantomItemIdList);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity3, GetPhantomItemIdList);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity4, GetPhantomItemIdList);
	}
}
