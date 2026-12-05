using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;

public class RoleDevPhantomDungeonData : RoleDevPhantomVisionSuitItemData
{
	public void InitByDungeon(int dungeonId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (dungeonId > 0)
		{
			SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(dungeonId);
			if (silentAreaDetectData != null && !silentAreaDetectData.IsLock)
			{
				SilentAreaDetection conf = silentAreaDetectData.Conf;
				List<IDropRewardItemData> dungeonDropRewards = GetDungeonDropRewards(conf);
				string buttonName = "RoleProject_Button03";
				InitByBaseData(dungeonId, EVisionSuitItemType.Dungeon, conf.Name ?? "", 0, buttonName, conf.BigIcon);
				SetRewardDataList(dungeonDropRewards);
				SetDungeonId(dungeonId);
			}
		}
	}

	protected List<IDropRewardItemData> GetDungeonDropRewards(SilentAreaDetection conf)
	{
		List<IDropRewardItemData> list = new List<IDropRewardItemData>();
		if (conf.ShowRewardMap().Count > 0)
		{
			Dictionary<int, int> dictionary = null;
			dictionary = ((conf.Secondary != 63 && conf.Secondary != 64) ? AdventureGuideConfig.Instance.GetShowReward(conf.ShowRewardMap()) : AdventureGuideConfig.Instance.GetNightMareShowReward(conf.ShowRewardMapCalabash()));
			if (dictionary != null)
			{
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					list.Add(new DropRewardItemData
					{
						Type = ERoleDevItemType.Reward,
						ItemId = item.Key,
						Count = item.Value,
						HaveFinish = false
					});
				}
			}
		}
		return list;
	}
}
