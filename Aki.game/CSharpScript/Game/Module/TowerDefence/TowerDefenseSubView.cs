using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int DescItem = 1;

		public const int RewardItem = 2;

		public const int FunctionalAreaItem = 3;

		public const int BgAttachItem = 4;

		public const int RewardButtonItem = 5;

		public const int TipsItem = 6;

		public const int TipsText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBgResource_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseSubView _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseSubView towerDefenseSubView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_LordGymBg01");
					val = towerDefenseSubView.LoadPrefabAsync(resourcePath, towerDefenseSubView.GetItem(4)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadBgResource_003Ed__8>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseSubView towerDefenseSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = towerDefenseSubView.GetItem(0);
					towerDefenseSubView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = towerDefenseSubView.GetItem(1);
					towerDefenseSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = towerDefenseSubView.GetItem(2);
					towerDefenseSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = towerDefenseSubView.GetItem(3);
					towerDefenseSubView.FunctionalComponent = new ActivityFunctionalTypeA(towerDefenseSubView.ActivityBaseData);
					UUIItem item5 = towerDefenseSubView.GetItem(5);
					towerDefenseSubView.RewardButtonItem = new ActivityButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						towerDefenseSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						towerDefenseSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						towerDefenseSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						towerDefenseSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner()),
						towerDefenseSubView.RewardButtonItem.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner()),
						towerDefenseSubView.LoadBgResource()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				towerDefenseSubView.FunctionalComponent.FunctionButton.SetFunction(towerDefenseSubView.HandleOnClickConfirm);
				towerDefenseSubView.RewardButtonItem.SetFunction(TowerDefenseController.Instance.HandleOnClickReward);
				LguiUtil.Instance.SetLocalTextNew(towerDefenseSubView.GetText(7), "TowerDefence_TestCharacter");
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

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private ActivityButtonItem? RewardButtonItem;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityTitleTypeA? TitleComponent;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, RefreshRewardRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, RefreshRewardRedDot);
	}

	[AsyncStateMachine(typeof(_003CLoadBgResource_003Ed__8))]
	private UniTask LoadBgResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBgResource_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBgResource_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			RefreshDesc();
			RefreshTitle();
			RefreshTimerText();
			RefreshReward();
			RefreshFunctionalComponent();
			TryShowNewUnlockTips();
			RefreshRewardRedDot();
			RefreshButtonRedDot();
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
		RefreshFunctionalComponent();
	}

	private void TryShowNewUnlockTips()
	{
		if (TowerDefenseController.Instance.GetIsFirstOpen())
		{
			DifficultUnlockTipsData difficultUnlockTipsData = new DifficultUnlockTipsData();
			difficultUnlockTipsData.Text = "BossRushUnlockTips";
			UiManager.Instance.OpenView(EUiViewName.DifficultUnlockTipView, difficultUnlockTipsData);
		}
	}

	private void RefreshTitle()
	{
		string activitySubViewTitle = TowerDefenseController.Instance.GetActivitySubViewTitle();
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(activitySubViewTitle);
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

	private void RefreshDesc()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Activity activityCfg = TowerDefenseController.Instance.GetActivityCfg();
		string descTheme = activityCfg.DescTheme;
		string desc = activityCfg.Desc;
		bool flag = !StringUtils.IsEmpty(descTheme);
		DescriptionComponent.SetContentVisible(flag);
		if (flag)
		{
			DescriptionComponent.SetContentByTextId(descTheme);
		}
		DescriptionComponent.SetContentByTextId(desc);
	}

	private void RefreshReward()
	{
		List<TItem> activityPreviewReward = TowerDefenseController.Instance.GetActivityPreviewReward();
		RewardListComponent.SetTitleByTextId("FragmentMemoryCollectReward");
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(activityPreviewReward);
	}

	private void RefreshFunctionalComponent()
	{
		if (!TowerDefenseController.Instance.CheckActivityUnlockByMulti())
		{
			FunctionalComponent.SetPanelConditionVisible(bVisible: true);
			FunctionalComponent.SetLockTextByTextId("TowerDefence_Cantplay");
			RewardButtonItem.SetUiActive(visibility: false);
			FunctionalComponent.FunctionButton.SetUiActive(visibility: false);
			return;
		}
		bool flag = TowerDefenseController.Instance.CheckActivityUnlockByCondition();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		FunctionalComponent.FunctionButton.SetUiActive(flag);
		if (flag)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("BossRushEnterText", (string)null);
			FunctionalComponent.FunctionButton.SetText(localTextNew);
		}
		else
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		(int, int) previewRewardCount = TowerDefenseModel.Instance.GetPreviewRewardCount();
		RewardButtonItem.SetText(previewRewardCount.Item1 + "/" + previewRewardCount.Item2);
		RewardButtonItem.SetUiActive(flag);
	}

	private void HandleOnClickConfirm()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			TowerDefenseModel.Instance.IsEnterInActivityClicked = true;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				Nullable towerDefenseConfigByActivityId = InstanceDungeonConfig.Instance.GetTowerDefenseConfigByActivityId(ActivityBaseData.Id);
				TowerDefenseConfig value = towerDefenseConfigByActivityId.Value;
				if (value.EntranceId != 0)
				{
					InstanceDungeonEntranceController instance = InstanceDungeonEntranceController.Instance;
					value = towerDefenseConfigByActivityId.Value;
					instance.EnterEntrance(value.EntranceId);
				}
				else
				{
					WorldMapViewOpenParams data = new WorldMapViewOpenParams
					{
						MarkId = TowerDefenseController.Instance.GetMarkIdByActivityId(ActivityBaseData.Id),
						MarkType = EMarkType.None,
						OpenFogId = 0
					};
					WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
				}
			}
		});
	}

	private void RefreshRewardRedDot(IActivityRewardViewData activityRewardViewData = null)
	{
		RewardButtonItem.SetRedDotVisible(TowerDefenseController.Instance.CheckHasReward());
	}

	private void RefreshButtonRedDot()
	{
		FunctionalComponent.SetFunctionRedDotVisible(TowerDefenseController.Instance.CheckHasNewStage());
	}
}
