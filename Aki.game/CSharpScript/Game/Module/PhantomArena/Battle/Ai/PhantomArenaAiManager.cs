using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class PhantomArenaAiManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAllOperation_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAiManager _003C_003E4__this;

		private NpcAiOperation _003Coperation_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAiManager phantomArenaAiManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0181;
				}
				UniTask val2;
				if (!phantomArenaAiManager.OperationQueue.Empty)
				{
					_003Coperation_003E5__2 = phantomArenaAiManager.OperationQueue.Pop();
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "开始执行Npc操作", new ReadOnlySpan<(string, object)>(("operationName", (object)_003Coperation_003E5__2.GetType().Name)));
					val2 = _003Coperation_003E5__2.ExecuteAiOperation(phantomArenaAiManager.BattleProxy);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAllOperation_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00dc;
				}
				goto end_IL_000e;
				IL_0181:
				val.GetResult();
				goto end_IL_000e;
				IL_00dc:
				val.GetResult();
				Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "完成执行Npc操作", new ReadOnlySpan<(string, object)>(("operationName", (object)_003Coperation_003E5__2.GetType().Name)));
				phantomArenaAiManager.ExecCount++;
				val2 = phantomArenaAiManager.ExecuteAllOperation();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAllOperation_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0181;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Coperation_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Coperation_003E5__2 = null;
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

	private readonly Queue<NpcAiOperation> OperationQueue = new Queue<NpcAiOperation>(4);

	public bool IsClear;

	public int ExecCount;

	protected PhantomArenaBattleProxy BattleProxy { get; private set; }

	public PhantomArenaAiManager(PhantomArenaBattleProxy battleProxy)
	{
		BattleProxy = battleProxy;
	}

	public void SetOperationList(List<NpcAiOperation> operationList)
	{
		foreach (NpcAiOperation operation in operationList)
		{
			OperationQueue.Push(operation);
		}
		ExecCount = 0;
	}

	[AsyncStateMachine(typeof(_003CExecuteAllOperation_003Ed__9))]
	public UniTask ExecuteAllOperation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAllOperation_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAllOperation_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearAllOperation()
	{
		OperationQueue.Clear();
	}

	public void Clear()
	{
		OperationQueue.Clear();
		IsClear = true;
	}
}
