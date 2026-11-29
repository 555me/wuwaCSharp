using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class CalabashCollectFilter : CommonFilter
{
	protected object GetPhantomItemId(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CalabashDevelopReward developRewardData = ((CalabashDevelopRewardData)data).DevelopRewardData;
		return developRewardData.MonsterId;
	}

	protected object GetPhantomRarity(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CalabashDevelopReward developRewardData = ((CalabashDevelopRewardData)data).DevelopRewardData;
		int monsterId = developRewardData.MonsterId;
		return PhantomBattleModel.Instance.GetMonsterRarity(monsterId);
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Phantom, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.PhantomRarity, GetPhantomRarity);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity1, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity2, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity3, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity4, GetPhantomItemId);
	}
}
