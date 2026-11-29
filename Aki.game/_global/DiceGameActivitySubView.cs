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

public class DiceGameActivitySubView : ActivitySubViewBase
{
	private enum EComponents
	{
		RewardButton,
		CommonInfo,
		RankPanel,
		RankText,
		RankRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActivitySubView diceGameActivitySubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					diceGameActivitySubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					diceGameActivitySubView.CommonInfoPanel.SetData(diceGameActivitySubView.ActivityBaseData);
					diceGameActivitySubView.CommonInfoPanel.SetClickFunc(diceGameActivitySubView.OnGoClicked);
					val2 = diceGameActivitySubView.CommonInfoPanel.OnlyCreateByActorAsync(((UActorComponent)diceGameActivitySubView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00bd;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0145:
					val.GetResult();
					diceGameActivitySubView.AddChild(diceGameActivitySubView.RankPanel);
					diceGameActivitySubView.RewardPanel = new DiceGameRewardEntryPanel();
					val2 = diceGameActivitySubView.RewardPanel.OnlyCreateByActorAsync(((UActorComponent)diceGameActivitySubView.GetButton(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_00bd:
					val.GetResult();
					diceGameActivitySubView.AddChild(diceGameActivitySubView.CommonInfoPanel);
					diceGameActivitySubView.RankPanel = new DiceGameEntryRankPanel();
					val2 = diceGameActivitySubView.RankPanel.OnlyCreateByActorAsync(((UActorComponent)diceGameActivitySubView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0145;
				}
				val.GetResult();
				diceGameActivitySubView.AddChild(diceGameActivitySubView.RewardPanel);
				diceGameActivitySubView.RewardPanel.SetData(diceGameActivitySubView.GetActivityId(), diceGameActivitySubView.OpenReward);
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

	private DiceGameActivityData? DiceActivityData;

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private DiceGameEntryRankPanel? RankPanel;

	private DiceGameRewardEntryPanel? RewardPanel;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		DiceActivityData = ActivityBaseData as DiceGameActivityData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		RewardPanel?.SetData(GetActivityId(), OpenReward);
		CommonInfoPanel?.OnRefreshView();
		CommonInfoPanel?.SetBtnText("CollectActivity_Button_ahead");
		bool flag = DiceActivityData?.GetActivityOpenStatus() == EActivityOpenStatus.Unlocked;
		RefreshRewardRedDot();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		DiceGameViewData diceGameViewData = DiceActivityData?.GetViewData();
		if (flag && diceGameViewData != null)
		{
			int activityId = GetActivityId();
			int playerRankLevel = DiceGameConfig.Instance.GetPlayerRankLevel(activityId, diceGameViewData.RankInfo?.RankLevel ?? 0);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "UiItem_ActivityDice_100214", new _003C_003Ez__ReadOnlySingleElementList<object>(playerRankLevel));
			RankPanel?.Refresh(activityId, playerRankLevel, useSmallIcon: false, showStars: true, showRankEffect: true);
		}
	}

	private void OnGoClicked(ActivityBaseData? _)
	{
		if (DiceActivityData != null)
		{
			int activityId = GetActivityId();
			ActivityController.Instance.JumpAndLog(DiceActivityData, EUiViewName.DiceGameMainView, activityId);
		}
	}

	private void OpenReward()
	{
		if (DiceActivityData != null)
		{
			int activityId = GetActivityId();
			UiManager.Instance.OpenView(EUiViewName.DiceGameRewardView, activityId);
		}
	}

	private int GetActivityId()
	{
		return DiceActivityData?.Id ?? 0;
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnViewDataChanged;
		EventSystem.Instance.Add<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnViewDataChanged;
		EventSystem.Instance.Remove<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (activityId == GetActivityId())
		{
			RefreshRewardRedDot();
		}
	}

	private void RefreshRewardRedDot()
	{
		RewardPanel?.SetRedDotVisible(DiceGameModel.Instance.HasClaimableReward(GetActivityId()));
		CommonInfoPanel?.SetFunctionRedDotVisible(DiceActivityData?.GetExDataRedPointShowState() ?? false);
	}

	private void OnViewDataChanged(int activityId)
	{
		int activityId2 = GetActivityId();
		if (activityId == activityId2)
		{
			OnRefreshView();
		}
	}
}
