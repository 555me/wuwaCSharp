using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.RoleDevelop;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class PeriodicityChallengeTitleItem : UiPanelBase
{
	private SoundAreaDetectionRecord? Data;

	private EPeriodicityChallengeType Type;

	private GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>? RewardScroll;

	private RoleDevelopItemRoleBadge? RoleBadge;

	private Dictionary<int, int>? LastRefreshReward;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>(GetScrollViewWithScrollbar(6), OnRewardLayoutUpdater);
		UUIItem item = GetItem(9);
		if (item != null)
		{
			RoleBadge = new RoleDevelopItemRoleBadge();
			RoleBadge.CreateByActor(((UActorComponent)item).GetOwner());
		}
	}

	public void RefreshItem(SoundAreaDetectionRecord data)
	{
		Data = data;
		Type = (EPeriodicityChallengeType)Data.PeriodicityChallengeType;
		RefreshTitleItem();
		RefreshTimeItem();
		RefreshReward();
		RefreshRoleBadge();
	}

	private void RefreshRoleBadge()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (RoleBadge == null)
		{
			return;
		}
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		Nullable val = Data?.Conf;
		if (instance == null || !val.HasValue)
		{
			RoleBadge.SetUiActive(visibility: false);
			return;
		}
		int id;
		if (!val.Value.IsT1)
		{
			SilentAreaDetection asT = val.Value.AsT2;
			id = asT.Id;
		}
		else
		{
			DungeonDetection asT2 = val.Value.AsT1;
			id = asT2.Id;
		}
		int item = id;
		bool flag = instance.DevTargetRoleId != 0 && instance.GetDevelopRoleDeficitDetectionIdSet().Contains(item);
		RoleBadge.SetUiActive(flag);
		if (flag)
		{
			RoleBadge.SetRoleHeadIconPath(instance.GetDevelopRoleIconPath());
		}
	}

	private void RefreshTitleItem()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Nullable detectionTitlePanelConfig = AdventureGuideConfig.Instance.GetDetectionTitlePanelConfig(Data.DetectionTitlePanel);
		if (!detectionTitlePanelConfig.HasValue)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		DetectionTitlePanel value = detectionTitlePanelConfig.Value;
		SetTextureByPath(value.BgTexture, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = detectionTitlePanelConfig.Value;
		instance.SetLocalTextNew(text, value.TitleText);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(5);
		value = detectionTitlePanelConfig.Value;
		instance2.TrySetLocalTextNew(text2, value.SubTitleText);
	}

	private void RefreshTimeItem()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		Nullable secondaryGuideDataConf = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf(Data.Secondary);
		SecondaryGuideData value = secondaryGuideDataConf.Value;
		if (value.TimeOutDay > 0 && IsTimeOutType())
		{
			ICountDown val = null;
			double num = 0.0;
			if (Type == EPeriodicityChallengeType.TowerVariation)
			{
				val = TowerModel.Instance.GetSeasonCountDownData();
				num = (double)MathUtils.Instance.LongToNumber(TowerModel.Instance.TowerEndTime.Value) - TimeUtil.Instance.GetServerTime();
			}
			if (Type == EPeriodicityChallengeType.ShipTowerPeriodicity)
			{
				val = ShipTowerModel.Instance.GetSeasonCountDownData();
				num = ShipTowerModel.Instance.GetRemainTime();
			}
			if (Type == EPeriodicityChallengeType.WeeklyRogue)
			{
				val = WeeklyRogueModel.Instance.ActivityDataNew.GetCycleCountDownData();
				num = (double)WeeklyRogueModel.Instance.ActivityDataNew.EndShowTime - TimeUtil.Instance.GetServerTime();
			}
			if (AdventureGuideModel.Instance.IsWheelTowerType(Type))
			{
				val = WheelTowerModel.Instance.ActivityData.GetCycleCountDownData();
				num = (double)WheelTowerModel.Instance.ActivityData.EndShowTime - TimeUtil.Instance.GetServerTime();
			}
			if (val == null)
			{
				GetItem(2).SetUIActive(false);
				return;
			}
			double num2 = num;
			value = secondaryGuideDataConf.Value;
			bool uIActive = num2 <= (double)(value.TimeOutDay * TimeUtil.Instance.OneDaySeconds);
			GetItem(2).SetUIActive(true);
			GetItem(3).SetUIActive(uIActive);
			GetText(4).SetText(val.CountDownText, true);
		}
		else
		{
			GetItem(2).SetUIActive(false);
		}
	}

	private void RefreshReward()
	{
		List<INewSoundDetectRewardItemData> list = new List<INewSoundDetectRewardItemData>();
		Dictionary<int, int> showReward = AdventureGuideConfig.Instance.GetShowReward(Data.ShowRewardMap);
		if (showReward == null || IsRewardMapEqual(LastRefreshReward, showReward))
		{
			return;
		}
		LastRefreshReward = showReward;
		foreach (int key in showReward.Keys)
		{
			TItem itemData = new TItem(new InventoryDefine.GetItemData(key, 0), showReward[key]);
			NewSoundDetectRewardItemData item = new NewSoundDetectRewardItemData
			{
				ItemData = itemData,
				HaveFinish = false
			};
			list.Add(item);
		}
		RewardScroll.RefreshByData(list, () =>
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			if (RewardScroll?.ContentItem?.Get() != null)
			{
				RewardScroll?.ScrollToLeft(0);
			}
		});
	}

	private bool IsRewardMapEqual(Dictionary<int, int>? map1, Dictionary<int, int>? map2)
	{
		if (map1 == null || map2 == null)
		{
			return map1 == map2;
		}
		if (map1.Count != map2.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in map1)
		{
			if (!map2.ContainsKey(item.Key) || map2[item.Key] != item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private NewSoundDetectRewardItem OnRewardLayoutUpdater()
	{
		return new NewSoundDetectRewardItem();
	}

	private bool IsTimeOutType()
	{
		if (Type != EPeriodicityChallengeType.TowerVariation && Type != EPeriodicityChallengeType.ShipTowerPeriodicity && Type != EPeriodicityChallengeType.WeeklyRogue && Type != EPeriodicityChallengeType.WheelTowerNormal)
		{
			return Type == EPeriodicityChallengeType.WheelTowerEndless;
		}
		return true;
	}
}
