using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewShipTower : ActivitySubViewBase
{
	private enum EChildType
	{
		ItemCommonPanel,
		BtnReward,
		TxtNum,
		ItemRedDot,
		TxtRewardTitle,
		RewardProgressItem1,
		RewardProgressItem2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewShipTower _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewShipTower activitySubViewShipTower = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0186;
					}
					val2 = ShipTowerModel.Instance.CheckInitProto().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				List<UniTask> list = new List<UniTask>();
				activitySubViewShipTower.CommonInfoPanel = new ActivitySubViewGeneralInfo();
				activitySubViewShipTower.CommonInfoPanel.SetData((ActivityShipTowerData)activitySubViewShipTower.ActivityBaseData);
				activitySubViewShipTower.CommonInfoPanel.SetClickFunc(activitySubViewShipTower.ClickCommonInfo);
				AActor owner = ((UActorComponent)activitySubViewShipTower.GetItem(0)).GetOwner();
				list.Add(activitySubViewShipTower.CommonInfoPanel.CreateThenShowByActorAsync(owner));
				activitySubViewShipTower.RewardProgressItem1 = new ActivitySubViewShipTowerRewardProgress();
				list.Add(activitySubViewShipTower.RewardProgressItem1.CreateThenShowByActorAsync(((UActorComponent)activitySubViewShipTower.GetItem(5)).GetOwner()));
				activitySubViewShipTower.RewardProgressItem2 = new ActivitySubViewShipTowerRewardProgress();
				list.Add(activitySubViewShipTower.RewardProgressItem2.CreateThenShowByActorAsync(((UActorComponent)activitySubViewShipTower.GetItem(6)).GetOwner()));
				UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0186;
				IL_0186:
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	private ActivitySubViewShipTowerRewardProgress? RewardProgressItem1;

	private ActivitySubViewShipTowerRewardProgress? RewardProgressItem2;

	private bool IsNeedUpdate;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnReward));
		BtnBindInfo = list2;
	}

	private void OnBtnReward()
	{
		PlaySubViewSequence("HideInfo");
		ShipTowerModel.Instance.OpenViewReward();
	}

	protected override void OnSetData()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CommonInfoPanel?.SetBtnText("LongShanStage_Join");
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnBeforeShow()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.ShipTowerReward, GetItem(3));
	}

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ShipTowerReward, GetItem(3));
	}

	protected override void OnRefreshView()
	{
		UpdateOpenState();
		UpdateRewardProgress();
		bool flag = ((ActivityShipTowerData)ActivityBaseData).HasNewCycle();
		CommonInfoPanel?.SetFunctionRedDotVisible(flag);
		CommonInfoPanel?.SetPanelTipVisible(flag);
	}

	private void SetRewardBtnVisible(bool isVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(isVisible);
	}

	private void UpdateOpenState()
	{
		string rewardProgressText = ShipTowerModel.Instance.GetRewardProgressText();
		string currentStageSeasonName = ShipTowerModel.Instance.GetCurrentStageSeasonName();
		GetText(2).SetText(rewardProgressText, true);
		GetText(4).SetText(currentStageSeasonName, true);
		SetRewardBtnVisible(isVisible: true);
	}

	private void UpdateRewardProgress()
	{
		List<ShipTowerAreaItemData> areaList = ShipTowerModel.Instance.GetAreaList();
		List<ShipTowerAreaItemData> list = new List<ShipTowerAreaItemData>();
		foreach (ShipTowerAreaItemData item in areaList)
		{
			if (item.Id != 0)
			{
				list.Add(item);
			}
		}
		list.Sort((ShipTowerAreaItemData a, ShipTowerAreaItemData b) => a.Index.Value - b.Index.Value);
		RewardProgressItem1.SetData(list[0]);
		RewardProgressItem2.SetData(list[1]);
	}

	private void ClickCommonInfo(ActivityBaseData data)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (ShipTowerModel.Instance.CheckCanOpen(EUiViewName.ShipTowerView, null))
			{
				PlaySubViewSequence("HideView");
				ShipTowerStageData currentStage = ShipTowerModel.Instance.GetCurrentStage();
				ShipTowerViewParams param = new ShipTowerViewParams
				{
					StageId = currentStage.Id
				};
				ShipTowerModel.Instance.OpenViewMain(param);
			}
		});
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.ShipTowerRewardView)
		{
			PlaySubViewSequence("ShowInfo");
			OnRefreshView();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
		}
	}

	private void OnRefreshCommonActivityRedDot(int i)
	{
		bool flag = ((ActivityShipTowerData)ActivityBaseData).HasNewCycle();
		CommonInfoPanel?.SetFunctionRedDotVisible(flag);
		CommonInfoPanel?.SetPanelTipVisible(flag);
	}

	protected override void OnTimer(float gap)
	{
		if (!IsNeedUpdate && ShipTowerModel.Instance.IsOpen() && ShipTowerModel.Instance.TimeIsOver() && ShipTowerModel.Instance.CheckIsNeedShowConfirmSeasonUpdate(OnConfirmSeasonUpdate))
		{
			IsNeedUpdate = true;
		}
	}

	private void OnConfirmSeasonUpdate()
	{
		UiManager.Instance.ResetToBattleView();
	}
}
