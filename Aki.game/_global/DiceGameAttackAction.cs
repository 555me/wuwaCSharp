using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameAttackAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameAttackAction _003C_003E4__this;

		private DiceGameMatchAttackAction _003CattackAction_003E5__2;

		private DiceGamePlayerViewComponent _003CattackerView_003E5__3;

		private DiceGamePlayerViewComponent _003CtargetView_003E5__4;

		private DiceGameBattleMainView _003CbattleMainView_003E5__5;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0432: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_044e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAttackAction diceGameAttackAction = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
				{
					cancellationToken.ThrowIfCancellationRequested();
					_003CattackAction_003E5__2 = diceGameAttackAction.Action.Attack;
					IEnumerator<DiceGameMatchUnit> enumerator = _003CattackAction_003E5__2.Units.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DiceGameMatchUnit current = enumerator.Current;
							DiceGameEntityDataComponent diceGameEntityDataComponent = diceGameAttackAction.Model.GetEntity(current.IncId)?.GetComponent<DiceGameEntityDataComponent>();
							if (diceGameEntityDataComponent == null)
							{
								Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][Attack] entity data missing MatchId={diceGameAttackAction.Model.MatchId} Entity={current.IncId}", default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								diceGameEntityDataComponent.Refresh(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					int attackerIncId = _003CattackAction_003E5__2.Result.AttackerIncId;
					int targetIncId = _003CattackAction_003E5__2.Result.TargetIncId;
					_003CattackerView_003E5__3 = diceGameAttackAction.Model.GetEntity(attackerIncId)?.GetComponent<DiceGamePlayerViewComponent>();
					_003CtargetView_003E5__4 = diceGameAttackAction.Model.GetEntity(targetIncId)?.GetComponent<DiceGamePlayerViewComponent>();
					if (_003CattackerView_003E5__3 != null && _003CtargetView_003E5__4 != null)
					{
						_003CbattleMainView_003E5__5 = diceGameAttackAction.GetBattleView();
						if (_003CbattleMainView_003E5__5 != null)
						{
							bool self = attackerIncId == diceGameAttackAction.Model.SelfPlayer.IncId;
							val3 = _003CbattleMainView_003E5__5.PlayAttackScoreAnimAsync(self, _003CattackerView_003E5__3, cancellationToken);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_0294;
						}
						goto IL_029b;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][Attack] player view missing MatchId={diceGameAttackAction.Model.MatchId} Attacker={attackerIncId} Target={targetIncId}", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0294;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0301;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0383;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_040b;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0383:
					val.GetResult();
					goto IL_038a;
					IL_038a:
					_003CtargetView_003E5__4.SetDamageNumber(_003CattackAction_003E5__2.Result.FinalDamage);
					val3 = _003CtargetView_003E5__4.PlayHitAnimAsync(cancellationToken);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_040b;
					IL_040b:
					val.GetResult();
					val3 = _003CtargetView_003E5__4.PlayHealthDamageAnimAsync(_003CattackAction_003E5__2.HpBarBroken, cancellationToken);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					break;
					IL_0301:
					val2.GetResult();
					if (_003CbattleMainView_003E5__5 != null)
					{
						val3 = _003CbattleMainView_003E5__5.PlayDamageFlightAsync(_003CattackerView_003E5__3, _003CtargetView_003E5__4, cancellationToken);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0383;
					}
					goto IL_038a;
					IL_0294:
					val.GetResult();
					goto IL_029b;
					IL_029b:
					val2 = _003CattackerView_003E5__3.PlayAttackAnimAsync(cancellationToken).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__1>(ref val2, ref this);
						return;
					}
					goto IL_0301;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CattackAction_003E5__2 = null;
				_003CattackerView_003E5__3 = null;
				_003CtargetView_003E5__4 = null;
				_003CbattleMainView_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CattackAction_003E5__2 = null;
			_003CattackerView_003E5__3 = null;
			_003CtargetView_003E5__4 = null;
			_003CbattleMainView_003E5__5 = null;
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

	internal DiceGameAttackAction(DiceGameMatchActionMsg action)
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
