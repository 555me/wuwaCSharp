using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InstanceDungeonEntrancePanel;

public class WeeklyRogueEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int WeeklyRoguePanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueEntrancePanel _003C_003E4__this;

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
			WeeklyRogueEntrancePanel weeklyRogueEntrancePanel = _003C_003E4__this;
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
					weeklyRogueEntrancePanel.RewardsView = new RewardItemBar();
					RewardItemBar? rewardsView = weeklyRogueEntrancePanel.RewardsView;
					UUIItem? item = weeklyRogueEntrancePanel.GetItem(8);
					val2 = rewardsView.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				val2 = ((WorldMapSecondaryUiLayoutA)weeklyRogueEntrancePanel).OnBeforeStartAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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

	protected RewardItemBar? RewardsView;

	private int EntranceId;

	private TeleportMarkItem? SelectedMarkItem;

	private GenericLayoutAdd<InstanceDungeonCostTip>? InstanceCostTipView;

	private TimerHandle? TimerId;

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

	public override UUIItem GetGuideFocusUiItem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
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
		return (UUIItem)obj;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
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
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length == 0 || !(param[0] is TeleportMarkItem teleportMarkItem))
		{
			return;
		}
		SelectedMarkItem = teleportMarkItem;
		LayoutContext.MarkItem = teleportMarkItem;
		EntranceId = SelectedMarkItem.MarkConfigId;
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
		int num;
		if (!entranceConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeonEntrance valueOrDefault = entranceConfig.GetValueOrDefault();
			num = valueOrDefault.UnLockCondition;
		}
		int num2 = num;
		if (num2 == 0 || FunctionModel.Instance.IsOpen(num2))
		{
			return;
		}
		Nullable val = FunctionConfig.Instance?.GetFunctionCondition(num2);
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

	protected override void OnCloseWorldMapSecondaryUi()
	{
		InstanceCostTipView?.ClearChildren();
	}

	protected string GetRemainTime()
	{
		double cycleRemainTime = WeeklyRogueModel.Instance.ActivityData.GetCycleRemainTime();
		ETimeType[] timeTypeData = GetTimeTypeData(cycleRemainTime);
		return TimeUtil.Instance.GetCountDownDataFormat2(cycleRemainTime, timeTypeData[0], timeTypeData[1]).CountDownText ?? "";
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
		List<TItem> previewReward = WeeklyRogueModel.Instance.ActivityData.GetPreviewReward();
		if (previewReward.Count == 0)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		int count = Math.Min(previewReward.Count, 5);
		List<TItem> range = previewReward.GetRange(0, count);
		for (int i = 0; i < range.Count; i++)
		{
			TItem value = range[i];
			value.Count = 0;
			range[i] = value;
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		RewardsView?.RebuildRewardsByData(range);
	}

	private void UpdateInstanceList()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		RefreshReward();
		RefreshTimeItem();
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

	private void RefreshTimeItem()
	{
		if (WeeklyRogueModel.Instance.ActivityData != null)
		{
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView?.GetLayoutItemByKey("rogueTime") as InstanceDungeonCostTip;
			if (instanceDungeonCostTip == null)
			{
				InstanceCostTipView?.AddItemToLayout(new object[1] { "rogueTime" });
				instanceDungeonCostTip = InstanceCostTipView?.GetLayoutItemByKey("rogueTime") as InstanceDungeonCostTip;
			}
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			string remainTime = GetRemainTime();
			instanceDungeonCostTip.SetRightText(remainTime);
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Rogue_Time", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip.SetLeftText(leftText);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
	}

	private void RefreshShopProgressItem()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		WeeklyRogueData weeklyRogueData = WeeklyRogueModel.Instance?.ActivityData;
		if (weeklyRogueData != null)
		{
			InstanceCostTipView?.AddItemToLayout(new object[1] { "rougeScore" });
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView?.GetLayoutItemByKey("rougeScore") as InstanceDungeonCostTip;
			instanceDungeonCostTip.SetIconVisible(visible: false);
			instanceDungeonCostTip.SetStarVisible(visible: false);
			string text = ConfigMultiTextLang.GetLocalTextNew("WeRogueMapScoreText", (string)null) ?? "{0}";
			string[] array = new string[1];
			Nullable cycleConfig = weeklyRogueData.GetCycleConfig();
			object obj;
			if (!cycleConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RogueWeeklyCycle valueOrDefault = cycleConfig.GetValueOrDefault();
				obj = valueOrDefault.BaseScore.ToString();
			}
			if (obj == null)
			{
				obj = "0";
			}
			array[0] = (string)obj;
			string rightText = StringUtils.Format(text, array);
			instanceDungeonCostTip.SetRightText(rightText);
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_Weekly_Rogue_Week_Score", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip.SetLeftText(leftText);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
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
