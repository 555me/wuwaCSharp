using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameDirectDamageAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameDirectDamageAction _003C_003E4__this;

		private DiceGameMatchDirectDamageAction _003CdirectDamageAction_003E5__2;

		private DiceGameBattleMainView _003CbattleMainView_003E5__3;

		private DiceGamePlayerViewComponent _003CtargetView_003E5__4;

		private DiceGameEntityViewComponent _003CproducerView_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0494: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0517: Unknown result type (might be due to invalid IL or missing references)
			//IL_051c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0524: Unknown result type (might be due to invalid IL or missing references)
			//IL_058f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0594: Unknown result type (might be due to invalid IL or missing references)
			//IL_059c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0551: Unknown result type (might be due to invalid IL or missing references)
			//IL_0556: Unknown result type (might be due to invalid IL or missing references)
			//IL_055a: Unknown result type (might be due to invalid IL or missing references)
			//IL_055f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04de: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0574: Unknown result type (might be due to invalid IL or missing references)
			//IL_0576: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_047b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDirectDamageAction diceGameDirectDamageAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					cancellationToken.ThrowIfCancellationRequested();
					_003CdirectDamageAction_003E5__2 = diceGameDirectDamageAction.Action.DirectDamage;
					_003CbattleMainView_003E5__3 = diceGameDirectDamageAction.GetBattleView();
					if (diceGameDirectDamageAction.Model.Fsm.GetCurrentState() is DiceGameSelectDiceStage)
					{
						DiceGameEntityDataComponent producerData = diceGameDirectDamageAction.GetProducerData();
						(producerData?.GetEntity()?.GetComponent<DiceGameEntityViewComponent>())?.SetPreActivation(_003CdirectDamageAction_003E5__2.DirectDamage != 0);
						DiceGamePlayerDataComponent diceGamePlayerDataComponent = diceGameDirectDamageAction.Model.GetEntity(_003CdirectDamageAction_003E5__2.TargetIncId)?.GetComponent<DiceGamePlayerDataComponent>();
						if (diceGamePlayerDataComponent == null)
						{
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DirectDamage] preview target missing MatchId={diceGameDirectDamageAction.Model.MatchId} Target={_003CdirectDamageAction_003E5__2.TargetIncId} Producer={diceGameDirectDamageAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							int damage = diceGamePlayerDataComponent.SetDirectDamagePreview(diceGameDirectDamageAction.Action.ProducerIncId, _003CdirectDamageAction_003E5__2.DirectDamage, _003CdirectDamageAction_003E5__2.RealDamage);
							diceGameDirectDamageAction.Model.AddPreviewDamage(damage);
							(producerData as DiceGameDiceDataComponent)?.AddPreviewDamage(damage);
							_003CbattleMainView_003E5__3?.RefreshDamagePreview();
						}
					}
					else
					{
						IEnumerator<DiceGameMatchUnit> enumerator = _003CdirectDamageAction_003E5__2.Units.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DiceGameMatchUnit current = enumerator.Current;
								DiceGameEntityDataComponent diceGameEntityDataComponent = diceGameDirectDamageAction.Model.GetEntity(current.IncId)?.GetComponent<DiceGameEntityDataComponent>();
								if (diceGameEntityDataComponent == null)
								{
									Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DirectDamage] entity data missing MatchId={diceGameDirectDamageAction.Model.MatchId} Entity={current.IncId}", default(ReadOnlySpan<(string, object)>));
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
						_003CtargetView_003E5__4 = diceGameDirectDamageAction.Model.GetEntity(_003CdirectDamageAction_003E5__2.TargetIncId)?.GetComponent<DiceGamePlayerViewComponent>();
						if (_003CtargetView_003E5__4 != null)
						{
							_003CproducerView_003E5__5 = diceGameDirectDamageAction.GetProducerData()?.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
							if (_003CproducerView_003E5__5 == null)
							{
								Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DirectDamage] producer view missing MatchId={diceGameDirectDamageAction.Model.MatchId} Producer={diceGameDirectDamageAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
								goto IL_04b7;
							}
							val2 = _003CproducerView_003E5__5.PlayActivateAnimAsync(cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_041e;
						}
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DirectDamage] player view missing MatchId={diceGameDirectDamageAction.Model.MatchId} Target={_003CdirectDamageAction_003E5__2.TargetIncId}", default(ReadOnlySpan<(string, object)>));
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_041e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04b0;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0533;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_04b7:
					_003CtargetView_003E5__4.SetDamageNumber(_003CdirectDamageAction_003E5__2.RealDamage);
					val2 = _003CtargetView_003E5__4.PlayHitAnimAsync(cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0533;
					IL_0533:
					val.GetResult();
					val2 = _003CtargetView_003E5__4.PlayHealthDamageAnimAsync(_003CdirectDamageAction_003E5__2.HpBarBroken, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					break;
					IL_04b0:
					val.GetResult();
					goto IL_04b7;
					IL_041e:
					val.GetResult();
					if (_003CbattleMainView_003E5__3 != null && _003CproducerView_003E5__5 != _003CtargetView_003E5__4)
					{
						val2 = _003CbattleMainView_003E5__3.PlayDamageFlightAsync(_003CproducerView_003E5__5, _003CtargetView_003E5__4, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_04b0;
					}
					goto IL_04b7;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdirectDamageAction_003E5__2 = null;
				_003CbattleMainView_003E5__3 = null;
				_003CtargetView_003E5__4 = null;
				_003CproducerView_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdirectDamageAction_003E5__2 = null;
			_003CbattleMainView_003E5__3 = null;
			_003CtargetView_003E5__4 = null;
			_003CproducerView_003E5__5 = null;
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

	internal DiceGameDirectDamageAction(DiceGameMatchActionMsg action)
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
