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

		private DiceGameCoreBadgeViewComponent _003CcoreBadgeView_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0209;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0291;
				}
				cancellationToken.ThrowIfCancellationRequested();
				DiceGameMatchLegalGrabChangeAction legalGrabChange = diceGameLegalGrabChangeAction.Action.LegalGrabChange;
				DiceGamePlayerDataComponent producerPlayer = diceGameLegalGrabChangeAction.GetProducerPlayer();
				if (producerPlayer == null)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LegalGrabChange] owner missing MatchId={diceGameLegalGrabChangeAction.Model.MatchId} Producer={diceGameLegalGrabChangeAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (!producerPlayer.IsNpc())
					{
						diceGameLegalGrabChangeAction.Model.SetLegalGrabs((IEnumerable<DiceGameLegalGrab>)legalGrabChange.NewLegalGrabList);
					}
					DiceGameMatchController.Instance.RefreshBoardInput();
					_003CbattleMainView_003E5__2 = diceGameLegalGrabChangeAction.GetBattleView();
					_003CbattleMainView_003E5__2?.RefreshInteractionState();
					DiceGameBattlePopups.RefreshRulesPopup();
					if (diceGameLegalGrabChangeAction.Model.Fsm.GetCurrentState() is DiceGameMatchInitStage)
					{
						_003CcoreBadgeView_003E5__3 = diceGameLegalGrabChangeAction.GetProducerData()?.GetEntity()?.GetComponent<DiceGameCoreBadgeViewComponent>();
						if (_003CcoreBadgeView_003E5__3 != null)
						{
							UniTask val3 = _003CcoreBadgeView_003E5__3.PlayActivateAnimAsync(cancellationToken);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_0209;
						}
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LegalGrabChange] core badge view missing MatchId={diceGameLegalGrabChangeAction.Model.MatchId} Producer={diceGameLegalGrabChangeAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
					}
				}
				goto end_IL_000e;
				IL_0291:
				if (!val2.GetResult())
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LegalGrabChange] notice playback did not finish MatchId={diceGameLegalGrabChangeAction.Model.MatchId} Producer={diceGameLegalGrabChangeAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0209:
				val.GetResult();
				if (_003CbattleMainView_003E5__2 != null)
				{
					val2 = _003CbattleMainView_003E5__2.PlayRulesChangeNoticeAsync(_003CcoreBadgeView_003E5__3, cancellationToken).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__1>(ref val2, ref this);
						return;
					}
					goto IL_0291;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleMainView_003E5__2 = null;
				_003CcoreBadgeView_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleMainView_003E5__2 = null;
			_003CcoreBadgeView_003E5__3 = null;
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
