using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewMoonChasing : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardListItem = 2;

		public const int FunctionArea = 3;

		public const int PermanentTargetItem = 4;

		public const int PermanentButton = 5;

		public const int PermanentButtonRedDot = 6;

		public const int QuestPanelTips = 7;

		public const int ButtonReward = 8;

		public const int ButtonHandbook = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewMoonChasing _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewMoonChasing CS_0024_003C_003E8__locals24 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				UUIItem item5;
				switch (num)
				{
				default:
				{
					UUIItem item = CS_0024_003C_003E8__locals24.GetItem(0);
					CS_0024_003C_003E8__locals24.TitleComponent = new ActivityTitleTypeA();
					val2 = CS_0024_003C_003E8__locals24.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0233;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0233:
					val.GetResult();
					item2 = CS_0024_003C_003E8__locals24.GetItem(7);
					CS_0024_003C_003E8__locals24.QuestPanelTips = new ActivityQuestTipsItem();
					val2 = CS_0024_003C_003E8__locals24.QuestPanelTips.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					item3 = CS_0024_003C_003E8__locals24.GetItem(1);
					CS_0024_003C_003E8__locals24.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = CS_0024_003C_003E8__locals24.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0125;
					IL_01a9:
					val.GetResult();
					item4 = CS_0024_003C_003E8__locals24.GetItem(3);
					CS_0024_003C_003E8__locals24.FunctionalComponent = new ActivityFunctionalArea(CS_0024_003C_003E8__locals24.ActivityBaseData);
					val2 = CS_0024_003C_003E8__locals24.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0233;
					IL_0125:
					val.GetResult();
					item5 = CS_0024_003C_003E8__locals24.GetItem(2);
					CS_0024_003C_003E8__locals24.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = CS_0024_003C_003E8__locals24.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_01a9;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals24.HandbookBtn = new ButtonItem(CS_0024_003C_003E8__locals24.GetItem(9));
				CS_0024_003C_003E8__locals24.HandbookBtn.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals24.SkipToHandbook();
				});
				CS_0024_003C_003E8__locals24.RewardBtn = new ButtonItem(CS_0024_003C_003E8__locals24.GetItem(8));
				CS_0024_003C_003E8__locals24.RewardBtn.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals24.SkipToReward();
				});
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalArea? FunctionalComponent;

	private ActivityQuestTipsItem? QuestPanelTips;

	private ButtonItem? HandbookBtn;

	private ButtonItem? RewardBtn;

	protected new ActivityMoonChasingData? ActivityBaseData => base.ActivityBaseData as ActivityMoonChasingData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
	}

	protected override void OnSetData()
	{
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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			Activity value = localConfig.Value;
			string descTheme = value.DescTheme;
			bool flag = !StringUtils.IsEmpty(descTheme);
			TitleComponent.SetSubTitleVisible(flag);
			if (flag)
			{
				TitleComponent.SetSubTitleByTextId(descTheme);
			}
			TitleComponent.SetActivityBaseData(ActivityBaseData);
			TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
			value = localConfig.Value;
			string desc = value.Desc;
			DescriptionComponent.SetContentByTextId(desc);
			List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
			RewardListComponent.SetActive(previewReward.Count > 0);
			RewardListComponent.SetTitleByTextId("CollectActivity_reward");
			RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
			RewardListComponent.RefreshItemLayout(previewReward);
			GetItem(4).SetUIActive(false);
			FunctionalComponent.FunctionButton.SetFunction(JumpFunction);
			QuestPanelTips.SetActive(visibility: false);
			QuestPanelTips.SetRewardButtonFunction(PreStageQuestJump);
		}
	}

	protected override void OnRefreshView()
	{
		RefreshFunctionalComponent();
		RefreshQuestTips();
		RefreshButton();
		RefreshRedDot();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIItem guideUiItem = GetGuideUiItem("0");
		if (guideUiItem == null)
		{
			return null;
		}
		return new UUIItem[2] { guideUiItem, guideUiItem };
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityBaseData.Id)
		{
			RefreshRedDot();
		}
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshQuestTips()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityBaseData.IsPreStageQuestFinished();
		bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
		QuestPanelTips.SetActive(!flag && !preGuideQuestFinishState);
		if (!flag)
		{
			Nullable activityMoonChasingConfig = ActivityMoonChasingConfig.Instance.GetActivityMoonChasingConfig(ActivityBaseData.Id);
			ActivityQuestTipsItem? questPanelTips = QuestPanelTips;
			TrackMoonActivity value = activityMoonChasingConfig.Value;
			questPanelTips.SetContentByTextId(value.StageQuestTips);
		}
	}

	private void RefreshButton()
	{
		int handbookUnlockCount = MoonChasingModel.Instance.GetHandbookUnlockCount();
		int count = MoonChasingBuildingModel.Instance.GetAllBuildingData().Count;
		HandbookBtn.SetText(handbookUnlockCount + "/" + count);
		int targetTotalCount = MoonChasingRewardModel.Instance.TargetTotalCount;
		int num = Math.Min(targetTotalCount, MoonChasingRewardModel.Instance.TargetGetCount);
		RewardBtn.SetText(num + "/" + targetTotalCount);
	}

	private void PreStageQuestJump()
	{
		UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetPreStageQuestId());
	}

	private void RefreshFunctionalComponent()
	{
		bool flag = ActivityBaseData.IsUnLock();
		bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
		EMoonChasingActivityFlow activityFlowState = ActivityBaseData.ActivityFlowState;
		FunctionalComponent.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		FunctionalComponent.SetRewardButtonVisible(state: false);
		GetItem(6).SetUIActive(false);
		RewardBtn.SetActive(ActivityBaseData.PermanentTargetOn & flag & preGuideQuestFinishState);
		HandbookBtn.SetActive((flag & preGuideQuestFinishState) && activityFlowState == EMoonChasingActivityFlow.Activity);
		FunctionalComponent.FunctionButton.SetUiActive(flag);
		string showText = "Moonfiesta_Skip";
		if (activityFlowState == EMoonChasingActivityFlow.Close)
		{
			showText = "Moonfiesta_Memory";
		}
		else if (!preGuideQuestFinishState)
		{
			showText = "JumpToQuestText";
		}
		FunctionalComponent.FunctionButton.SetShowText(showText);
	}

	private void RefreshRedDot()
	{
		FunctionalComponent.FunctionButton.SetRedDotVisible(ActivityBaseData.IsHasMoonChasingRedDot());
		HandbookBtn.BindRedDot(ERedDotName.MoonChasingHandbook);
		RewardBtn.BindRedDot(ERedDotName.MoonChasingRewardAndShop);
	}

	private void SkipToReward()
	{
		if (ActivityBaseData.PermanentTargetOn)
		{
			bool canAccomplishTask = ActivityBaseData.ActivityFlowState == EMoonChasingActivityFlow.Activity;
			MoonChasingController.Instance.OpenRewardView(canAccomplishTask);
		}
	}

	private void SkipToHandbook()
	{
		MoonChasingController.Instance.OpenHandbookView();
	}

	protected void OpenRewardPopUp()
	{
		if (ActivityBaseData.LimitTimeRewardOn)
		{
			IActivityRewardViewData allRewardData = ActivityBaseData.GetAllRewardData();
			if (allRewardData != null)
			{
				UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, allRewardData);
			}
		}
	}

	private void JumpFunction()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			if (ActivityBaseData.ActivityFlowState == EMoonChasingActivityFlow.Close)
			{
				MoonChasingController.Instance.OpenMemoryEntranceView();
			}
			else if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				if (!ActivityBaseData.IsPreStageQuestFinished())
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingJumpPreQuest)
					{
						FunctionMap = { [2] = () =>
						{
							UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetUnFinishPreGuideQuestId());
						} }
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetUnFinishPreGuideQuestId());
				}
			}
			else
			{
				Nullable activityMoonChasingConfig = ActivityMoonChasingConfig.Instance.GetActivityMoonChasingConfig(ActivityBaseData.Id);
				WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
				TrackMoonActivity value = activityMoonChasingConfig.Value;
				worldMapViewOpenParams.MarkId = value.FocusMarkId;
				worldMapViewOpenParams.MarkType = EMarkType.SmallTeleport;
				WorldMapViewOpenParams data = worldMapViewOpenParams;
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
			}
		});
	}
}
