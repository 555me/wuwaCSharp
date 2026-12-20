using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameRollAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameRollAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRollAction diceGameRollAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					DiceGameMatchRollAction roll = diceGameRollAction.Action.Roll;
					List<int> ids = diceGameRollAction.Model.CollectOnTableDiceIncIds();
					diceGameRollAction.Model.Fsm.BeginDiceRoll();
					diceGameRollAction.GetBattleView()?.SetScoreCollapsed(diceGameRollAction.IsSelfTurn(), collapsed: true);
					diceGameRollAction.Model.SetThrowResults((IEnumerable<DiceGameDiceThrowResult>)roll.DiceThrowResult);
					DiceGameBattlePopups.RefreshRulesPopup();
					diceGameRollAction.Board?.ClearOnSideActionLoops(ids);
					if (diceGameRollAction.Board == null || !diceGameRollAction.Board.IsNativeAvailable())
					{
						goto IL_0192;
					}
					List<DiceGameDiceFaceTarget> list = new List<DiceGameDiceFaceTarget>(roll.DiceThrowResult.Count);
					IEnumerator<DiceGameDiceThrowResult> enumerator = roll.DiceThrowResult.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DiceGameDiceThrowResult current = enumerator.Current;
							list.Add(new DiceGameDiceFaceTarget(current.DiceUnitIncId, current.FaceIndex));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val = diceGameRollAction.Board.PlayThrowAsync(list, diceGameRollAction.IsSelfTurn(), cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val2, ref this);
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
				diceGameRollAction.Board.SyncSortPoints(diceGameRollAction.Model);
				goto IL_0192;
				IL_0192:
				if (!diceGameRollAction.IsCurrent())
				{
					throw new OperationCanceledException();
				}
				diceGameRollAction.Model.Fsm.CompleteDiceRoll();
				DiceGameBattleMainView? battleView = diceGameRollAction.GetBattleView();
				battleView?.RefreshScores();
				battleView?.RefreshDicePresentation();
				DiceGameBattlePopups.RefreshRulesPopup();
				if (diceGameRollAction.IsSelfTurn())
				{
					EventSystem.Instance.Emit(EEventName.OnDiceGameRollSettled, diceGameRollAction.Model.LocalRoundNumber, diceGameRollAction.Model.IncrementGuideRollNumber());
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

	internal DiceGameRollAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__1))]
	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
