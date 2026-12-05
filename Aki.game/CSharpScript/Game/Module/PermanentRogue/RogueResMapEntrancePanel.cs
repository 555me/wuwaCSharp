using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResMapEntrancePanel : WorldMapSecondaryUiLayoutA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueResMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResMapEntrancePanel rogueResMapEntrancePanel = _003C_003E4__this;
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
						goto IL_00e8;
					}
					rogueResMapEntrancePanel.RewardsView = new RewardItemBar();
					val2 = rogueResMapEntrancePanel.RewardsView.CreateThenShowByActorAsync(((UActorComponent)rogueResMapEntrancePanel.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				val2 = ((WorldMapSecondaryUiLayoutA)rogueResMapEntrancePanel).OnBeforeStartAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_00e8;
				IL_00e8:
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

	protected RewardItemBar? RewardsView;

	private int EntranceId;

	private TeleportMarkItem? SelectedMarkItem;

	private GenericLayoutAdd<InstanceDungeonCostTip>? InstanceCostTipView;

	private TimerHandle? TimerId;

	private readonly string RemainTimeText = "{0}";

	private const string ROGUE_SCORE_KEY = "rougeScore";

	private const string ROGUE_TASK = "rougeTask";

	private const string ROGUE_PROGRESS = "rougeProgress";

	private const string ROGUE_TIME = "rogueTime";

	private Nullable EntranceConfig
	{
		get
		{
			int? num = ((EntranceId != 0) ? new int?(InstanceDungeonEntranceConfig.Instance.GetEntranceIdByMarkId(EntranceId)) : ((int?)null));
			if (!num.HasValue)
			{
				return null;
			}
			return InstanceDungeonEntranceConfig.Instance.GetConfig(num.Value);
		}
	}

	public override string GetResourceId()
	{
		return "UiView_InstanceEntranceTip_Prefab";
	}

	public override UUIItem? GetGuideFocusUiItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetButton(11)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		return (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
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
		GetItem(32).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		InstanceCostTipView.ClearChildren();
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
		}
		base.OnBeforeDestroy();
	}

	protected ILayoutItem<InstanceDungeonCostTip> OnInstanceRefresh(object data, UUIItem uiItem, int index, int originalItemIndex)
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
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length == 0 || !(param[0] is TeleportMarkItem teleportMarkItem))
		{
			return;
		}
		SelectedMarkItem = teleportMarkItem;
		LayoutContext.MarkItem = teleportMarkItem;
		EntranceId = SelectedMarkItem.MarkConfigId;
		if (EntranceId == 0)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)78, "副本入口弹窗打开错误，副本入口表中找不到对应的地图标记Id！", new ReadOnlySpan<(string, object)>(("MarkId", (object)teleportMarkItem.MarkConfigId)));
			return;
		}
		InitView();
		UpdateInstanceList();
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
		InstanceDungeonEntrance value = EntranceConfig.Value;
		int unLockCondition = value.UnLockCondition;
		if (unLockCondition != 0 && !FunctionModel.Instance.IsOpen(unLockCondition))
		{
			Nullable functionCondition = FunctionConfig.Instance.GetFunctionCondition(unLockCondition);
			ConditionConfig instance = ConditionConfig.Instance;
			FunctionCondition value2 = functionCondition.Value;
			Nullable conditionGroupConfig = instance.GetConditionGroupConfig(value2.OpenConditionId);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(4);
			ConditionGroup value3 = conditionGroupConfig.Value;
			instance2.SetLocalTextNew(text, value3.HintText);
		}
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		InstanceCostTipView?.ClearChildren();
	}

	protected string GetRemainTime()
	{
		long endTime = MathUtils.Instance.LongToNumber(ActivityPermanentRogueModel.Instance.GetTaskEndTime());
		return ActivityModel.Instance.GetRemainTimeText(endTime, RemainTimeText) ?? "";
	}

	private void InitView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable entranceConfig = EntranceConfig;
		if (entranceConfig.HasValue)
		{
			UUIText? text = GetText(4);
			InstanceDungeonEntrance value = entranceConfig.Value;
			text.ShowTextNew(value.Description);
			WorldMapSecondaryUiLayoutHelper.UpdateIcon(LayoutContext);
			UUIText? text2 = GetText(1);
			value = entranceConfig.Value;
			text2.ShowTextNew(value.Name);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			GetItem(9).SetUIActive(!SelectedMarkItem.IsFogUnlock);
			GetText(10).ShowTextNew("Instance_Dungeon_Rcommand_Text");
			LguiUtil.Instance.SetLocalTextNew(GetText(36), "Instance_RogueInstanceEntrance_Progress");
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
		}
	}

	private void RefreshReward()
	{
		List<TItem> previewReward = ActivityPermanentRogueModel.Instance.GetActivityData().GetPreviewReward();
		if (previewReward.Count == 0)
		{
			GetItem(8).SetUIActive(false);
			return;
		}
		List<TItem> list = ((previewReward.Count > 5) ? previewReward.GetRange(0, 5) : previewReward);
		for (int i = 0; i < list.Count; i++)
		{
			TItem value = list[i];
			value.Count = 0;
			list[i] = value;
		}
		GetItem(8).SetUIActive(true);
		RewardsView.RebuildRewardsByData(list);
	}

	private void UpdateInstanceList()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		RefreshReward();
		if (!ActivityPermanentRogueModel.Instance.GetTaskIsEnd())
		{
			RefreshTimeItem();
			RefreshTaskItem();
			if (TimerId != null)
			{
				TimerSystem.GameplayTimeInstance.Remove(TimerId);
			}
			TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
			{
				RefreshTimeItem();
			}), 1000f, 1f, (Stat)null, (string)null, true);
		}
		RefreshInstItem();
		RefreshShopProgressItem();
	}

	private void RefreshTimeItem()
	{
		if (ActivityPermanentRogueModel.Instance.GetActivityData() != null)
		{
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey("rogueTime") as InstanceDungeonCostTip;
			if (instanceDungeonCostTip == null)
			{
				InstanceCostTipView.AddItemToLayout(new object[1] { "rogueTime" });
				instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey("rogueTime") as InstanceDungeonCostTip;
			}
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			string remainTime = GetRemainTime();
			instanceDungeonCostTip.SetRightText(remainTime);
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RogueRes_MapNote_4", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip.SetLeftText(leftText);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
	}

	private void RefreshInstItem()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityPermanentRogueModel.Instance.GetActivityData() != null)
		{
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey("rougeProgress") as InstanceDungeonCostTip;
			if (instanceDungeonCostTip == null)
			{
				InstanceCostTipView.AddItemToLayout(new object[1] { "rougeProgress" });
				instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey("rougeProgress") as InstanceDungeonCostTip;
			}
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			int newSeasonId = ActivityPermanentRogueModel.Instance.GetNewSeasonId();
			RogueResDungeonConfig value = ConfigRogueResDungeonConfigById.GetConfig(ActivityPermanentRogueModel.Instance.GetLatestDungeon(newSeasonId), true).Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null);
			instanceDungeonCostTip.SetRightText(localTextNew);
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RogueRes_MapNote_1", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip.SetLeftText(leftText);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
	}

	private void RefreshTaskItem()
	{
		if (ActivityPermanentRogueModel.Instance.GetActivityData() != null)
		{
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey("rougeTask") as InstanceDungeonCostTip;
			if (instanceDungeonCostTip == null)
			{
				InstanceCostTipView.AddItemToLayout(new object[1] { "rougeTask" });
				instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey("rougeTask") as InstanceDungeonCostTip;
			}
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			int[] taskCount = ActivityPermanentRogueModel.Instance.GetTaskCount();
			instanceDungeonCostTip.SetRightText($"{taskCount[0]}/{taskCount[1]}");
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RogueRes_MapNote_2", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip.SetLeftText(leftText);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
	}

	private void RefreshShopProgressItem()
	{
		if (ActivityPermanentRogueModel.Instance.GetActivityData() != null)
		{
			InstanceCostTipView.AddItemToLayout(new object[1] { "rougeScore" });
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey("rougeScore") as InstanceDungeonCostTip;
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			int newSeasonId = ActivityPermanentRogueModel.Instance.GetNewSeasonId();
			int[] shopCount = ActivityPermanentRogueModel.Instance.GetShopCount(newSeasonId);
			string rightText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Weekly_Rogue_Score", (string)null) ?? "{0}", new string[1] { $"{shopCount[0]}/{shopCount[1]}" });
			instanceDungeonCostTip.SetRightText(rightText);
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RogueRes_MapNote_3", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip.SetLeftText(leftText);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
	}
}
