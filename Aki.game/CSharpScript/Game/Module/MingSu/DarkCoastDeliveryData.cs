using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.MingSu;

public class DarkCoastDeliveryData : MingSuInstance
{
	private readonly List<DarkCoastDeliveryLevelData> LevelDataList = new List<DarkCoastDeliveryLevelData>();

	public DarkCoastDeliveryData(int id)
		: base(id)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (!DragonPoolConfig.HasValue)
		{
			return;
		}
		DragonPool value = DragonPoolConfig.Value;
		for (int i = 0; i < value.DarkCoastDeliveryListLength; i++)
		{
			int id2 = value.DarkCoastDeliveryList(i);
			Nullable darkCoastDeliveryById = CollectItemConfig.Instance.GetDarkCoastDeliveryById(id2);
			if (darkCoastDeliveryById.HasValue)
			{
				DarkCoastDelivery value2 = darkCoastDeliveryById.Value;
				int goal = ((i < value.GoalLength) ? value.Goal(i) : 0);
				int dropId = ((i < value.DropIdsLength) ? value.DropIds(i) : 0);
				LevelDataList.Add(new DarkCoastDeliveryLevelData(value2, goal, dropId));
			}
		}
	}

	public override void SetDragonPoolLevel(int level)
	{
		base.SetDragonPoolLevel(level);
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			LevelDataList[i].SetIsUnLockState(level);
		}
	}

	public override void SetLevelGainList(int levelGain)
	{
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			DarkCoastDeliveryLevelData darkCoastDeliveryLevelData = LevelDataList[i];
			darkCoastDeliveryLevelData.SetReceiveRewardState(levelGain >= darkCoastDeliveryLevelData.Id);
		}
	}

	public void RefreshLevelDataState(int[] defeatGuardIds, int[] receivedGuardList)
	{
		for (int i = 0; i < defeatGuardIds.Length; i++)
		{
			GetLevelData(defeatGuardIds[i])?.SetDefeatedGuardState(state: true);
		}
		for (int j = 0; j < receivedGuardList.Length; j++)
		{
			GetLevelData(receivedGuardList[j])?.SetReceivedGuardRewardState(state: true);
		}
	}

	public DarkCoastDeliveryLevelData? GetLevelData(int level)
	{
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			DarkCoastDeliveryLevelData darkCoastDeliveryLevelData = LevelDataList[i];
			if (darkCoastDeliveryLevelData.Id == level)
			{
				return darkCoastDeliveryLevelData;
			}
		}
		return null;
	}

	public List<DarkCoastDeliveryLevelData> GetLevelDataList()
	{
		return LevelDataList;
	}

	public string GetCurLevelTexturePath()
	{
		return GetLevelTexturePath(GetDragonPoolLevel());
	}

	public string GetLevelTexturePath(int level)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		DarkCoastDeliveryLevelData levelData = GetLevelData(level);
		if (levelData != null)
		{
			DarkCoastDelivery config = levelData.Config;
			return config.LevelTexture ?? "";
		}
		return ConfigCommonParamById.GetStringConfig("DarkShoreDefaultLevel") ?? "";
	}

	public IActivityRewardViewData GetActivityRewardViewData()
	{
		List<IActivityRewardData> activityRewardDataList = GetActivityRewardDataList();
		ActivityRewardDataPage item = new ActivityRewardDataPage
		{
			DataList = activityRewardDataList
		};
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage> { item },
			Source = EActivityRewardSource.DarkCoastDelivery
		};
	}

	private List<IActivityRewardData> GetActivityRewardDataList()
	{
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("DarkShoreRewardGet", (string)null);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("DarkShoreRewardNotAchieved", (string)null);
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			DarkCoastDeliveryLevelData darkCoastDeliveryLevelData = LevelDataList[i];
			List<TItem> rewardItems = darkCoastDeliveryLevelData.GetRewardItems();
			EActivityRewardState darkCoastDeliveryRewardState = darkCoastDeliveryLevelData.GetDarkCoastDeliveryRewardState();
			string text = ((darkCoastDeliveryRewardState == EActivityRewardState.Enable) ? localTextNew : localTextNew2);
			TItem[] array = new TItem[rewardItems.Count];
			for (int j = 0; j < rewardItems.Count; j++)
			{
				array[j] = rewardItems[j];
			}
			ActivityRewardData activityRewardData = new ActivityRewardData();
			activityRewardData.RewardList = array;
			activityRewardData.NameText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("DarkCoastDelivery_Reward", (string)null) ?? "", new string[1] { darkCoastDeliveryLevelData.Id.ToString() });
			activityRewardData.RewardState = darkCoastDeliveryRewardState;
			activityRewardData.RewardButtonRedDot = darkCoastDeliveryRewardState == EActivityRewardState.Enable;
			activityRewardData.RewardButtonText = text ?? "";
			activityRewardData.ClickFunction = () =>
			{
				MingSuController.SendMingSuHandRewardRequest(DragonPoolId);
			};
			ActivityRewardData item = activityRewardData;
			list.Add(item);
		}
		return list;
	}

	public bool GetRewardRedDotState()
	{
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			if (LevelDataList[i].GetDarkCoastDeliveryRewardState() == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		return false;
	}
}
