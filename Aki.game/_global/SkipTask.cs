using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class SkipTask
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncRun_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ESkipTaskFinishType> _003C_003Et__builder;

		public SkipTask _003C_003E4__this;

		public object?[] data;

		private Awaiter<ESkipTaskFinishType> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkipTask skipTask = _003C_003E4__this;
			ESkipTaskFinishType result;
			try
			{
				Awaiter<ESkipTaskFinishType> val;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)219, (ELogAuthor)10, "开始跳转任务", new ReadOnlySpan<(string, object)>(("Name", (object)skipTask.GetType().Name)));
					skipTask.CustomPromise = new CustomPromise<ESkipTaskFinishType>();
					skipTask.Activate(data);
					val = skipTask.CustomPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESkipTaskFinishType>, _003CAsyncRun_003Ed__5>(ref val, ref this);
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

	private bool IsRunning;

	private CustomPromise<ESkipTaskFinishType>? CustomPromise;

	public void Initialize()
	{
		OnAddEvents();
		OnInitialize();
	}

	public void Destroy()
	{
		Deactivate();
		OnDestroyed();
		OnRemoveEvents();
	}

	public void Run(params object?[] data)
	{
		Log.Instance.Info((ELogModule)219, (ELogAuthor)10, "开始跳转任务", new ReadOnlySpan<(string, object)>(("Name", (object)GetType().Name)));
		Activate(data);
	}

	[AsyncStateMachine(typeof(_003CAsyncRun_003Ed__5))]
	public UniTask<ESkipTaskFinishType> AsyncRun(params object?[] data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncRun_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ESkipTaskFinishType>.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncRun_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool GetIsRunning()
	{
		return IsRunning;
	}

	protected void Finish()
	{
		Log.Instance.Info((ELogModule)219, (ELogAuthor)10, "结束跳转任务", new ReadOnlySpan<(string, object)>(("Name", (object)GetType().Name)));
		if (CustomPromise != null)
		{
			CustomPromise.SetResult(ESkipTaskFinishType.Finish);
		}
		OnFinished();
		Deactivate();
	}

	public void Stop()
	{
		Log.Instance.Info((ELogModule)219, (ELogAuthor)10, "停止跳转任务", new ReadOnlySpan<(string, object)>(("Name", (object)GetType().Name)));
		if (CustomPromise != null)
		{
			CustomPromise.SetResult(ESkipTaskFinishType.Stop);
		}
		OnStopped();
		Deactivate();
	}

	private void Activate(params object?[] data)
	{
		IsRunning = true;
		OnRun(data);
	}

	private void Deactivate()
	{
		IsRunning = false;
		CustomPromise = null;
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnRun(params object?[] data)
	{
	}

	protected virtual void OnFinished()
	{
	}

	protected virtual void OnStopped()
	{
	}

	protected virtual void OnDestroyed()
	{
	}

	protected virtual void OnAddEvents()
	{
	}

	protected virtual void OnRemoveEvents()
	{
	}
}
