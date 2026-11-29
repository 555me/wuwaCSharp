using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BattlePassRewardView : UiTabViewBase
{
	private enum EReportOperation
	{
		BuyLevelBtn,
		BuyPassBtn
	}

	private enum EComponents
	{
		BattlePassBackground,
		BtnPay,
		ImgUnlock,
		RewardLoopScroll,
		StateRewardItem,
		RewardItem,
		BtnWeapon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassRewardView battlePassRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battlePassRewardView.StageRewardView = new BattlePassRewardGridItem();
					battlePassRewardView.BackgroundPanel = new BattlePassBackgroundPanel();
					BattlePassBackgroundPanelParam parameters = new BattlePassBackgroundPanelParam(isRewardPanel: true, (WeaponSkeletalObserverHandles)battlePassRewardView.ExtraParams);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						battlePassRewardView.StageRewardView.OnlyCreateByActorAsync(((UActorComponent)battlePassRewardView.GetItem(4)).GetOwner()),
						battlePassRewardView.BackgroundPanel.OnlyCreateByActorAsync(((UActorComponent)battlePassRewardView.GetItem(0)).GetOwner(), parameters)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				battlePassRewardView.AddChild(battlePassRewardView.StageRewardView);
				battlePassRewardView.AddChild(battlePassRewardView.BackgroundPanel);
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

	private bool NeedLateUpdate;

	private bool StartAnime;

	private BattlePassBackgroundPanel? BackgroundPanel;

	private BattlePassRewardGridItem? StageRewardView;

	private LoopScrollView<BattlePassRewardGridItem, BattlePassRewardData>? LoopScrollView;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickPayBtn));
		num++;
		span2[num] = (6, new Action(OnClickWeapon));
		BtnBindInfo = list2;
	}

	private void OnClickPayBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BattlePassPayView, ExtraParams);
		BattlePassModel.Instance.PayButtonRedDotState = false;
		OnBattlePassOperationLogEvent onBattlePassOperationLogEvent = new OnBattlePassOperationLogEvent();
		onBattlePassOperationLogEvent.i_operation_type = 1;
		LogReportController.Instance.LogReport(onBattlePassOperationLogEvent);
	}

	private void OnClickWeapon()
	{
		WeaponPreviewViewParam param = new WeaponPreviewViewParam
		{
			WeaponDataList = BattlePassModel.Instance.GetWeaponDataList().ToArray(),
			SelectedIndex = 0,
			WeaponObservers = (WeaponSkeletalObserverHandles)ExtraParams
		};
		UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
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
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		StartAnime = true;
		GetItem(2).SetUIActive((int)BattlePassModel.Instance.PayType == 0);
		LoopScrollView = new LoopScrollView<BattlePassRewardGridItem, BattlePassRewardData>(GetLoopScrollViewComponent(3), (AUIBaseActor)((UActorComponent)GetItem(5)).GetOwner(), CreateLoopItem);
		LoopScrollView.BindOnScrollValueChanged(RefreshStageReward);
		LoopScrollView.BindLateUpdate(RewardScrollToShowLevel);
	}

	protected override void OnBeforeShow()
	{
		RefreshScrollView();
	}

	protected override void OnAfterShow()
	{
		UiViewSequence?.PlaySequence(StartAnime ? "Start" : "Switch");
		StartAnime = false;
	}

	private BattlePassRewardGridItem CreateLoopItem()
	{
		return new BattlePassRewardGridItem();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int?>(EEventName.GetBattlePassRewardEvent, OnGetRewardUpdateView);
		EventSystem.Instance.Add(EEventName.ReceiveBattlePassDataEvent, (Action)RefreshScrollView);
		EventSystem.Instance.Add(EEventName.BattlePassFirstUnlockAnime, (Action)OnBattlePassFirstUnlockAnime);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GetBattlePassRewardEvent, (Delegate)new Action<int?>(OnGetRewardUpdateView));
		EventSystem.Instance.Remove(EEventName.ReceiveBattlePassDataEvent, (Action)RefreshScrollView);
		EventSystem.Instance.Remove(EEventName.BattlePassFirstUnlockAnime, (Action)OnBattlePassFirstUnlockAnime);
	}

	private void OnBattlePassFirstUnlockAnime()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		GetItem(2).SetUIActive((int)BattlePassModel.Instance.PayType == 0);
	}

	private void RewardScrollToShowLevel(float _)
	{
		if (NeedLateUpdate)
		{
			NeedLateUpdate = false;
			int currentShowLevel = BattlePassModel.Instance.GetCurrentShowLevel();
			LoopScrollView.ScrollToGridIndex(currentShowLevel - 1);
		}
	}

	private void OnGetRewardUpdateView(int? gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!gridIndex.HasValue)
		{
			LoopScrollView.RefreshAllGridProxies();
		}
		else
		{
			LoopScrollView.RefreshGridProxy(gridIndex.Value);
		}
		RefreshStageReward(default);
		RefreshStageRewardState();
	}

	private void RefreshScrollView()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		NeedLateUpdate = true;
		LoopScrollView.RefreshByData(BattlePassModel.Instance.RewardDataList);
		RefreshStageReward(default);
		RefreshStageRewardState();
	}

	private void RefreshStageReward(FVector2D _)
	{
		int endGridIndex = LoopScrollView.EndGridIndex;
		BattlePassRewardData battlePassRewardData = LoopScrollView.TryGetCachedData(endGridIndex);
		if (battlePassRewardData != null)
		{
			int currentLevel = battlePassRewardData.Level.Value - 1;
			int nextStageLevel = BattlePassModel.Instance.GetNextStageLevel(currentLevel);
			if (nextStageLevel != 0 && StageRewardView.GetGirdLevel() != nextStageLevel)
			{
				StageRewardView.Refresh(BattlePassModel.Instance.GetRewardData(nextStageLevel), false, 0);
			}
		}
	}

	private void RefreshStageRewardState()
	{
		int girdLevel = StageRewardView.GetGirdLevel();
		if (girdLevel > 0)
		{
			StageRewardView.Refresh(BattlePassModel.Instance.GetRewardData(girdLevel), false, 0);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (LoopScrollView != null)
		{
			LoopScrollView.ClearGridProxies();
			LoopScrollView = null;
		}
	}
}
