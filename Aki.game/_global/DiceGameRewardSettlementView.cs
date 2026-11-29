using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameRewardSettlementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		RewardsLayout,
		RewardTemplate,
		ConfirmButtonRoot,
		NextOpponentButtonRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameRewardSettlementView _003C_003E4__this;

		public DiceGameSettlementDestination destination;

		private DiceGameMatchSettleNotify _003Csettlement_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRewardSettlementView diceGameRewardSettlementView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (!diceGameRewardSettlementView.Leaving)
				{
					diceGameRewardSettlementView.Leaving = true;
					diceGameRewardSettlementView.ConfirmButton.SetEnableClick(state: false);
					diceGameRewardSettlementView.NextButton.SetEnableClick(state: false);
					_003Csettlement_003E5__2 = diceGameRewardSettlementView.Settlement;
					val = DiceGameMatchController.Instance.LeaveSettlementAsync(destination).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				goto end_IL_000e;
				IL_00aa:
				if (!val.GetResult() && !diceGameRewardSettlementView.IsDestroyOrDestroying && diceGameRewardSettlementView.Settlement == _003Csettlement_003E5__2)
				{
					diceGameRewardSettlementView.Leaving = false;
					diceGameRewardSettlementView.ConfirmButton.SetEnableClick(state: true);
					diceGameRewardSettlementView.NextButton.SetEnableClick(state: true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csettlement_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csettlement_003E5__2 = null;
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

		public DiceGameRewardSettlementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			DiceGameRewardSettlementView CS_0024_003C_003E8__locals15 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals15.ConfirmButton = new ButtonItem();
					CS_0024_003C_003E8__locals15.NextButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals15.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals15.NextButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(3)).GetOwner())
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
				if (!CS_0024_003C_003E8__locals15.IsDestroyOrDestroying)
				{
					CS_0024_003C_003E8__locals15.ConfirmButton.SetFunction((int _) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(CS_0024_003C_003E8__locals15.LeaveAsync(DiceGameSettlementDestination.World));
					});
					CS_0024_003C_003E8__locals15.NextButton.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals15.OpenNextOpponent();
					});
					CS_0024_003C_003E8__locals15.RewardLayout = new GenericLayout<DiceGameSettlementSmallRewardGrid, RewardItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals15.GetHorizontalLayout(0), () => new DiceGameSettlementSmallRewardGrid(() => CS_0024_003C_003E8__locals15.PreviewRewards), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(1)).GetOwner());
				}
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

	private DiceGameMatchSettleNotify? Settlement;

	private IReadOnlyList<RewardItemData> PreviewRewards = Array.Empty<RewardItemData>();

	private GenericLayout<DiceGameSettlementSmallRewardGrid, RewardItemData>? RewardLayout;

	private ButtonItem? ConfirmButton;

	private ButtonItem? NextButton;

	private bool Leaving;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnActivityChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnActivityChanged;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		object? openParam = OpenParam;
		Settlement = (DiceGameMatchSettleNotify?)((openParam is DiceGameMatchSettleNotify) ? openParam : null);
		PreviewRewards = Array.Empty<RewardItemData>();
		if (Settlement != null)
		{
			PreviewRewards = BuildPreviewRewards(Settlement);
		}
		Leaving = false;
		ConfirmButton.SetEnableClick(state: true);
		Refresh();
	}

	protected override void OnAfterShow()
	{
		Refresh();
	}

	protected override void OnBeforeHide()
	{
		Settlement = null;
		if (LastHide)
		{
			OpenParam = null;
		}
		PreviewRewards = Array.Empty<RewardItemData>();
	}

	protected override void OnBeforeDestroy()
	{
		Settlement = null;
		OpenParam = null;
		PreviewRewards = Array.Empty<RewardItemData>();
	}

	private void OnActivityChanged(int activityId)
	{
		DiceGameEntryContext? current = DiceGameEntryState.Current;
		if (current != null && current.ActivityId == activityId && !IsDestroyOrDestroying)
		{
			Refresh();
		}
	}

	private IReadOnlyList<RewardItemData> BuildPreviewRewards(DiceGameMatchSettleNotify notify)
	{
		return DiceGameUtil.GetDropPreviewRewards(GetPreviewDropIds(notify));
	}

	private IReadOnlyList<int> GetPreviewDropIds(DiceGameMatchSettleNotify notify)
	{
		List<int> list = new List<int>(notify.ShowDropIdList.Count);
		foreach (int showDropId in notify.ShowDropIdList)
		{
			if (showDropId > 0)
			{
				list.Add(showDropId);
			}
		}
		return list;
	}

	private void Refresh()
	{
		DiceGameEntryContext current = DiceGameEntryState.Current;
		bool flag = false;
		if (current != null)
		{
			flag = DiceGameEntryController.FindNextNpcId(current) > 0;
		}
		NextButton.SetActive(flag);
		NextButton.SetEnableClick(flag && !Leaving);
		RewardLayout.RefreshByData(PreviewRewards);
	}

	private void OpenNextOpponent()
	{
		if (!Leaving)
		{
			DiceGameEntryController.OpenNextOpponent(DiceGameEntryState.Current);
		}
	}

	[AsyncStateMachine(typeof(_003CLeaveAsync_003Ed__21))]
	private UniTask LeaveAsync(DiceGameSettlementDestination destination)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.destination = destination;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
