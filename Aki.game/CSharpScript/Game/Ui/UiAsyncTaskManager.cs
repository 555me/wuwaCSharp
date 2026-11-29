using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class UiAsyncTaskManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunTask_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiAsyncTaskManager _003C_003E4__this;

		public UiAsyncTask task;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiAsyncTaskManager uiAsyncTaskManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (uiAsyncTaskManager.TaskQueueMap == null)
					{
						uiAsyncTaskManager.TaskQueueMap = new Dictionary<string, UiAsyncTaskQueue>();
					}
					string name = task.Name;
					if (!uiAsyncTaskManager.TaskQueueMap.TryGetValue(name, out UiAsyncTaskQueue value))
					{
						value = new UiAsyncTaskQueue();
						uiAsyncTaskManager.TaskQueueMap[name] = value;
					}
					value.EnQueue(task);
					value.ProcessQueue();
					val = task.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunTask_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private Dictionary<string, UiAsyncTaskQueue> TaskQueueMap;

	[AsyncStateMachine(typeof(_003CRunTask_003Ed__1))]
	public UniTask<bool> RunTask(UiAsyncTask task)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunTask_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunTask_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CancelAllTask()
	{
		if (TaskQueueMap == null || TaskQueueMap.Count == 0)
		{
			return;
		}
		foreach (UiAsyncTaskQueue value in TaskQueueMap.Values)
		{
			value.Cancel();
		}
		TaskQueueMap.Clear();
	}

	public void CancelPendingByName(string name)
	{
		if (TaskQueueMap.TryGetValue(name, out UiAsyncTaskQueue value))
		{
			value.CancelPending();
		}
	}

	public void LogInfo(string? key)
	{
	}
}
