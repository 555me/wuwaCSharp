using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameRefreshDiceAction : DiceGameDiceEntityChangeActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameRefreshDiceAction _003C_003E4__this;

		private Dictionary<int, DiceGameMatchUnit> _003Cdesired_003E5__2;

		private HashSet<int> _003Cowners_003E5__3;

		private bool _003CopeningPresentation_003E5__4;

		private List<DiceGameEntityDataComponent> _003Cupdated_003E5__5;

		private Awaiter _003C_003Eu__1;

		private List<int>.Enumerator _003C_003E7__wrap5;

		private int _003CincId_003E5__7;

		private void MoveNext()
		{
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_047b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0480: Unknown result type (might be due to invalid IL or missing references)
			//IL_0488: Unknown result type (might be due to invalid IL or missing references)
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0595: Unknown result type (might be due to invalid IL or missing references)
			//IL_059a: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0560: Unknown result type (might be due to invalid IL or missing references)
			//IL_0565: Unknown result type (might be due to invalid IL or missing references)
			//IL_057a: Unknown result type (might be due to invalid IL or missing references)
			//IL_057c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0507: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_044b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRefreshDiceAction diceGameRefreshDiceAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<int> list2;
				HashSet<int>.Enumerator enumerator4;
				switch (num)
				{
				default:
				{
					cancellationToken.ThrowIfCancellationRequested();
					DiceGameMatchRefreshDiceAction refreshDice = diceGameRefreshDiceAction.Action.RefreshDice;
					if (refreshDice != null)
					{
						_003Cdesired_003E5__2 = new Dictionary<int, DiceGameMatchUnit>();
						_003Cowners_003E5__3 = new HashSet<int>();
						IEnumerator<DiceGameMatchAddDiceUnitAction> enumerator = refreshDice.RefreshDice.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DiceGameMatchAddDiceUnitAction current = enumerator.Current;
								_003Cowners_003E5__3.Add(current.OwnerIncId);
								IEnumerator<DiceGameMatchUnit> enumerator2 = current.DiceUnit.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										DiceGameMatchUnit current2 = enumerator2.Current;
										_003Cdesired_003E5__2[current2.IncId] = current2;
										_003Cowners_003E5__3.Add(current2.OwnerIncId);
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator2?.Dispose();
									}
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
						_003CopeningPresentation_003E5__4 = diceGameRefreshDiceAction.Board != null && diceGameRefreshDiceAction.Board.IsNativeAvailable() && diceGameRefreshDiceAction.Model.Fsm.DicePhase == DiceGameDicePhase.WaitingRoundStart;
						if (_003CopeningPresentation_003E5__4)
						{
							val2 = diceGameRefreshDiceAction.Board.PlayOpeningDiceRefreshAsync(refreshDice.RefreshType, _003Cdesired_003E5__2, cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_01c9;
						}
						goto IL_01d0;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] RefreshDice protocol data missing", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c9;
				case 1:
				{
					try
					{
						if (num != 1)
						{
							goto IL_0363;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_034a;
						IL_034a:
						val.GetResult();
						diceGameRefreshDiceAction.Model.RemoveEntity(_003CincId_003E5__7);
						goto IL_0363;
						IL_0363:
						if (_003C_003E7__wrap5.MoveNext())
						{
							_003CincId_003E5__7 = _003C_003E7__wrap5.Current;
							val2 = diceGameRefreshDiceAction.PlayRemovedDiceAsync(_003CincId_003E5__7, cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_034a;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap5/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap5 = default;
					List<DiceGameEntityDataComponent> list = new List<DiceGameEntityDataComponent>();
					_003Cupdated_003E5__5 = new List<DiceGameEntityDataComponent>();
					Dictionary<int, DiceGameMatchUnit>.ValueCollection.Enumerator enumerator3 = _003Cdesired_003E5__2.Values.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							DiceGameMatchUnit current3 = enumerator3.Current;
							bool flag = diceGameRefreshDiceAction.Model.EntitiesByIncId.ContainsKey(current3.IncId);
							ActivityGameplayEntity activityGameplayEntity = diceGameRefreshDiceAction.Model.UpdateEntity(current3);
							if (activityGameplayEntity != null)
							{
								DiceGameEntityDataComponent item = activityGameplayEntity.CheckGetComponent<DiceGameEntityDataComponent>();
								if (flag)
								{
									_003Cupdated_003E5__5.Add(item);
								}
								else
								{
									list.Add(item);
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = diceGameRefreshDiceAction.PlayAddedDiceAsync(list, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0497;
				}
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0497;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_053e;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05b1;
					}
					IL_05b1:
					val.GetResult();
					diceGameRefreshDiceAction.Board.SyncSortPoints(diceGameRefreshDiceAction.Model);
					break;
					IL_053e:
					val.GetResult();
					goto IL_0545;
					IL_01c9:
					val.GetResult();
					goto IL_01d0;
					IL_0545:
					val2 = diceGameRefreshDiceAction.Board.UpdateDiceVisualsAsync(_003Cupdated_003E5__5, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_05b1;
					IL_0497:
					val.GetResult();
					if (diceGameRefreshDiceAction.Board == null || !diceGameRefreshDiceAction.Board.IsNativeAvailable() || _003Cupdated_003E5__5.Count <= 0)
					{
						break;
					}
					if (!_003CopeningPresentation_003E5__4)
					{
						val2 = diceGameRefreshDiceAction.Board.SyncDiceOwnersAsync(_003Cupdated_003E5__5, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_053e;
					}
					goto IL_0545;
					IL_01d0:
					list2 = new List<int>();
					enumerator4 = _003Cowners_003E5__3.GetEnumerator();
					try
					{
						while (enumerator4.MoveNext())
						{
							int current4 = enumerator4.Current;
							DiceGamePlayerDataComponent player = diceGameRefreshDiceAction.Model.GetPlayer(current4);
							if (player == null)
							{
								Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] RefreshDice owner missing IncId={current4}", default(ReadOnlySpan<(string, object)>));
								continue;
							}
							IEnumerator<DiceGameDiceDataComponent> enumerator5 = player.Dice.GetEnumerator();
							try
							{
								while (enumerator5.MoveNext())
								{
									DiceGameDiceDataComponent current5 = enumerator5.Current;
									if (!_003Cdesired_003E5__2.ContainsKey(current5.IncId))
									{
										list2.Add(current5.IncId);
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator5?.Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap5 = list2.GetEnumerator();
					goto case 1;
				}
				diceGameRefreshDiceAction.GetBattleView()?.RefreshDicePresentation();
				DiceGameBattlePopups.RefreshRulesPopup();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdesired_003E5__2 = null;
				_003Cowners_003E5__3 = null;
				_003Cupdated_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdesired_003E5__2 = null;
			_003Cowners_003E5__3 = null;
			_003Cupdated_003E5__5 = null;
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

	internal DiceGameRefreshDiceAction(DiceGameMatchActionMsg action)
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
