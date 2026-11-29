using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewLoopTower : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardListItem = 2;

		public const int FunctionArea = 3;

		public const int TowerShopBtn = 4;

		public const int TowerRewardBtn = 5;

		public const int TowerProgressText = 6;

		public const int ShopBtnRedDotItem = 7;

		public const int RewardBtnRedDotItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewLoopTower _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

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
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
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
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewLoopTower activitySubViewLoopTower = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				switch (num)
				{
				default:
				{
					UUIItem item = activitySubViewLoopTower.GetItem(0);
					activitySubViewLoopTower.TitleComponent = new ActivityTitleTypeA();
					val3 = activitySubViewLoopTower.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0233;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0233:
					val2.GetResult();
					val = TowerController.Instance.RefreshTower().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val2.GetResult();
					item2 = activitySubViewLoopTower.GetItem(1);
					activitySubViewLoopTower.DescriptionComponent = new ActivityDescriptionTypeA();
					val3 = activitySubViewLoopTower.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_0125;
					IL_01a9:
					val2.GetResult();
					item3 = activitySubViewLoopTower.GetItem(3);
					activitySubViewLoopTower.FunctionalComponent = new ActivityFunctionalTypeA(activitySubViewLoopTower.ActivityBaseData);
					val3 = activitySubViewLoopTower.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_0233;
					IL_0125:
					val2.GetResult();
					item4 = activitySubViewLoopTower.GetItem(2);
					activitySubViewLoopTower.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val3 = activitySubViewLoopTower.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_01a9;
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private bool NeedTick = true;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickTowerShopBtn));
		num++;
		span2[num] = (5, new Action(OnClickTowerRewardBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRewardReceived, (Action)RefreshRewardBtnRedDot);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRewardReceived, (Action)RefreshRewardBtnRedDot);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnSetData()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		ActivityDescriptionTypeA? descriptionComponent = DescriptionComponent;
		Activity value = ActivityBaseData.LocalConfig.Value;
		descriptionComponent.SetContentByTextId(value.Desc);
		RefreshRewardComponent();
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
		if (StringUtils.IsEmpty(ActivityRemainTimeText))
		{
			ActivityRemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		}
	}

	protected override void OnBeforeShow()
	{
		OnRefreshView();
		RefreshNewSeasonTip();
		EventSystem.Instance.Emit(EEventName.RedDotTowerReward);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!TowerModel.Instance.GetLoopTowerIsClickShop());
		}
	}

	protected override void OnRefreshView()
	{
		TowerModel.Instance.CurrentSelectDifficulties = 3;
		RefreshRewardBtnRedDot();
		RefreshTimerText();
		RefreshFunctionalComponent();
		RefreshStarNumber();
	}

	private void RefreshRewardBtnRedDot()
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(TowerModel.Instance.CanGetRewardByDifficulties(3));
		}
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			RefreshRewardBtnRedDot();
		}
	}

	protected override void OnTimer(float gap)
	{
		if (NeedTick)
		{
			RefreshTimerText();
		}
	}

	private void RefreshTimerText()
	{
		double num = MathUtils.Instance.LongToNumber(TowerModel.Instance.TowerEndTime.GetValueOrDefault());
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (num - serverTime <= 0.0)
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
			NeedTick = false;
		}
		else
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText((long)num, ActivityRemainTimeText);
			TitleComponent.SetTimeTextByText(remainTimeText);
		}
	}

	private void RefreshRewardComponent()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshFunctionalComponent()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectActivity_Button_ahead", (string)null);
		FunctionalComponent.FunctionButton.SetText(localTextNew);
		FunctionalComponent.FunctionButton.SetFunction(JumpFunction);
		int loopTowerIsClickSeason = TowerModel.Instance.GetLoopTowerIsClickSeason();
		FunctionalComponent.SetFunctionRedDotVisible(loopTowerIsClickSeason < TowerModel.Instance.CurrentSeason);
	}

	private void RefreshNewSeasonTip()
	{
		int player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.LoopTowerSeason, -1);
		int currentSeason = TowerModel.Instance.CurrentSeason;
		bool flag = player != currentSeason;
		FunctionalComponent?.SetPanelTipVisible(flag);
		if (flag)
		{
			FunctionalComponent?.SetPanelTipByTextId("CycleTowerNewPeriod");
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.LoopTowerSeason, currentSeason);
		}
	}

	private void RefreshStarNumber()
	{
		TowerModel instance = TowerModel.Instance;
		int difficultyMaxStars = instance.GetDifficultyMaxStars(3);
		int difficultyAllStars = instance.GetDifficultyAllStars(3);
		GetText(6).SetText(difficultyMaxStars + "/" + difficultyAllStars, true);
	}

	private void JumpFunction()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			TowerController.Instance.OpenTowerView();
		});
	}

	private void OnClickTowerShopBtn()
	{
		TowerModel.Instance.SetLoopTowerIsClickShop(click: true);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		PayShopController.Instance.OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType.ActivityShop, 0);
	}

	private void OnClickTowerRewardBtn()
	{
		if ((TowerModel.Instance?.GetDifficultyRewardProgress(3) ?? 0f) == 1f)
		{
			ScrollingTipsController.Instance.ShowTipsById("HaveAllReward");
		}
		UiManager.Instance.OpenView(EUiViewName.TowerRewardView, 3, (bool success, int viewId) =>
		{
			UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
		});
	}
}
