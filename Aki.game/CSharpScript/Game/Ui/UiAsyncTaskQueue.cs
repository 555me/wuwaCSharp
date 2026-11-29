using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class UiAsyncTaskQueue
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CProcessQueue_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiAsyncTaskQueue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiAsyncTaskQueue uiAsyncTaskQueue = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				if (!uiAsyncTaskQueue.Canceled && !uiAsyncTaskQueue.IsProcessing && uiAsyncTaskQueue.TaskQueue != null && uiAsyncTaskQueue.TaskQueue.Size != 0)
				{
					uiAsyncTaskQueue.IsProcessing = true;
					goto IL_00ca;
				}
				goto end_IL_000e;
				IL_00bc:
				val.GetResult();
				uiAsyncTaskQueue.CurrentRunningTask = null;
				goto IL_00ca;
				IL_00ca:
				while (true)
				{
					if (uiAsyncTaskQueue.TaskQueue.Size > 0)
					{
						uiAsyncTaskQueue.CurrentRunningTask = uiAsyncTaskQueue.TaskQueue.Pop();
						if (uiAsyncTaskQueue.CurrentRunningTask == null)
						{
							continue;
						}
						UniTask val2 = uiAsyncTaskQueue.CurrentRunningTask.Run();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessQueue_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_00bc;
					}
					uiAsyncTaskQueue.IsProcessing = false;
					break;
				}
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

	public Queue<UiAsyncTask>? TaskQueue;

	private bool IsProcessing;

	private bool Canceled;

	private UiAsyncTask? CurrentRunningTask;

	public void EnQueue(UiAsyncTask task)
	{
		if (TaskQueue == null)
		{
			TaskQueue = new Queue<UiAsyncTask>(4);
		}
		TaskQueue.Push(task);
	}

	[AsyncStateMachine(typeof(_003CProcessQueue_003Ed__5))]
	public UniTask ProcessQueue()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessQueue_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessQueue_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Cancel()
	{
		Canceled = true;
		CurrentRunningTask?.Cancel();
		if (TaskQueue != null)
		{
			for (int i = 0; i < TaskQueue.Size; i++)
			{
				TaskQueue.Get(i)?.Cancel();
			}
			TaskQueue.Clear();
		}
	}

	public void CancelPending()
	{
		if (TaskQueue != null)
		{
			for (int i = 0; i < TaskQueue.Size; i++)
			{
				TaskQueue.Get(i)?.Cancel();
			}
			TaskQueue.Clear();
		}
	}
}
