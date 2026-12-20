using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

internal sealed class DiceGameMatchStageFsm : CommonFsmManager<DiceGameMatchStageBase, DiceGameMatchStageType>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDispatchPendingAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchStageFsm _003C_003E4__this;

		private (DiceGameMatchStageType Type, IReadOnlyList<DiceGameMatchActionMsg> Actions, int Generation, Func<UniTask>? Operation, IMessage? Protocol, UniTaskCompletionSource Completion) _003Cpending_003E5__2;

		private int _003Cversion_003E5__3;

		private DiceGameMatchStageBase _003Cstage_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchStageFsm diceGameMatchStageFsm = _003C_003E4__this;
			try
			{
				_ = 2;
				try
				{
					if ((uint)num <= 2u)
					{
						goto IL_0050;
					}
					goto IL_0315;
					IL_0315:
					if (!diceGameMatchStageFsm.Faulted && diceGameMatchStageFsm.PendingProtocols.Count > 0 && !diceGameMatchStageFsm.HasActiveResources())
					{
						_003Cpending_003E5__2 = diceGameMatchStageFsm.PendingProtocols.Dequeue();
						_003Cversion_003E5__3 = diceGameMatchStageFsm.CancellationVersion;
						diceGameMatchStageFsm.CurrentDispatchStageType = _003Cpending_003E5__2.Type;
						goto IL_0050;
					}
					goto end_IL_0013;
					IL_0050:
					try
					{
						UniTask val2;
						Awaiter val;
						switch (num)
						{
						default:
							if (_003Cpending_003E5__2.Generation != diceGameMatchStageFsm.Model.MatchVersion)
							{
								_003Cpending_003E5__2.Completion.TrySetCanceled(default(CancellationToken));
								goto IL_0315;
							}
							_003Cstage_003E5__4 = diceGameMatchStageFsm.GetStage(_003Cpending_003E5__2.Type);
							if (diceGameMatchStageFsm.GetCurrentState() != _003Cstage_003E5__4)
							{
								val2 = diceGameMatchStageFsm.ChangeState(_003Cpending_003E5__2.Type);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDispatchPendingAsync_003Ed__39>(ref val, ref this);
									return;
								}
								goto IL_0121;
							}
							goto IL_0128;
						case 0:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0121;
						case 1:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01d8;
						case 2:
							{
								val = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
								goto IL_0254;
							}
							IL_0121:
							val.GetResult();
							goto IL_0128;
							IL_0128:
							if (_003Cversion_003E5__3 != diceGameMatchStageFsm.CancellationVersion || diceGameMatchStageFsm.GetCurrentState() != _003Cstage_003E5__4)
							{
								_003Cpending_003E5__2.Completion.TrySetCanceled(default(CancellationToken));
								goto IL_0315;
							}
							if (_003Cpending_003E5__2.Operation != null)
							{
								val2 = _003Cstage_003E5__4.ExecuteStageOperationAsync(_003Cpending_003E5__2.Operation);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDispatchPendingAsync_003Ed__39>(ref val, ref this);
									return;
								}
								goto IL_01d8;
							}
							val2 = _003Cstage_003E5__4.ExecuteProtocolAsync(_003Cpending_003E5__2.Actions, _003Cpending_003E5__2.Protocol);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDispatchPendingAsync_003Ed__39>(ref val, ref this);
								return;
							}
							goto IL_0254;
							IL_0254:
							val.GetResult();
							break;
							IL_01d8:
							val.GetResult();
							break;
						}
						if (_003Cversion_003E5__3 != diceGameMatchStageFsm.CancellationVersion)
						{
							_003Cpending_003E5__2.Completion.TrySetCanceled(default(CancellationToken));
						}
						else
						{
							_003Cpending_003E5__2.Completion.TrySetResult();
						}
						_003Cstage_003E5__4 = null;
					}
					catch (OperationCanceledException)
					{
						_003Cpending_003E5__2.Completion.TrySetCanceled(default(CancellationToken));
					}
					catch (Exception ex2)
					{
						if (_003Cversion_003E5__3 == diceGameMatchStageFsm.CancellationVersion && _003Cpending_003E5__2.Type != DiceGameMatchStageType.Select)
						{
							diceGameMatchStageFsm.Faulted = true;
						}
						_003Cpending_003E5__2.Completion.TrySetException(ex2);
					}
					finally
					{
						if (num < 0)
						{
							diceGameMatchStageFsm.CurrentDispatchStageType = null;
						}
					}
					_003Cpending_003E5__2 = default;
					goto IL_0315;
					end_IL_0013:;
				}
				finally
				{
					if (num < 0)
					{
						diceGameMatchStageFsm.CurrentDispatchStageType = null;
						diceGameMatchStageFsm.Dispatching = false;
						diceGameMatchStageFsm.OnStageIdle();
					}
				}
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

	private readonly Queue<(DiceGameMatchStageType Type, IReadOnlyList<DiceGameMatchActionMsg> Actions, int Generation, Func<UniTask>? Operation, IMessage? Protocol, UniTaskCompletionSource Completion)> PendingProtocols = new Queue<(DiceGameMatchStageType, IReadOnlyList<DiceGameMatchActionMsg>, int, Func<UniTask>, IMessage, UniTaskCompletionSource)>();

	private DiceGameMatchModel Model;

	private bool Dispatching;

	private DiceGameMatchStageType? CurrentDispatchStageType;

	private bool Faulted;

	private int CancellationVersion;

	internal Action<DiceGameMatchStageFsm>? IdleCallback { get; set; }

	internal Action<DiceGameMatchStageFsm>? DispatchStartedCallback { get; set; }

	internal DiceGameDicePhase DicePhase { get; private set; }

	internal void WaitForRoundStart()
	{
		DicePhase = DiceGameDicePhase.WaitingRoundStart;
	}

	internal void BeginDiceTurn()
	{
		DicePhase = DiceGameDicePhase.PreparingRoll;
	}

	internal void PrepareDiceRoll()
	{
		if (DicePhase != DiceGameDicePhase.AwaitTurnResolution)
		{
			DicePhase = DiceGameDicePhase.PreparingRoll;
		}
	}

	internal void BeginDiceRoll()
	{
		DicePhase = DiceGameDicePhase.Rolling;
	}

	internal void CompleteDiceRoll()
	{
		if (DicePhase == DiceGameDicePhase.Rolling)
		{
			DicePhase = DiceGameDicePhase.Selecting;
		}
	}

	internal void AwaitTurnResolution()
	{
		DicePhase = DiceGameDicePhase.AwaitTurnResolution;
	}

	internal void ResetDicePhase()
	{
		DicePhase = DiceGameDicePhase.None;
	}

	internal void BindModel(DiceGameMatchModel model)
	{
		if (Dispatching)
		{
			throw new InvalidOperationException("Cannot replace the model while dispatching.");
		}
		Model = model;
	}

	protected override void InitState()
	{
		RegisterState(DiceGameMatchStageType.Init, new DiceGameMatchInitStage());
		RegisterState(DiceGameMatchStageType.Roll, new DiceGameMatchRollStage());
		RegisterState(DiceGameMatchStageType.Select, new DiceGameSelectDiceStage());
		RegisterState(DiceGameMatchStageType.Decide, new DiceGameDecideDiceStage());
		RegisterState(DiceGameMatchStageType.Settle, new DiceGameSettleStage());
		foreach (KeyValuePair<DiceGameMatchStageType, DiceGameMatchStageBase> item in StateMap)
		{
			item.Value.IdleCallback = OnStageIdle;
			if (item.Key == DiceGameMatchStageType.Settle)
			{
				DiceGameMatchStageType key = item.Key;
				int num = 2;
				List<DiceGameMatchStageType> list = new List<DiceGameMatchStageType>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<DiceGameMatchStageType> span = CollectionsMarshal.AsSpan(list);
				int num2 = 0;
				span[num2] = DiceGameMatchStageType.Init;
				num2++;
				span[num2] = DiceGameMatchStageType.Settle;
				RegisterTransition(key, list);
			}
			else
			{
				DiceGameMatchStageType key2 = item.Key;
				int num2 = 5;
				List<DiceGameMatchStageType> list2 = new List<DiceGameMatchStageType>(num2);
				CollectionsMarshal.SetCount(list2, num2);
				Span<DiceGameMatchStageType> span = CollectionsMarshal.AsSpan(list2);
				int num = 0;
				span[num] = DiceGameMatchStageType.Init;
				num++;
				span[num] = DiceGameMatchStageType.Roll;
				num++;
				span[num] = DiceGameMatchStageType.Select;
				num++;
				span[num] = DiceGameMatchStageType.Decide;
				num++;
				span[num] = DiceGameMatchStageType.Settle;
				RegisterTransition(key2, list2);
			}
		}
	}

	internal DiceGameMatchStageBase GetStage(DiceGameMatchStageType type)
	{
		if (!StateMap.TryGetValue(type, out var value))
		{
			throw new ArgumentOutOfRangeException("type");
		}
		return value;
	}

	internal DiceGameMatchInitStage GetInitStage()
	{
		return (DiceGameMatchInitStage)GetStage(DiceGameMatchStageType.Init);
	}

	internal DiceGameSettleStage GetSettleStage()
	{
		return (DiceGameSettleStage)GetStage(DiceGameMatchStageType.Settle);
	}

	internal DiceGameActionExecutor GetExecutor(DiceGameMatchStageType type)
	{
		return GetStage(type).Executor;
	}

	internal int GetPendingProtocolCount()
	{
		int num = PendingProtocols.Count;
		if (Dispatching || HasActiveResources())
		{
			num++;
		}
		return num;
	}

	internal bool IsBusy()
	{
		if (!Dispatching && PendingProtocols.Count <= 0)
		{
			return HasActiveResources();
		}
		return true;
	}

	internal bool IsSelectPreviewBusy()
	{
		if (!IsBusy())
		{
			return false;
		}
		if (CurrentDispatchStageType.HasValue && CurrentDispatchStageType.Value != DiceGameMatchStageType.Select)
		{
			return false;
		}
		foreach (var pendingProtocol in PendingProtocols)
		{
			if (pendingProtocol.Type != DiceGameMatchStageType.Select)
			{
				return false;
			}
		}
		foreach (KeyValuePair<DiceGameMatchStageType, DiceGameMatchStageBase> item in StateMap)
		{
			if (item.Key != DiceGameMatchStageType.Select && item.Value.IsBusy())
			{
				return false;
			}
		}
		bool flag = GetStage(DiceGameMatchStageType.Select).IsBusy();
		return (CurrentDispatchStageType == DiceGameMatchStageType.Select || PendingProtocols.Count > 0) | flag;
	}

	internal UniTask DispatchAsync(DiceGameMatchStageType type, IReadOnlyList<DiceGameMatchActionMsg> actions, int generation, IMessage? protocol = null)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		GetStage(type);
		if (protocol != null && (!(protocol is DiceGameMatchRollResponse) || type != DiceGameMatchStageType.Roll) && (!(protocol is DiceGameMatchSelectDiceResponse) || type != DiceGameMatchStageType.Select) && (!(protocol is DiceGameMatchDecideResponse) || type != DiceGameMatchStageType.Decide))
		{
			throw new ArgumentException("Protocol does not belong to the selected stage.", "protocol");
		}
		UniTaskCompletionSource val = new UniTaskCompletionSource();
		DiceGameMatchRollResponse val2 = (DiceGameMatchRollResponse)(object)((protocol is DiceGameMatchRollResponse) ? protocol : null);
		IMessage val5;
		if (val2 == null)
		{
			DiceGameMatchSelectDiceResponse val3 = (DiceGameMatchSelectDiceResponse)(object)((protocol is DiceGameMatchSelectDiceResponse) ? protocol : null);
			if (val3 == null)
			{
				DiceGameMatchDecideResponse val4 = (DiceGameMatchDecideResponse)(object)((protocol is DiceGameMatchDecideResponse) ? protocol : null);
				if (val4 == null)
				{
					if (protocol != null)
					{
						throw new ArgumentException("Unsupported stage protocol.", "protocol");
					}
					val5 = null;
				}
				else
				{
					val5 = (IMessage)(object)val4.Clone();
				}
			}
			else
			{
				val5 = (IMessage)(object)val3.Clone();
			}
		}
		else
		{
			val5 = (IMessage)(object)val2.Clone();
		}
		IMessage val6 = val5;
		DiceGameMatchRollResponse val7 = (DiceGameMatchRollResponse)(object)((val6 is DiceGameMatchRollResponse) ? val6 : null);
		IReadOnlyList<DiceGameMatchActionMsg> item;
		if (val7 != null)
		{
			item = (IReadOnlyList<DiceGameMatchActionMsg>)val7.Actions;
		}
		else
		{
			DiceGameMatchSelectDiceResponse val8 = (DiceGameMatchSelectDiceResponse)(object)((val6 is DiceGameMatchSelectDiceResponse) ? val6 : null);
			if (val8 != null)
			{
				item = (IReadOnlyList<DiceGameMatchActionMsg>)val8.Actions;
			}
			else
			{
				DiceGameMatchDecideResponse val9 = (DiceGameMatchDecideResponse)(object)((val6 is DiceGameMatchDecideResponse) ? val6 : null);
				if (val9 != null)
				{
					item = (IReadOnlyList<DiceGameMatchActionMsg>)val9.Actions;
				}
				else
				{
					List<DiceGameMatchActionMsg> list = new List<DiceGameMatchActionMsg>(actions.Count);
					foreach (DiceGameMatchActionMsg action in actions)
					{
						list.Add((action != null) ? action.Clone() : null);
					}
					item = list;
				}
			}
		}
		PendingProtocols.Enqueue((type, item, generation, null, val6, val));
		Pump();
		return val.Task;
	}

	internal UniTask DispatchStageOperationAsync(DiceGameMatchStageType type, Func<UniTask> operation, int generation)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		GetStage(type);
		UniTaskCompletionSource val = new UniTaskCompletionSource();
		PendingProtocols.Enqueue((type, new List<DiceGameMatchActionMsg>(), generation, operation, null, val));
		Pump();
		return val.Task;
	}

	internal void CancelAll()
	{
		CancellationVersion++;
		ResetDicePhase();
		CurrentDispatchStageType = null;
		Faulted = false;
		while (PendingProtocols.Count > 0)
		{
			PendingProtocols.Dequeue().Completion.TrySetCanceled(default(CancellationToken));
		}
		foreach (DiceGameMatchStageBase value in StateMap.Values)
		{
			value.Cancel();
		}
	}

	private bool HasActiveResources()
	{
		foreach (DiceGameMatchStageBase value in StateMap.Values)
		{
			if (value.IsBusy())
			{
				return true;
			}
		}
		return false;
	}

	private void Pump()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!Dispatching && !Faulted && !HasActiveResources() && PendingProtocols.Count != 0)
		{
			Dispatching = true;
			DispatchStartedCallback?.Invoke(this);
			UniTaskExtensions.Forget(DispatchPendingAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CDispatchPendingAsync_003Ed__39))]
	private UniTask DispatchPendingAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDispatchPendingAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDispatchPendingAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnStageIdle()
	{
		if (!Dispatching && !HasActiveResources())
		{
			Pump();
			if (!IsBusy())
			{
				IdleCallback?.Invoke(this);
			}
		}
	}
}
