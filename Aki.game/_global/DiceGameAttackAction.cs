using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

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
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_0436: Unknown result type (might be due to invalid IL or missing references)
			//IL_043e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0470: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0490: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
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
							FVector2D scoreNumberCanvasPosition = _003CbattleMainView_003E5__5.GetScoreNumberCanvasPosition(self);
							val3 = UniTask.WhenAll(new UniTask[2]
							{
								_003CbattleMainView_003E5__5.PlayAttackScoreFlightAsync(self, scoreNumberCanvasPosition, _003CattackerView_003E5__3, cancellationToken),
								UniTask<bool>.op_Implicit(_003CattackerView_003E5__3.PlayAttackAnimAsync(cancellationToken))
							});
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_02d4;
						}
						val2 = _003CattackerView_003E5__3.PlayAttackAnimAsync(cancellationToken).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__1>(ref val2, ref this);
							return;
						}
						goto IL_0343;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][Attack] player view missing MatchId={diceGameAttackAction.Model.MatchId} Attacker={attackerIncId} Target={targetIncId}", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d4;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0343;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c5;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_044d;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_03c5:
					val.GetResult();
					goto IL_03cc;
					IL_034b:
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
						goto IL_03c5;
					}
					goto IL_03cc;
					IL_03cc:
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
					goto IL_044d;
					IL_0343:
					val2.GetResult();
					goto IL_034b;
					IL_02d4:
					val.GetResult();
					goto IL_034b;
					IL_044d:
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
