using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal abstract class DiceGameDiceEntityChangeActionBase : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAddedDiceAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceEntityChangeActionBase _003C_003E4__this;

		public IReadOnlyList<DiceGameEntityDataComponent> added;

		public CancellationToken ct;

		private List<long> _003CopponentIds_003E5__2;

		private Awaiter _003C_003Eu__1;

		private List<long>.Enumerator _003C_003E7__wrap2;

		private void MoveNext()
		{
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEntityChangeActionBase diceGameDiceEntityChangeActionBase = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (diceGameDiceEntityChangeActionBase.Board == null || !diceGameDiceEntityChangeActionBase.Board.IsNativeAvailable() || added.Count == 0)
					{
						diceGameDiceEntityChangeActionBase.GetBattleView()?.RefreshDicePresentation();
					}
					else
					{
						List<long> list = new List<long>();
						_003CopponentIds_003E5__2 = new List<long>();
						IEnumerator<DiceGameEntityDataComponent> enumerator = added.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DiceGameEntityDataComponent current = enumerator.Current;
								DiceGamePlayerDataComponent ownerPlayer = current.OwnerPlayer;
								DiceGameDiceViewComponent diceGameDiceViewComponent = current.GetEntity()?.GetComponent<DiceGameDiceViewComponent>();
								if (ownerPlayer == null || diceGameDiceViewComponent == null)
								{
									Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] added dice presentation binding missing IncId={current.IncId}", default(ReadOnlySpan<(string, object)>));
									continue;
								}
								diceGameDiceEntityChangeActionBase.Board.BindDiceView(diceGameDiceViewComponent);
								if (ownerPlayer.IsNpc())
								{
									_003CopponentIds_003E5__2.Add(current.IncId);
								}
								else
								{
									list.Add(current.IncId);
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
						if (list.Count + _003CopponentIds_003E5__2.Count != 0)
						{
							if (diceGameDiceEntityChangeActionBase.Model.Fsm.DicePhase == DiceGameDicePhase.WaitingRoundStart)
							{
								val2 = diceGameDiceEntityChangeActionBase.Board.AddDiceToPrepareAreaAsync(list, _003CopponentIds_003E5__2, ct);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedDiceAsync_003Ed__1>(ref val, ref this);
									return;
								}
								goto IL_01f9;
							}
							if (diceGameDiceEntityChangeActionBase.Board.AwaitingPrepareAdd)
							{
								val2 = diceGameDiceEntityChangeActionBase.Board.AddDiceToPrepareAreaAsync(list, _003CopponentIds_003E5__2, ct);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedDiceAsync_003Ed__1>(ref val, ref this);
									return;
								}
								goto IL_028c;
							}
							_003C_003E7__wrap2 = list.GetEnumerator();
							goto case 3;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028c;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0309;
				case 3:
					try
					{
						if (num != 3)
						{
							goto IL_03b2;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03ab;
						IL_03ab:
						val.GetResult();
						goto IL_03b2;
						IL_03b2:
						if (_003C_003E7__wrap2.MoveNext())
						{
							long current2 = _003C_003E7__wrap2.Current;
							val2 = diceGameDiceEntityChangeActionBase.Board.AddDiceAsync(self: true, current2, ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedDiceAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_03ab;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap2 = default;
					_003C_003E7__wrap2 = _003CopponentIds_003E5__2.GetEnumerator();
					goto case 4;
				case 4:
					try
					{
						if (num != 4)
						{
							goto IL_0488;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0481;
						IL_0481:
						val.GetResult();
						goto IL_0488;
						IL_0488:
						if (_003C_003E7__wrap2.MoveNext())
						{
							long current3 = _003C_003E7__wrap2.Current;
							val2 = diceGameDiceEntityChangeActionBase.Board.AddDiceAsync(self: false, current3, ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedDiceAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_0481;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap2 = default;
					goto IL_04bc;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01f9:
					val.GetResult();
					goto IL_04bc;
					IL_0309:
					val.GetResult();
					goto IL_04bc;
					IL_028c:
					val.GetResult();
					val2 = diceGameDiceEntityChangeActionBase.Board.RestoreAllDiceForRollAsync(diceGameDiceEntityChangeActionBase.IsSelfTurn(), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedDiceAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0309;
					IL_04bc:
					val2 = diceGameDiceEntityChangeActionBase.Board.UpdateDiceVisualsAsync(added, ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedDiceAsync_003Ed__1>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				diceGameDiceEntityChangeActionBase.Board.SyncSortPoints(diceGameDiceEntityChangeActionBase.Model);
				diceGameDiceEntityChangeActionBase.GetBattleView()?.RefreshDicePresentation();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopponentIds_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopponentIds_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayRemovedDiceAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGameDiceEntityChangeActionBase _003C_003E4__this;

		public int incId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEntityChangeActionBase diceGameDiceEntityChangeActionBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				ct.ThrowIfCancellationRequested();
				if (diceGameDiceEntityChangeActionBase.Model.GetEntity(incId) != null && diceGameDiceEntityChangeActionBase.Board != null && diceGameDiceEntityChangeActionBase.Board.IsNativeAvailable())
				{
					UniTask val2 = diceGameDiceEntityChangeActionBase.Board.RemoveDiceAsync(incId, ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRemovedDiceAsync_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00bf:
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

	protected DiceGameDiceEntityChangeActionBase(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayAddedDiceAsync_003Ed__1))]
	protected UniTask PlayAddedDiceAsync(IReadOnlyList<DiceGameEntityDataComponent> added, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAddedDiceAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.added = added;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAddedDiceAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRemovedDiceAsync_003Ed__2))]
	protected UniTask PlayRemovedDiceAsync(int incId, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRemovedDiceAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.incId = incId;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRemovedDiceAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
