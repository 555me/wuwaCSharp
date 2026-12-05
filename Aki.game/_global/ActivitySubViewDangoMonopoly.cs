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

public class ActivitySubViewDangoMonopoly : ActivitySubViewBase
{
	private enum EChildType
	{
		ItemCommonPanel,
		BtnDice,
		ItemDiceRedDot,
		TxtCurrentRound,
		TxtTotalRound,
		ItemRoundRoot,
		ItemDiceRoot,
		TxtDiceBtnTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewDangoMonopoly _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewDangoMonopoly activitySubViewDangoMonopoly = _003C_003E4__this;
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
						goto IL_0114;
					}
					val2 = ((UiPanelBase)activitySubViewDangoMonopoly).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				activitySubViewDangoMonopoly.CommonInfoPanel = new ActivitySubViewGeneralInfo();
				activitySubViewDangoMonopoly.CommonInfoPanel.SetData(activitySubViewDangoMonopoly.ActivityBaseData);
				activitySubViewDangoMonopoly.CommonInfoPanel.SetClickFunc(activitySubViewDangoMonopoly.ClickCommonInfo);
				AActor owner = ((UActorComponent)activitySubViewDangoMonopoly.GetItem(0)).GetOwner();
				val2 = activitySubViewDangoMonopoly.CommonInfoPanel.CreateThenShowByActorAsync(owner);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0114;
				IL_0114:
				val.GetResult();
				activitySubViewDangoMonopoly.CommonInfoPanel.SetBtnText("DangoMonopoly_title_11");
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

	protected new ActivityDangoMonopolyData ActivityBaseData => (ActivityDangoMonopolyData)base.ActivityBaseData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnBtnDice)) };
	}

	private void OnBtnDice()
	{
		ActivityBaseData.OpenViewDiceTask();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	protected override void OnAddEventListener()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.DangoMonopolyTask, GetItem(2), UpdateRedDotActivity);
	}

	protected override void OnRemoveEventListener()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.DangoMonopolyTask);
	}

	protected override void OnRefreshView()
	{
		bool flag = ActivityBaseData.IsUnLock();
		bool diceShowState = GetDiceShowState();
		int[] p = ((!diceShowState) ? new int[0] : new int[1] { ActivityBaseData.DiceItemId });
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(diceShowState);
		EventSystem.Instance.Emit(EEventName.SetActivityViewCurrency, (IReadOnlyList<int>)p);
		if (flag)
		{
			int currentBoardPosition = ActivityBaseData.GetCurrentBoardPosition();
			int totalRoundNum = ActivityBaseData.GetTotalRoundNum();
			GetText(3).SetText(currentBoardPosition.ToString(), true);
			GetText(4).SetText($"/{totalRoundNum}", true);
		}
		UpdateRedDotActivity(_1: false, 0);
		UpdateRoundRewardInfo();
		UpdateBoardLockRemainTime();
	}

	private void ClickCommonInfo(ActivityBaseData _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivityBaseData.RequestEnterDangoMonopoly();
		});
	}

	private void UpdateRedDotActivity(bool _1, int _2)
	{
		bool exDataRedPointShowState = ActivityBaseData.GetExDataRedPointShowState();
		CommonInfoPanel?.SetFunctionRedDotVisible(exDataRedPointShowState);
	}

	public bool GetDiceShowState()
	{
		if (!ActivityBaseData.IsUnLock())
		{
			return false;
		}
		if (ActivityBaseData.IsFinishAllRound())
		{
			return false;
		}
		return true;
	}

	public void UpdateRoundRewardInfo()
	{
		if (ActivityBaseData.IsAllGetRoundReward())
		{
			ActivityFunctionalTypeA? activityFunctionalTypeA = CommonInfoPanel?.GetFunctional();
			activityFunctionalTypeA?.SetActivatePanelConditionVisible(bVisible: true);
			activityFunctionalTypeA?.SetActivateTextByTextId("DangoMonopoly_title_21");
		}
	}

	public void UpdateBoardLockRemainTime()
	{
		if (ActivityBaseData.IsRunningBoardLock())
		{
			ActivityFunctionalTypeA? activityFunctionalTypeA = CommonInfoPanel?.GetFunctional();
			activityFunctionalTypeA?.SetPanelConditionVisible(bVisible: true);
			activityFunctionalTypeA?.SetLockTextByText(ActivityBaseData.GetBoardRemainTimeStr());
		}
	}

	protected override void OnTimer(float _)
	{
		UpdateBoardLockRemainTime();
	}
}
