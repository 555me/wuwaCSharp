using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameRecoverHpAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameRecoverHpAction _003C_003E4__this;

		private DiceGameHpRecoverAction _003Crecover_003E5__2;

		private DiceGamePlayerDataComponent _003Cdata_003E5__3;

		private DiceGamePlayerViewComponent _003Cview_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRecoverHpAction diceGameRecoverHpAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a7;
				}
				cancellationToken.ThrowIfCancellationRequested();
				_003Crecover_003E5__2 = diceGameRecoverHpAction.Action.HpRecover;
				_003Cdata_003E5__3 = diceGameRecoverHpAction.Model.GetEntity(_003Crecover_003E5__2.UnitIncId)?.GetComponent<DiceGamePlayerDataComponent>();
				UniTask val2;
				if (_003Cdata_003E5__3 == null)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][HpRecover] player data missing MatchId={diceGameRecoverHpAction.Model.MatchId} Entity={_003Crecover_003E5__2.UnitIncId}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (!(diceGameRecoverHpAction.Model.Fsm.GetCurrentState() is DiceGameSelectDiceStage))
					{
						_003Cview_003E5__4 = _003Cdata_003E5__3.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>();
						if (_003Cview_003E5__4 != null)
						{
							val2 = _003Cview_003E5__4.ClearHealthPreviewAnimAsync(cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_01a2;
						}
						goto IL_01a9;
					}
					if (_003Cdata_003E5__3.AddRecoveryPreview(_003Crecover_003E5__2.Recover))
					{
						diceGameRecoverHpAction.GetBattleView()?.RefreshDamagePreview();
					}
				}
				goto end_IL_000e;
				IL_02a7:
				val.GetResult();
				goto end_IL_000e;
				IL_01a2:
				val.GetResult();
				goto IL_01a9;
				IL_01a9:
				if (_003Cdata_003E5__3.ApplyRecovery(_003Crecover_003E5__2.Recover))
				{
					if (_003Cview_003E5__4 != null)
					{
						val2 = _003Cview_003E5__4.PlayRecoverAnimAsync(_003Crecover_003E5__2.Recover, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_02a7;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][HpRecover] player view missing MatchId={diceGameRecoverHpAction.Model.MatchId} Entity={_003Cdata_003E5__3.IncId}", default(ReadOnlySpan<(string, object)>));
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crecover_003E5__2 = null;
				_003Cdata_003E5__3 = null;
				_003Cview_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crecover_003E5__2 = null;
			_003Cdata_003E5__3 = null;
			_003Cview_003E5__4 = null;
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

	internal DiceGameRecoverHpAction(DiceGameMatchActionMsg action)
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
