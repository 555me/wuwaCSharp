using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameSetDirectDamageDiceAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameSetDirectDamageDiceAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameSetDirectDamageDiceAction diceGameSetDirectDamageDiceAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0225;
				}
				cancellationToken.ThrowIfCancellationRequested();
				DiceGameMatchSetDirectDamageDiceAction setDirectDamageDice = diceGameSetDirectDamageDiceAction.Action.SetDirectDamageDice;
				DiceGamePlayerDataComponent producerPlayer = diceGameSetDirectDamageDiceAction.GetProducerPlayer();
				if (producerPlayer == null)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][SetBountyPoint] owner missing MatchId={diceGameSetDirectDamageDiceAction.Model.MatchId} Producer={diceGameSetDirectDamageDiceAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					producerPlayer.AddBountyPoint(setDirectDamageDice.Point);
					if (!(diceGameSetDirectDamageDiceAction.GetProducerData() is DiceGameBadgeDataComponent diceGameBadgeDataComponent))
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][SetBountyPoint] producer badge missing MatchId={diceGameSetDirectDamageDiceAction.Model.MatchId} Producer={diceGameSetDirectDamageDiceAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						diceGameBadgeDataComponent.SetBountyPoint(setDirectDamageDice.Point);
					}
					cancellationToken.ThrowIfCancellationRequested();
					DiceGamePlayerViewComponent diceGamePlayerViewComponent = producerPlayer.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>();
					if (diceGamePlayerViewComponent != null)
					{
						UniTask val2 = diceGamePlayerViewComponent.PlayBountyPointChangeAsync(cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0225;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][SetBountyPoint] player view missing MatchId={diceGameSetDirectDamageDiceAction.Model.MatchId} OwnerIncId={producerPlayer.IncId}", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0225:
				val.GetResult();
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

	internal DiceGameSetDirectDamageDiceAction(DiceGameMatchActionMsg action)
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
