using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Process;

public class PhantomArenaProcessManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleStateList_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaProcessManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaProcessManager phantomArenaProcessManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (phantomArenaProcessManager.PendingList.Count != 0)
					{
						EPlayingCardProcessState ePlayingCardProcessState = phantomArenaProcessManager.PendingList[0];
						phantomArenaProcessManager.PendingList.RemoveAt(0);
						if (phantomArenaProcessManager.StateParentMap.TryGetValue(ePlayingCardProcessState, out List<EPlayingCardProcessState> value) && !value.Contains(phantomArenaProcessManager.StateInternal))
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("当前状态", phantomArenaProcessManager.StateInternal);
							buffer[1] = ("设置状态", ePlayingCardProcessState);
							instance.Info((ELogModule)269, (ELogAuthor)10, "设置状态不允许", (ReadOnlySpan<(string, object)>)buffer);
							val2 = phantomArenaProcessManager.HandleStateList();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleStateList_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_012f;
						}
						phantomArenaProcessManager.IsInPending = true;
						phantomArenaProcessManager.StateInternal = ePlayingCardProcessState;
						Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "状态流程", new ReadOnlySpan<(string, object)>(("设置状态", (object)ePlayingCardProcessState)));
						if (phantomArenaProcessManager.StateMap.TryGetValue(ePlayingCardProcessState, out Func<UniTask> value2))
						{
							val2 = value2();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleStateList_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_01e4;
						}
						goto IL_01eb;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e4;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01eb:
					phantomArenaProcessManager.IsInPending = false;
					val2 = phantomArenaProcessManager.HandleStateList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleStateList_003Ed__16>(ref val, ref this);
						return;
					}
					break;
					IL_012f:
					val.GetResult();
					goto end_IL_000e;
					IL_01e4:
					val.GetResult();
					goto IL_01eb;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetStateAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaProcessManager _003C_003E4__this;

		public EPlayingCardProcessState state;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaProcessManager phantomArenaProcessManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (!phantomArenaProcessManager.IsClear)
				{
					phantomArenaProcessManager.PendingList.Add(state);
					if (!phantomArenaProcessManager.IsInPending)
					{
						UniTask val2 = phantomArenaProcessManager.HandleStateList();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetStateAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
				}
				goto end_IL_000e;
				IL_008d:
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

	private readonly Dictionary<EPlayingCardProcessState, Func<UniTask>> StateMap = new Dictionary<EPlayingCardProcessState, Func<UniTask>>();

	private readonly List<EPlayingCardProcessState> PendingList = new List<EPlayingCardProcessState>();

	private bool IsInPending;

	private bool IsClear;

	private readonly Dictionary<EPlayingCardProcessState, List<EPlayingCardProcessState>> StateParentMap = new Dictionary<EPlayingCardProcessState, List<EPlayingCardProcessState>>
	{
		[EPlayingCardProcessState.OwnChangeCard] = new List<EPlayingCardProcessState> { EPlayingCardProcessState.TimeStart },
		[EPlayingCardProcessState.BothDrawCard] = new List<EPlayingCardProcessState>
		{
			EPlayingCardProcessState.OwnChangeCard,
			EPlayingCardProcessState.TimeStart
		},
		[EPlayingCardProcessState.OpponentTimeStart] = new List<EPlayingCardProcessState> { EPlayingCardProcessState.BothDrawCard },
		[EPlayingCardProcessState.OpponentPlaying] = new List<EPlayingCardProcessState> { EPlayingCardProcessState.OpponentTimeStart },
		[EPlayingCardProcessState.GameOverByOpponent] = new List<EPlayingCardProcessState> { EPlayingCardProcessState.OpponentPlaying },
		[EPlayingCardProcessState.OwnTimeStart] = new List<EPlayingCardProcessState>
		{
			EPlayingCardProcessState.OpponentPlaying,
			EPlayingCardProcessState.GameOverByOpponent
		},
		[EPlayingCardProcessState.ShowOwnCoreCard] = new List<EPlayingCardProcessState> { EPlayingCardProcessState.OwnTimeStart },
		[EPlayingCardProcessState.OwnPlaying] = new List<EPlayingCardProcessState>
		{
			EPlayingCardProcessState.OwnTimeStart,
			EPlayingCardProcessState.ShowOwnCoreCard
		},
		[EPlayingCardProcessState.TimeEnd] = new List<EPlayingCardProcessState> { EPlayingCardProcessState.OwnPlaying },
		[EPlayingCardProcessState.JumpLoading] = new List<EPlayingCardProcessState> { EPlayingCardProcessState.TimeEnd }
	};

	private EPlayingCardProcessState StateInternal;

	protected PhantomArenaBattleProxy Proxy;

	public EPlayingCardProcessState State => StateInternal;

	public bool IsInOwnPlaying => StateInternal == EPlayingCardProcessState.OwnPlaying;

	public bool IsNotInOwnPlaying => StateInternal < EPlayingCardProcessState.OwnPlaying;

	public PhantomArenaProcessManager(PhantomArenaBattleProxy proxy)
	{
		Proxy = proxy;
	}

	public void InitStateMap()
	{
		StateMap[EPlayingCardProcessState.TimeStart] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.ShowTimeStart();
			return UniTask.CompletedTask;
		};
		StateMap[EPlayingCardProcessState.OwnChangeCard] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.ShowOwnChangeCard();
			return UniTask.CompletedTask;
		};
		StateMap[EPlayingCardProcessState.BothDrawCard] = () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Proxy.ShowBothDrawCard();
		};
		StateMap[EPlayingCardProcessState.OpponentTimeStart] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.ShowOpponentStartPanel();
			return UniTask.CompletedTask;
		};
		StateMap[EPlayingCardProcessState.OpponentPlaying] = () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Proxy.StartAiOperation();
		};
		StateMap[EPlayingCardProcessState.GameOverByOpponent] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.ShowGameOver();
			return UniTask.CompletedTask;
		};
		StateMap[EPlayingCardProcessState.OwnTimeStart] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.ShowOwnStartPanel();
			return UniTask.CompletedTask;
		};
		StateMap[EPlayingCardProcessState.ShowOwnCoreCard] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.ShowOwnCoreCard();
			return UniTask.CompletedTask;
		};
		StateMap[EPlayingCardProcessState.OwnPlaying] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.ShowOwnPlaying();
			return UniTask.CompletedTask;
		};
		StateMap[EPlayingCardProcessState.TimeEnd] = () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Proxy.RoundOver();
		};
		StateMap[EPlayingCardProcessState.JumpLoading] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Proxy.JumpLoading();
			return UniTask.CompletedTask;
		};
	}

	[AsyncStateMachine(typeof(_003CSetStateAsync_003Ed__15))]
	private UniTask SetStateAsync(EPlayingCardProcessState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetStateAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetStateAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleStateList_003Ed__16))]
	private UniTask HandleStateList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleStateList_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleStateList_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetState(EPlayingCardProcessState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(SetStateAsync(state));
	}

	public void Clear()
	{
		PendingList.Clear();
		StateMap.Clear();
		IsClear = true;
	}
}
