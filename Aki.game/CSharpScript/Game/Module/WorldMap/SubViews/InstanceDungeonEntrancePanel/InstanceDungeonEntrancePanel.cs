using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InstanceDungeonEntrancePanel;

public class InstanceDungeonEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int InstanceDungeonEntrancePanel = 0;
	}

	private const int HELP_ID = 89;

	private const string POWER_COST_KEY = "power";

	private const string COUNT_LIMMIT_KEY = "countLimit";

	private int EntranceId;

	private List<int> InstanceIdList = new List<int>();

	private TeleportMarkItem? SelectedMarkItem;

	private GenericLayoutAdd<InstanceDungeonCostTip>? InstanceCostTipView;

	private GenericLayout<InstanceTipGrid, IInstanceTipGridData>? InstanceScrollView;

	private Nullable EntranceConfig
	{
		get
		{
			if (EntranceId == 0)
			{
				return null;
			}
			return InstanceDungeonEntranceConfig.Instance?.GetConfig(EntranceId);
		}
	}

	public override string GetResourceId()
	{
		return "UiView_InstanceEntranceTip_Prefab";
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		}
		InstanceCostTipView = new GenericLayoutAdd<InstanceDungeonCostTip>((UUILayoutBase)(object)GetVerticalLayout(5), OnInstanceRefresh);
		InstanceScrollView = new GenericLayout<InstanceTipGrid, IInstanceTipGridData>((UUILayoutBase)(object)GetVerticalLayout(7), InitItem);
		base.OnStart();
	}

	protected override void OnBeforeDestroy()
	{
		InstanceCostTipView?.ClearChildren();
		base.OnBeforeDestroy();
	}

	private ILayoutItem<InstanceDungeonCostTip> OnInstanceRefresh(object data, UUIItem uiItem, int index, int originalItemIndex)
	{
		InstanceDungeonCostTip instanceDungeonCostTip = new InstanceDungeonCostTip();
		instanceDungeonCostTip.SetRootActor(((UActorComponent)uiItem).GetOwner());
		return new LayoutItem<InstanceDungeonCostTip>
		{
			Key = data,
			Value = instanceDungeonCostTip
		};
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(32);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length == 0 || !(param[0] is TeleportMarkItem teleportMarkItem))
		{
			return;
		}
		SelectedMarkItem = teleportMarkItem;
		LayoutContext.MarkItem = teleportMarkItem;
		int num;
		if (teleportMarkItem == null)
		{
			num = 0;
		}
		else
		{
			MapMark value = teleportMarkItem.MarkConfig.Value;
			num = value.RelativeId;
		}
		int num2 = num;
		int markConfigId = teleportMarkItem.MarkConfigId;
		EntranceId = ((num2 != 0) ? num2 : (InstanceDungeonEntranceConfig.Instance?.GetEntranceIdByMarkId(markConfigId) ?? 0));
		if (EntranceId == 0)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)87, "副本入口弹窗打开错误，副本入口表中找不到对应的地图标记Id！", new ReadOnlySpan<(string, object)>(("MarkId", (object)markConfigId)));
			return;
		}
		InitView();
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.InstEntranceDetailRequest(EntranceId), (Action<bool>)((bool _) =>
		{
			UpdateInstanceList();
			UpdateCost();
		}));
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
		Nullable entranceConfig = EntranceConfig;
		int num3;
		if (!entranceConfig.HasValue)
		{
			num3 = 0;
		}
		else
		{
			InstanceDungeonEntrance valueOrDefault = entranceConfig.GetValueOrDefault();
			num3 = valueOrDefault.UnLockCondition;
		}
		int num4 = num3;
		if (num4 == 0 || FunctionModel.Instance.IsOpen(num4))
		{
			return;
		}
		Nullable val = FunctionConfig.Instance?.GetFunctionCondition(num4);
		ConditionConfig instance = ConditionConfig.Instance;
		Nullable val2;
		if (instance == null)
		{
			val2 = null;
		}
		else
		{
			int conditionGroupId;
			if (!val.HasValue)
			{
				conditionGroupId = 0;
			}
			else
			{
				FunctionCondition valueOrDefault2 = val.GetValueOrDefault();
				conditionGroupId = valueOrDefault2.OpenConditionId;
			}
			val2 = instance.GetConditionGroupConfig(conditionGroupId);
		}
		Nullable val3 = val2;
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(4);
		object obj;
		if (!val3.HasValue)
		{
			obj = null;
		}
		else
		{
			ConditionGroup valueOrDefault3 = val3.GetValueOrDefault();
			obj = valueOrDefault3.HintText;
		}
		if (obj == null)
		{
			obj = "";
		}
		instance2.SetLocalTextNew(text, (string?)obj);
	}

	public List<int> GetMaxUnlockInstanceList()
	{
		List<int> list = new List<int>();
		if (InstanceIdList.Count == 0)
		{
			return list;
		}
		int num = InstanceDungeonConfig.Instance.GetRecommendLevel(InstanceIdList[0], WorldLevelModel.Instance.CurWorldLevel);
		foreach (int instanceId in InstanceIdList)
		{
			InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
			if (instance == null || !instance.CheckInstanceUnlock(instanceId))
			{
				continue;
			}
			int num2 = InstanceDungeonConfig.Instance?.GetRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel) ?? 0;
			if (num2 >= num)
			{
				if (num2 > num)
				{
					list.Clear();
					num = num2;
				}
				list.Add(instanceId);
			}
		}
		if (list.Count == 0)
		{
			foreach (int instanceId2 in InstanceIdList)
			{
				int num3 = InstanceDungeonConfig.Instance?.GetRecommendLevel(instanceId2, WorldLevelModel.Instance.CurWorldLevel) ?? 0;
				if (num3 <= num)
				{
					if (num3 < num)
					{
						list.Clear();
						num = num3;
					}
					list.Add(instanceId2);
				}
			}
		}
		list.Sort((int a, int b) =>
		{
			bool num4 = ExchangeRewardModel.Instance?.GetInstanceDungeonIfCanExchange(a) ?? false;
			bool flag = ExchangeRewardModel.Instance?.GetInstanceDungeonIfCanExchange(b) ?? false;
			return ((!num4) ? 1 : 0) - ((!flag) ? 1 : 0);
		});
		return list;
	}

	private void InitView()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable entranceConfig = EntranceConfig;
		if (entranceConfig.HasValue)
		{
			UUIText? text = GetText(4);
			InstanceDungeonEntrance value;
			if (text != null)
			{
				value = entranceConfig.Value;
				text.ShowTextNew(value.Description);
			}
			WorldMapSecondaryUiLayoutHelper.UpdateIcon(LayoutContext);
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				value = entranceConfig.Value;
				text2.ShowTextNew(value.Name);
			}
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				TeleportMarkItem? selectedMarkItem = SelectedMarkItem;
				item.SetUIActive(selectedMarkItem != null && !selectedMarkItem.IsFogUnlock);
			}
			UUIText? text3 = GetText(10);
			if (text3 != null)
			{
				text3.ShowTextNew("Instance_Dungeon_Rcommand_Text");
			}
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
		}
	}

	private void UpdateInstanceList()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		InstanceIdList.Clear();
		Dictionary<int, int> dictionary = InstanceDungeonEntranceModel.Instance?.GetSortedByTitleEntranceInstanceIdList(EntranceId);
		if (dictionary == null)
		{
			return;
		}
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(dictionary);
		list.Sort((KeyValuePair<int, int> a, KeyValuePair<int, int> b) => a.Value - b.Value);
		foreach (KeyValuePair<int, int> item3 in list)
		{
			InstanceIdList.Add(item3.Key);
		}
		InstanceIdList = GetMaxUnlockInstanceList();
		if (InstanceIdList.Count == 0)
		{
			return;
		}
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(InstanceIdList[0]);
		if (!val.HasValue)
		{
			return;
		}
		List<int> list2 = new List<int>();
		InstanceDungeon value = val.Value;
		list2.AddRange(value.GetCustomTypesBytes());
		ActivityDoubleRewardData activityDoubleRewardData = ActivityDoubleRewardController.Instance?.GetDungeonUpActivity(list2);
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(activityDoubleRewardData != null);
		}
		if (activityDoubleRewardData != null)
		{
			(string, int, int) numTxtAndParam = activityDoubleRewardData.GetNumTxtAndParam();
			LguiUtil.Instance.SetLocalTextNew(GetText(20), numTxtAndParam.Item1, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { numTxtAndParam.Item2, numTxtAndParam.Item3 }));
			LguiUtil.Instance.SetLocalTextNew(GetText(42), "Double_reward_tips_02");
		}
		var (flag, num, num2, textStringId, textStringId2) = MapHelper.GetDoubleRestAndMaxTimes(SelectedMarkItem);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(20), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				num.ToString(),
				num2.ToString()
			}));
			LguiUtil.Instance.SetLocalTextNew(GetText(42), textStringId2);
			UUIText? text = GetText(42);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(flag);
			}
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(flag || activityDoubleRewardData != null);
		}
		List<IInstanceTipGridData> list3 = new List<IInstanceTipGridData>();
		foreach (int instanceId in InstanceIdList)
		{
			list3.Add(new InstanceTipGridData
			{
				InstanceId = instanceId,
				IsDouble = flag
			});
		}
		InstanceScrollView?.RefreshByData(list3);
		value = val.Value;
		int rewardId = value.RewardId;
		ExchangeRewardConfig instance = ExchangeRewardConfig.Instance;
		int? num3;
		if (instance == null)
		{
			num3 = null;
		}
		else
		{
			Nullable exchangeRewardConfig = instance.GetExchangeRewardConfig(rewardId);
			if (!exchangeRewardConfig.HasValue)
			{
				num3 = null;
			}
			else
			{
				ExchangeReward valueOrDefault = exchangeRewardConfig.GetValueOrDefault();
				num3 = valueOrDefault.SharedId;
			}
		}
		int? num4 = num3;
		if (!num4.HasValue || num4.Value == 0)
		{
			return;
		}
		InstanceCostTipView?.AddItemToLayout(new object[1] { "countLimit" });
		if (InstanceCostTipView?.GetLayoutItemByKey("countLimit") is InstanceDungeonCostTip instanceDungeonCostTip)
		{
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_CanReceivedCount_Text", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip.SetLeftText(leftText);
			Nullable val2 = ExchangeRewardConfig.Instance?.GetExchangeShareConfig(num4.Value);
			if (val2.HasValue)
			{
				int num5 = ExchangeRewardModel.Instance?.GetExchangeRewardShareCount(num4.Value) ?? 0;
				ExchangeShared value2 = val2.Value;
				int maxCount = value2.MaxCount;
				int num6 = maxCount - num5;
				instanceDungeonCostTip.SetRightText(StringUtils.Format("{0}/{1}", new string[2]
				{
					num6.ToString(),
					maxCount.ToString()
				}));
			}
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
	}

	private void UpdateCost()
	{
		if (InstanceIdList.Count == 0)
		{
			return;
		}
		List<TItem> list = ExchangeRewardModel.Instance?.GetExchangeNormalConsume(InstanceIdList[0]);
		if (list != null && list.Count != 0)
		{
			InstanceCostTipView?.AddItemToLayout(new object[1] { "power" });
			if (InstanceCostTipView?.GetLayoutItemByKey("power") is InstanceDungeonCostTip instanceDungeonCostTip)
			{
				instanceDungeonCostTip.SetStarVisible(visible: false);
				int itemId = list[0].ItemData.ItemId;
				instanceDungeonCostTip.SetIconByItemId(itemId);
				instanceDungeonCostTip.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("CostStamina", (string)null) ?? "");
				instanceDungeonCostTip.SetHelpButtonVisible(visible: true);
				instanceDungeonCostTip.SetRightText(list[0].Count.ToString());
				instanceDungeonCostTip.SetClickHelpFunc(OnClickHelpButton);
			}
		}
	}

	private void OnClickHelpButton()
	{
		HelpController.Instance?.OpenHelpById(89);
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		InstanceCostTipView?.ClearChildren();
	}

	private InstanceTipGrid InitItem()
	{
		return new InstanceTipGrid();
	}

	public override UUIItem? GetGuideFocusUiItem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(11);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)button).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		return (UUIItem?)((obj is UUIItem) ? obj : null);
	}
}
