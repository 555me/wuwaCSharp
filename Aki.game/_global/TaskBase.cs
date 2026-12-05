using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public abstract class TaskBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TaskBase _003C_003E4__this;

		private bool _003CrunResult_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TaskBase taskBase = _003C_003E4__this;
			bool result2;
			try
			{
				if (num != 0)
				{
					_003CrunResult_003E5__2 = false;
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = taskBase.OnRun().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__20>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					_003CrunResult_003E5__2 = result;
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Name", taskBase.Name);
					buffer[1] = ("error", ex?.ToString() ?? "");
					instance.Error((ELogModule)81, (ELogAuthor)3, "TaskBase:Run执行异常", (ReadOnlySpan<(string, object)>)buffer);
				}
				finally
				{
					if (num < 0)
					{
						taskBase.OnExit();
						taskBase.TaskPromise.TrySetResult(_003CrunResult_003E5__2);
					}
				}
				result2 = _003CrunResult_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	protected readonly TaskInterruptOptions InterruptOptions;

	public bool Interrupted;

	protected string? LogPrefix = "";

	protected Func<bool>? InitHandle;

	protected Action<bool>? FinishedCallback;

	private readonly UniTaskCompletionSource<bool> TaskPromise;

	public string Name { get; }

	public ETaskPriority InterruptPriority => InterruptOptions.Priority;

	public bool Interruptible => InterruptOptions.Interruptible;

	public UniTask<bool> Promise
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return TaskPromise.Task;
		}
	}

	public TaskBase(string name, Func<bool>? initHandle = null, Action<bool>? finishedCallback = null, TaskInterruptOptions? interruptOptions = null)
	{
		Name = name;
		InitHandle = initHandle;
		FinishedCallback = finishedCallback;
		InterruptOptions = interruptOptions ?? new TaskInterruptOptions();
		TaskPromise = new UniTaskCompletionSource<bool>();
	}

	public void SetLogPrefix(string? logPrefix = null)
	{
		LogPrefix = logPrefix;
	}

	public void RequestInterrupt()
	{
		if (!Interrupted)
		{
			Interrupted = true;
			Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskBase:请求打断", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
			OnInterrupt();
		}
	}

	protected virtual void OnInterrupt()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskBase:执行打断收尾", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
		InterruptOptions.OnInterrupt?.Invoke();
	}

	public bool Init()
	{
		if (InitHandle != null && !InitHandle())
		{
			return false;
		}
		return OnInit();
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__20))]
	public UniTask<bool> Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract UniTask<bool> OnRun();

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual void OnExit()
	{
	}
}
