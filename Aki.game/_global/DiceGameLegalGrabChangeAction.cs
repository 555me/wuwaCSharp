using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameLegalGrabChangeAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameLegalGrabChangeAction _003C_003E4__this;

		private DiceGameBattleMainView _003CbattleMainView_003E5__2;

		private DiceGameEntityViewComponent _003CproducerView_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameLegalGrabChangeAction diceGameLegalGrabChangeAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025a;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02e2;
				}
				cancellationToken.ThrowIfCancellationRequested();
				DiceGameMatchLegalGrabChangeAction legalGrabChange = diceGameLegalGrabChangeAction.Action.LegalGrabChange;
				DiceGamePlayerDataComponent diceGamePlayerDataComponent = ((diceGameLegalGrabChangeAction.Action.OwnerUnitIncId > 0) ? (diceGameLegalGrabChangeAction.Model.GetPlayer(diceGameLegalGrabChangeAction.Action.OwnerUnitIncId) ?? diceGameLegalGrabChangeAction.GetProducerPlayer()) : diceGameLegalGrabChangeAction.GetProducerPlayer());
				if (diceGamePlayerDataComponent == null)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LegalGrabChange] owner missing MatchId={diceGameLegalGrabChangeAction.Model.MatchId} Owner={diceGameLegalGrabChangeAction.Action.OwnerUnitIncId} Producer={diceGameLegalGrabChangeAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (!diceGamePlayerDataComponent.IsNpc())
					{
						diceGameLegalGrabChangeAction.Model.SetLegalGrabs((IEnumerable<DiceGameLegalGrab>)legalGrabChange.NewLegalGrabList);
					}
					DiceGameMatchController.Instance.RefreshBoardInput();
					_003CbattleMainView_003E5__2 = diceGameLegalGrabChangeAction.GetBattleView();
					_003CbattleMainView_003E5__2?.RefreshInteractionState();
					DiceGameBattlePopups.RefreshRulesPopup();
					if (diceGameLegalGrabChangeAction.Model.Fsm.GetCurrentState() is DiceGameMatchInitStage)
					{
						_003CproducerView_003E5__3 = diceGameLegalGrabChangeAction.GetProducerData()?.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
						if (_003CproducerView_003E5__3 != null)
						{
							UniTask val3 = _003CproducerView_003E5__3.PlayActivateAnimAsync(cancellationToken);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_025a;
						}
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LegalGrabChange] producer view missing MatchId={diceGameLegalGrabChangeAction.Model.MatchId} Producer={diceGameLegalGrabChangeAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
					}
				}
				goto end_IL_000e;
				IL_02e2:
				if (!val2.GetResult())
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LegalGrabChange] notice playback did not finish MatchId={diceGameLegalGrabChangeAction.Model.MatchId} Producer={diceGameLegalGrabChangeAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_025a:
				val.GetResult();
				if (_003CbattleMainView_003E5__2 != null)
				{
					val2 = _003CbattleMainView_003E5__2.PlayRulesChangeNoticeAsync(_003CproducerView_003E5__3, cancellationToken).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__1>(ref val2, ref this);
						return;
					}
					goto IL_02e2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleMainView_003E5__2 = null;
				_003CproducerView_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleMainView_003E5__2 = null;
			_003CproducerView_003E5__3 = null;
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

	internal DiceGameLegalGrabChangeAction(DiceGameMatchActionMsg action)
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
