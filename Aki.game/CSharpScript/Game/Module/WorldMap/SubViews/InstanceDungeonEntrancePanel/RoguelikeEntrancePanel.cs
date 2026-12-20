using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InstanceDungeonEntrancePanel;

public class RoguelikeEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int RoguelikePanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeEntrancePanel roguelikeEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ef;
					}
					roguelikeEntrancePanel.RewardsView = new RewardItemBar();
					RewardItemBar? rewardsView = roguelikeEntrancePanel.RewardsView;
					UUIItem? item = roguelikeEntrancePanel.GetItem(8);
					val2 = rewardsView.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = ((WorldMapSecondaryUiLayoutA)roguelikeEntrancePanel).OnBeforeStartAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_00ef;
				IL_00ef:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string ROGUE_SCORE_KEY = "rougeScore";

	private const string ROGUE_TIME = "rogueTime";

	private const string ROGUE_ACHIEVEMENT_PROGRESS = "rogueAchievementProgress";

	private const string ROGUE_DIFFICULTY_PROGRESS = "rogueDifficultyProgress";

	private int EntranceId;

	private TeleportMarkItem? SelectedMarkItem;

	private GenericLayoutAdd<InstanceDungeonCostTip>? InstanceCostTipView;

	private TimerHandle? TimerId;

	protected RewardItemBar? RewardsView;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		base.OnStart();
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

	protected override void OnBeforeDestroy()
	{
		InstanceCostTipView?.ClearChildren();
		if (TimerId != null)
		{
			TimerSystem.Instance.Remove(TimerId);
		}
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

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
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
			Log.Instance.Error((ELogModule)105, (ELogAuthor)87, "副本入口弹窗打开错误，副本入口表中找不到对应的地图标记Id！", new ReadOnlySpan<(string, object)>(("MarkId", (object)teleportMarkItem.MarkConfigId)));
			return;
		}
		InitView();
		UpdateInstanceList();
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
			LguiUtil.Instance.SetLocalTextNew(GetText(36), "Instance_RogueInstanceEntrance_Progress");
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
		}
	}

	private void RefreshReward()
	{
		List<TItem> list = ActivityRogueController.Instance?.GetCurrentActivityData()?.GetPreviewReward();
		if (list == null || list.Count == 0)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		int num = Math.Min(list.Count, 5);
		TItem[] array = new TItem[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = list[i];
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j].Count = 0;
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		RewardsView?.RebuildRewardsByData(new List<TItem>(array));
	}

	private void UpdateInstanceList()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		int? num = InstanceDungeonEntranceConfig.Instance?.GetInstanceDungeonEntranceFlowId(EntranceId);
		RefreshReward();
		if (num != 6)
		{
			return;
		}
		RoguelikeModel instance = RoguelikeModel.Instance;
		if (instance == null || !instance.CheckRogueIsOpen())
		{
			RefreshEmptyItem();
			return;
		}
		RefreshTimeItem();
		RefreshDifficultyItem();
		RefreshAchievementItem();
		RefreshShopProgressItem();
		if (TimerId != null)
		{
			TimerSystem.Instance.Remove(TimerId);
		}
		TimerId = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			RefreshTimeItem();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RefreshEmptyItem()
	{
		InstanceCostTipView?.AddItemToLayout(new object[1] { "rougeScore" });
		if (InstanceCostTipView?.GetLayoutItemByKey("rougeScore") is InstanceDungeonCostTip instanceDungeonCostTip)
		{
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			instanceDungeonCostTip.SetRightText("");
			instanceDungeonCostTip.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("Rogue_Function_End_Tip", (string)null) ?? "");
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
	}

	private void RefreshTimeItem()
	{
		if (ActivityRogueController.Instance?.GetCurrentActivityData()?.SeasonData != null)
		{
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView?.GetLayoutItemByKey("rogueTime") as InstanceDungeonCostTip;
			if (instanceDungeonCostTip == null)
			{
				InstanceCostTipView?.AddItemToLayout(new object[1] { "rogueTime" });
				instanceDungeonCostTip = InstanceCostTipView?.GetLayoutItemByKey("rogueTime") as InstanceDungeonCostTip;
			}
			if (instanceDungeonCostTip != null)
			{
				instanceDungeonCostTip.SetIconVisible(visible: false);
				instanceDungeonCostTip.SetStarVisible(visible: false);
				string remainTime = GetRemainTime();
				instanceDungeonCostTip.SetRightText(remainTime);
				string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Rogue_Time", (string)null) ?? "", new string[1] { "" });
				instanceDungeonCostTip.SetLeftText(leftText);
				instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
			}
		}
	}

	private void RefreshDifficultyItem()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance?.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return;
		}
		InstanceCostTipView?.AddItemToLayout(new object[1] { "rogueDifficultyProgress" });
		if (!(InstanceCostTipView?.GetLayoutItemByKey("rogueDifficultyProgress") is InstanceDungeonCostTip instanceDungeonCostTip))
		{
			return;
		}
		instanceDungeonCostTip.SetIconVisible(visible: false);
		instanceDungeonCostTip.SetStarVisible(visible: false);
		Nullable val2 = RoguelikeConfig.Instance?.GetRogueSeasonConfigById(val.SeasonId);
		InstanceDungeonEntranceConfig instance = InstanceDungeonEntranceConfig.Instance;
		Nullable val3;
		if (instance == null)
		{
			val3 = null;
		}
		else
		{
			int id;
			if (!val2.HasValue)
			{
				id = 0;
			}
			else
			{
				RogueSeason valueOrDefault = val2.GetValueOrDefault();
				id = valueOrDefault.InstanceDungeonEntrance;
			}
			val3 = instance.GetConfig(id);
		}
		Nullable val4 = val3;
		InstanceDungeonEntrance val5;
		if (val4.HasValue)
		{
			val5 = val4.GetValueOrDefault();
			if (val5.InstanceDungeonListLength <= 0)
			{
				return;
			}
		}
		int num = 0;
		val5 = val4.Value;
		Span<int> instanceDungeonListBytes = val5.GetInstanceDungeonListBytes();
		for (int i = 0; i < instanceDungeonListBytes.Length; i++)
		{
			int num2 = instanceDungeonListBytes[i];
			if (!ExchangeRewardModel.Instance.IsFinishInstance(num2))
			{
				num = num2;
				break;
			}
		}
		if (num == 0)
		{
			val5 = val4.Value;
			if (val5.InstanceDungeonListLength > 0)
			{
				val5 = val4.Value;
				InstanceDungeonEntrance value = val4.Value;
				num = val5.InstanceDungeonList(value.InstanceDungeonListLength - 1);
			}
		}
		Nullable val6 = InstanceDungeonConfig.Instance?.GetConfig(num);
		object obj;
		if (!val6.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault2 = val6.GetValueOrDefault();
			obj = valueOrDefault2.DifficultyDesc(0);
		}
		if (obj == null)
		{
			obj = "";
		}
		instanceDungeonCostTip.SetRightText(ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? "");
		string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Rogue_Difficulty_Process", (string)null) ?? "", new string[1] { "" });
		instanceDungeonCostTip.SetLeftText(leftText);
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
	}

	private void RefreshAchievementItem()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance?.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return;
		}
		InstanceCostTipView?.AddItemToLayout(new object[1] { "rogueAchievementProgress" });
		if (!(InstanceCostTipView?.GetLayoutItemByKey("rogueAchievementProgress") is InstanceDungeonCostTip instanceDungeonCostTip))
		{
			return;
		}
		instanceDungeonCostTip.SetIconVisible(visible: false);
		instanceDungeonCostTip.SetStarVisible(visible: false);
		Nullable val2 = RoguelikeConfig.Instance?.GetRogueSeasonConfigById(val.SeasonId);
		if (!val2.HasValue)
		{
			return;
		}
		AchievementModel instance = AchievementModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			RogueSeason value = val2.Value;
			obj = instance.GetAchievementCategoryGroups(value.Achievement);
		}
		List<AchievementGroupData> list = (List<AchievementGroupData>)obj;
		int num = 0;
		int num2 = 0;
		if (list != null)
		{
			foreach (AchievementGroupData item in list)
			{
				AchievementGroupData achievementGroupData = AchievementModel.Instance?.GetAchievementGroupData(item.GetId());
				if (achievementGroupData != null)
				{
					num += achievementGroupData.GetCurrentProgress();
					num2 += achievementGroupData.GetMaxProgress();
				}
			}
		}
		string rightText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Rogue_Score", (string)null) ?? "{0}/{1}", new string[2]
		{
			num.ToString(),
			num2.ToString()
		});
		instanceDungeonCostTip.SetRightText(rightText);
		string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Rogue_Achievement_Count", (string)null) ?? "", new string[1] { "" });
		instanceDungeonCostTip.SetLeftText(leftText);
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
	}

	private void RefreshShopProgressItem()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance?.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return;
		}
		InstanceCostTipView?.AddItemToLayout(new object[1] { "rougeScore" });
		if (!(InstanceCostTipView?.GetLayoutItemByKey("rougeScore") is InstanceDungeonCostTip instanceDungeonCostTip))
		{
			return;
		}
		instanceDungeonCostTip.SetIconVisible(visible: false);
		instanceDungeonCostTip.SetStarVisible(visible: false);
		RoguelikeModel instance = RoguelikeModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable paramConfigBySeasonId = instance.GetParamConfigBySeasonId();
			if (!paramConfigBySeasonId.HasValue)
			{
				num = null;
			}
			else
			{
				RogueParam valueOrDefault = paramConfigBySeasonId.GetValueOrDefault();
				num = valueOrDefault.WeekTokenMaxCount;
			}
		}
		int num2 = num ?? 1;
		string rightText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Rogue_Score", (string)null) ?? "{0}/{1}", new string[2]
		{
			val.TokenItemCount.ToString(),
			num2.ToString()
		});
		instanceDungeonCostTip.SetRightText(rightText);
		string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Rogue_Week_Score", (string)null) ?? "", new string[1] { "" });
		instanceDungeonCostTip.SetLeftText(leftText);
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		InstanceCostTipView?.ClearChildren();
	}

	public override UUIItem GetGuideFocusUiItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetButton(11)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		return (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
	}

	protected string GetRemainTime()
	{
		ActivityRogueData activityRogueData = ActivityRogueController.Instance?.GetCurrentActivityData();
		if (activityRogueData == null)
		{
			return "";
		}
		bool flag = activityRogueData.CheckIfInShowTime();
		bool flag2 = activityRogueData.CheckIfInOpenTime();
		if (!flag2 && !flag)
		{
			return TextConfig.Instance?.GetTextContentIdById("ActiveClose") ?? "";
		}
		long endOpenTime = activityRogueData.EndOpenTime;
		long endShowTime = activityRogueData.EndShowTime;
		long num = 0L;
		if (activityRogueData.EndOpenTime != 0L)
		{
			num = (flag2 ? endOpenTime : endShowTime);
		}
		else
		{
			num = endShowTime;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num2 = Math.Max((double)num - serverTime, 1.0);
		ETimeType[] timeTypeData = GetTimeTypeData(num2);
		return TimeUtil.Instance.GetCountDownDataFormat2(num2, timeTypeData[0], timeTypeData[1]).CountDownText ?? "";
	}

	private ETimeType[] GetTimeTypeData(double remainTime)
	{
		if (remainTime > 86400.0)
		{
			return new ETimeType[2]
			{
				(ETimeType)3,
				(ETimeType)2
			};
		}
		if (remainTime > 3600.0)
		{
			return new ETimeType[2]
			{
				(ETimeType)2,
				(ETimeType)1
			};
		}
		if (remainTime > 60.0)
		{
			return new ETimeType[2]
			{
				(ETimeType)1,
				default
			};
		}
		return new ETimeType[2];
	}
}
