using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameBetSettlementView : UiViewBase
{
	private enum EComponents
	{
		PlayerCurrencyRoot,
		OpponentCurrencyRoot,
		ConfirmButtonRoot,
		ContinueButtonRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBetSettlementView _003C_003E4__this;

		public DiceGameSettlementDestination destination;

		private DiceGameMatchSettleNotify _003Csettlement_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBetSettlementView diceGameBetSettlementView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				}
				if (!diceGameBetSettlementView.Leaving && diceGameBetSettlementView.PresentationFinished)
				{
					diceGameBetSettlementView.Leaving = true;
					diceGameBetSettlementView.ConfirmButton.SetEnableClick(state: false);
					diceGameBetSettlementView.ContinueButton.SetEnableClick(state: false);
					_003Csettlement_003E5__2 = diceGameBetSettlementView.Settlement;
					val = DiceGameMatchController.Instance.LeaveSettlementAsync(destination).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00b5;
				}
				goto end_IL_000e;
				IL_00b5:
				if (!val.GetResult() && !diceGameBetSettlementView.IsDestroyOrDestroying && diceGameBetSettlementView.Settlement == _003Csettlement_003E5__2)
				{
					diceGameBetSettlementView.Leaving = false;
					diceGameBetSettlementView.ConfirmButton.SetEnableClick(state: true);
					diceGameBetSettlementView.ContinueButton.SetEnableClick(state: true);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBetSettlementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBetSettlementView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals17.SelfInfo = new DiceGameBetInfoPanel();
					CS_0024_003C_003E8__locals17.NpcInfo = new DiceGameBetInfoPanel();
					CS_0024_003C_003E8__locals17.ConfirmButton = new ButtonItem();
					CS_0024_003C_003E8__locals17.ContinueButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						CS_0024_003C_003E8__locals17.SelfInfo.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals17.NpcInfo.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals17.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals17.ContinueButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				if (!CS_0024_003C_003E8__locals17.IsDestroyOrDestroying)
				{
					CS_0024_003C_003E8__locals17.ConfirmButton.SetFunction((int _) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(CS_0024_003C_003E8__locals17.LeaveAsync(DiceGameSettlementDestination.World));
					});
					CS_0024_003C_003E8__locals17.ContinueButton.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals17.OnClickContinue();
					});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPresentationAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBetSettlementView _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBetSettlementView diceGameBetSettlementView = _003C_003E4__this;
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
						goto IL_0152;
					}
					DiceGameMatchSettleNotify settlement = diceGameBetSettlementView.Settlement;
					if (settlement == null)
					{
						goto IL_00b3;
					}
					string sequenceName = (settlement.SelfWin ? "WinL" : "WinR");
					val2 = diceGameBetSettlementView.UiViewSequence.PlaySequenceAsync(sequenceName, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPresentationAsync_003Ed__19>(ref val, ref this);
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
				goto IL_00b3;
				IL_00b3:
				if (generation == diceGameBetSettlementView.PresentationGeneration && !diceGameBetSettlementView.IsDestroyOrDestroying)
				{
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						diceGameBetSettlementView.SelfInfo.PlayAmountAsync(),
						diceGameBetSettlementView.NpcInfo.PlayAmountAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPresentationAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0152;
				}
				goto end_IL_000e;
				IL_0152:
				val.GetResult();
				if (generation == diceGameBetSettlementView.PresentationGeneration && !diceGameBetSettlementView.IsDestroyOrDestroying)
				{
					diceGameBetSettlementView.PresentationFinished = true;
					diceGameBetSettlementView.ConfirmButton.SetEnableClick(state: true);
					diceGameBetSettlementView.RefreshContinue();
				}
				end_IL_000e:;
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

	private const string WinLeftSequence = "WinL";

	private const string WinRightSequence = "WinR";

	private DiceGameMatchSettleNotify? Settlement;

	private DiceGameBetInfoPanel? SelfInfo;

	private DiceGameBetInfoPanel? NpcInfo;

	private ButtonItem? ConfirmButton;

	private ButtonItem? ContinueButton;

	private DiceGameSettlementDestination ContinueDestination;

	private bool Leaving;

	private bool PresentationFinished;

	private int PresentationGeneration;

	public DiceGameBetSettlementView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		object? openParam = OpenParam;
		Settlement = (DiceGameMatchSettleNotify?)((openParam is DiceGameMatchSettleNotify) ? openParam : null);
		Leaving = false;
		PresentationFinished = false;
		ConfirmButton.SetEnableClick(state: false);
		ContinueButton.SetEnableClick(state: false);
		DiceGameMatchSettleNotify settlement = Settlement;
		if (settlement != null)
		{
			DiceGameEntryContext current = DiceGameEntryState.Current;
			long num = settlement.CurrencyDelta;
			long num2 = ((current != null && current.CostItemId > 0) ? InventoryModel.Instance.GetItemCountByConfigId(current.CostItemId) : 0);
			long beforeAmount = current?.RewardPool ?? 0;
			SelfInfo.Refresh(self: true, num2 - num, num, settlement.SelfWin);
			NpcInfo.Refresh(self: false, beforeAmount, -num, !settlement.SelfWin);
			RefreshContinue();
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RefreshContinue();
		UniTaskExtensions.Forget(PlayPresentationAsync(++PresentationGeneration));
	}

	protected override void OnBeforeHide()
	{
		Settlement = null;
		if (LastHide)
		{
			OpenParam = null;
		}
		PresentationGeneration++;
	}

	protected override void OnBeforeDestroy()
	{
		Settlement = null;
		OpenParam = null;
		PresentationGeneration++;
	}

	[AsyncStateMachine(typeof(_003CPlayPresentationAsync_003Ed__19))]
	private UniTask PlayPresentationAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPresentationAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPresentationAsync_003Ed__19>(ref obj);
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

	private void OnActivityChanged(int activityId)
	{
		DiceGameEntryContext? current = DiceGameEntryState.Current;
		if (current != null && current.ActivityId == activityId && !IsDestroyOrDestroying)
		{
			RefreshContinue();
		}
	}

	private void RefreshContinue()
	{
		long remainingNpcCurrency = DiceGameMatchController.Instance.GetRemainingNpcCurrency();
		DiceGameMatchSettleNotify? settlement = Settlement;
		if (settlement == null || !settlement.SelfWin || remainingNpcCurrency > 0)
		{
			ContinueDestination = DiceGameSettlementDestination.Retry;
		}
		else
		{
			ContinueDestination = DiceGameSettlementDestination.NextOpponent;
		}
		DiceGameMatchSettleNotify? settlement2 = Settlement;
		string textId;
		if (settlement2 == null || !settlement2.SelfWin)
		{
			textId = "PrefabTextItem_946359621_Text";
		}
		else
		{
			textId = ((ContinueDestination != DiceGameSettlementDestination.Retry) ? "PrefabTextItem_119942052_Text" : "PrefabTextItem_609355307_Text");
		}
		ContinueButton.SetLocalTextNew(textId);
		DiceGameEntryContext current = DiceGameEntryState.Current;
		bool flag = false;
		if (current != null)
		{
			flag = ContinueDestination == DiceGameSettlementDestination.Retry || DiceGameEntryController.FindNextNpcId(current) > 0;
		}
		float alpha = ((!flag) ? 0f : 1f);
		ContinueButton.GetRootItem().SetAlpha(alpha);
		ContinueButton.SetActive(flag);
		ContinueButton.SetEnableClick(flag && PresentationFinished && !Leaving);
	}

	private void OnClickContinue()
	{
		if (!Leaving && PresentationFinished)
		{
			if (ContinueDestination == DiceGameSettlementDestination.Retry)
			{
				DiceGameEntryController.OpenRetryPrepare(DiceGameEntryState.Current);
			}
			else
			{
				DiceGameEntryController.OpenNextOpponent(DiceGameEntryState.Current);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLeaveAsync_003Ed__25))]
	private UniTask LeaveAsync(DiceGameSettlementDestination destination)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.destination = destination;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
