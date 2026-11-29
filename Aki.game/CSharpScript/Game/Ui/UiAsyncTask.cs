using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class UiAsyncTask(string name, Func<UniTask> runHandle, Action? onTaskCancel = null)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiAsyncTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiAsyncTask uiAsyncTask = _003C_003E4__this;
			try
			{
				if (num == 0 || uiAsyncTask.StatusInternal == EUiAsyncTaskStatus.Pending)
				{
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							uiAsyncTask.StatusInternal = EUiAsyncTaskStatus.Running;
							UniTask val = uiAsyncTask.runHandle();
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRun_003Ed__11>(ref val2, ref this);
								return;
							}
						}
						else
						{
							val2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						val2.GetResult();
						if (uiAsyncTask.Canceled)
						{
							uiAsyncTask.StatusInternal = EUiAsyncTaskStatus.Canceled;
							uiAsyncTask.TaskPromise.SetResult(false);
						}
						else
						{
							uiAsyncTask.StatusInternal = EUiAsyncTaskStatus.Completed;
							uiAsyncTask.TaskPromise.SetResult(true);
						}
					}
					catch (Exception)
					{
						uiAsyncTask.StatusInternal = EUiAsyncTaskStatus.Failed;
						uiAsyncTask.TaskPromise.SetResult(false);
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

	private EUiAsyncTaskStatus StatusInternal;

	private bool Canceled;

	private readonly CustomPromise<bool> TaskPromise = new CustomPromise<bool>();

	public readonly string Name = name;

	public UniTask<bool> Promise
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return TaskPromise.Promise;
		}
	}

	public EUiAsyncTaskStatus Status => StatusInternal;

	[AsyncStateMachine(typeof(_003CRun_003Ed__11))]
	public UniTask Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Cancel()
	{
		if (StatusInternal == EUiAsyncTaskStatus.Pending || StatusInternal == EUiAsyncTaskStatus.Running)
		{
			Canceled = true;
			onTaskCancel?.Invoke();
			_ = StatusInternal;
		}
	}
}
