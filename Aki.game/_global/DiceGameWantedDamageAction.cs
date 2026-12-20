using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameWantedDamageAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameWantedDamageAction _003C_003E4__this;

		private DiceGameMatchWantedDamageAction _003CwantedDamage_003E5__2;

		private DiceGamePlayerDataComponent _003CtargetData_003E5__3;

		private bool _003ChealthUpdated_003E5__4;

		private DiceGamePlayerViewComponent _003CtargetView_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0432: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0547: Unknown result type (might be due to invalid IL or missing references)
			//IL_054c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0554: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0589: Unknown result type (might be due to invalid IL or missing references)
			//IL_058e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Unknown result type (might be due to invalid IL or missing references)
			//IL_0597: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Unknown result type (might be due to invalid IL or missing references)
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0512: Unknown result type (might be due to invalid IL or missing references)
			//IL_0517: Unknown result type (might be due to invalid IL or missing references)
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameWantedDamageAction diceGameWantedDamageAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					cancellationToken.ThrowIfCancellationRequested();
					_003CwantedDamage_003E5__2 = diceGameWantedDamageAction.Action.WantedDamage;
					if (diceGameWantedDamageAction.Model.Fsm.GetCurrentState() is DiceGameSelectDiceStage)
					{
						IEnumerator<DiceGameMatchWantedDamageSource> enumerator = _003CwantedDamage_003E5__2.SourceList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DiceGameMatchWantedDamageSource current = enumerator.Current;
								DiceGameDiceDataComponent diceGameDiceDataComponent = diceGameWantedDamageAction.Model.GetEntity(current.SourceIncId)?.GetComponent<DiceGameDiceDataComponent>();
								if (diceGameDiceDataComponent == null)
								{
									Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WantedDamage] source dice missing MatchId={diceGameWantedDamageAction.Model.MatchId} Source={current.SourceIncId} Producer={diceGameWantedDamageAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
								}
								else
								{
									diceGameDiceDataComponent.AddPreviewDamage(current.DirectDamage);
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
						diceGameWantedDamageAction.Model.AddPreviewDamage(_003CwantedDamage_003E5__2.RealDamage);
						DiceGamePlayerDataComponent diceGamePlayerDataComponent = diceGameWantedDamageAction.Model.GetEntity(_003CwantedDamage_003E5__2.TargetIncId)?.GetComponent<DiceGamePlayerDataComponent>();
						if (_003CwantedDamage_003E5__2.TargetIncId == 0)
						{
							DiceGamePlayerDataComponent producerPlayer = diceGameWantedDamageAction.GetProducerPlayer();
							if (producerPlayer != null)
							{
								diceGamePlayerDataComponent = ((producerPlayer == diceGameWantedDamageAction.Model.SelfPlayer) ? diceGameWantedDamageAction.Model.NpcPlayer : diceGameWantedDamageAction.Model.SelfPlayer);
							}
						}
						if (diceGamePlayerDataComponent == null)
						{
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WantedDamage] preview target missing MatchId={diceGameWantedDamageAction.Model.MatchId} Target={_003CwantedDamage_003E5__2.TargetIncId} Producer={diceGameWantedDamageAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							diceGamePlayerDataComponent.AddDamagePreview(_003CwantedDamage_003E5__2.RealDamage);
						}
						diceGameWantedDamageAction.GetBattleView()?.RefreshDamagePreview();
					}
					else
					{
						_003CtargetData_003E5__3 = diceGameWantedDamageAction.Model.GetEntity(_003CwantedDamage_003E5__2.TargetIncId)?.GetComponent<DiceGamePlayerDataComponent>();
						if (_003CtargetData_003E5__3 != null)
						{
							_003ChealthUpdated_003E5__4 = _003CtargetData_003E5__3.ApplyWantedDamage(_003CwantedDamage_003E5__2.RealDamage, _003CwantedDamage_003E5__2.HpBarBroken);
							DiceGameEntityViewComponent diceGameEntityViewComponent = diceGameWantedDamageAction.GetProducerData()?.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
							if (diceGameEntityViewComponent == null)
							{
								Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WantedDamage] producer view missing MatchId={diceGameWantedDamageAction.Model.MatchId} Producer={diceGameWantedDamageAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
								goto IL_0455;
							}
							val2 = diceGameEntityViewComponent.PlayActivateAnimAsync(cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_044e;
						}
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WantedDamage] target player missing MatchId={diceGameWantedDamageAction.Model.MatchId} Target={_003CwantedDamage_003E5__2.TargetIncId} Producer={diceGameWantedDamageAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_044e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0563;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_044e:
					val.GetResult();
					goto IL_0455;
					IL_0563:
					val.GetResult();
					if (_003ChealthUpdated_003E5__4)
					{
						val2 = _003CtargetView_003E5__5.PlayHealthDamageAnimAsync(_003CwantedDamage_003E5__2.HpBarBroken, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0455:
					_003CtargetView_003E5__5 = _003CtargetData_003E5__3.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>();
					if (_003CtargetView_003E5__5 != null)
					{
						_003CtargetView_003E5__5.SetDamageNumber(_003CwantedDamage_003E5__2.RealDamage);
						val2 = _003CtargetView_003E5__5.PlayHitAnimAsync(cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0563;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WantedDamage] target view missing MatchId={diceGameWantedDamageAction.Model.MatchId} Target={_003CwantedDamage_003E5__2.TargetIncId}", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CwantedDamage_003E5__2 = null;
				_003CtargetData_003E5__3 = null;
				_003CtargetView_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CwantedDamage_003E5__2 = null;
			_003CtargetData_003E5__3 = null;
			_003CtargetView_003E5__5 = null;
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

	internal DiceGameWantedDamageAction(DiceGameMatchActionMsg action)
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
