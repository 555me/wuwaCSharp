using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class TaskSystem : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TaskSystem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TaskSystem taskSystem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				}
				if (taskSystem.InitState)
				{
					if (taskSystem.Running)
					{
						Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:已在执行,本次Run视为抢占请求", default(ReadOnlySpan<(string, object)>));
						taskSystem.TryInterruptCurrent();
						val = taskSystem.RunPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_00d3;
					}
					Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:启动新一轮执行", default(ReadOnlySpan<(string, object)>));
					taskSystem.Running = true;
					taskSystem.RunPromise = new CustomPromise<bool>();
					val = taskSystem.RunInternal().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0166;
				}
				Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:Run未初始化,直接返回", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_0166:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00d3:
				result = val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunInternal_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TaskSystem _003C_003E4__this;

		private bool _003CcompletedNormally_003E5__2;

		private TaskBase _003Ctask_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TaskSystem taskSystem = _003C_003E4__this;
			bool result2;
			try
			{
				if ((uint)num > 1u)
				{
					Log.Instance.Info((ELogModule)81, (ELogAuthor)3, "TaskSystem:开始", new ReadOnlySpan<(string, object)>(("Task个数", (object)taskSystem.QueuedSize)));
					_003CcompletedNormally_003E5__2 = false;
				}
				try
				{
					Awaiter val;
					if (num != 0)
					{
						if (num != 1)
						{
							goto IL_0328;
						}
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0311;
					}
					Awaiter<bool> val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0160;
					IL_0160:
					bool result = val2.GetResult();
					taskSystem.CurrentTask = null;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Name", _003Ctask_003E5__3.Name);
					buffer[1] = ("Result", result);
					buffer[2] = ("剩余Task个数", taskSystem.QueuedSize);
					instance.Info((ELogModule)81, (ELogAuthor)3, "TaskSystem:执行Task后", (ReadOnlySpan<(string, object)>)buffer);
					if (taskSystem.InitState)
					{
						_003Ctask_003E5__3 = null;
						goto IL_0203;
					}
					goto IL_0214;
					IL_0214:
					if (taskSystem.InitState)
					{
						if (taskSystem.IncomingQueue.Size > 0)
						{
							if (++taskSystem.SelfFeedStreak >= 100)
							{
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
								buffer2[0] = ("SelfFeedStreak", taskSystem.SelfFeedStreak);
								buffer2[1] = ("剩余Task个数", taskSystem.IncomingQueue.Size);
								instance2.Error((ELogModule)81, (ELogAuthor)3, "TaskSystem:疑似无限自喂Task,让出一帧打破同帧死循环", (ReadOnlySpan<(string, object)>)buffer2);
								UniTask val3 = taskSystem.YieldFrame();
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunInternal_003Ed__26>(ref val, ref this);
									return;
								}
								goto IL_0311;
							}
						}
						else
						{
							taskSystem.SelfFeedStreak = 0;
						}
						goto IL_0328;
					}
					goto IL_0339;
					IL_0339:
					_003CcompletedNormally_003E5__2 = true;
					goto end_IL_0049;
					IL_0328:
					if (taskSystem.IncomingQueue.Size > 0)
					{
						taskSystem.SwapBuffers();
						goto IL_0203;
					}
					goto IL_0339;
					IL_0311:
					val.GetResult();
					taskSystem.SelfFeedStreak = 0;
					goto IL_0328;
					IL_0203:
					if (taskSystem.DrainBuffer.Size > 0)
					{
						_003Ctask_003E5__3 = taskSystem.DrainBuffer.Pop();
						taskSystem.DecreaseQueuedCount(_003Ctask_003E5__3.InterruptPriority);
						taskSystem.CurrentTask = _003Ctask_003E5__3;
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("Name", _003Ctask_003E5__3.Name);
						buffer3[1] = ("剩余Task个数", taskSystem.QueuedSize);
						instance3.Info((ELogModule)81, (ELogAuthor)3, "TaskSystem:执行Task前", (ReadOnlySpan<(string, object)>)buffer3);
						UniTask<bool> val4 = _003Ctask_003E5__3.Run();
						taskSystem.TryInterruptCurrent();
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunInternal_003Ed__26>(ref val2, ref this);
							return;
						}
						goto IL_0160;
					}
					goto IL_0214;
					end_IL_0049:;
				}
				finally
				{
					if (num < 0)
					{
						taskSystem.CurrentTask = null;
						taskSystem.Running = false;
						if (!_003CcompletedNormally_003E5__2)
						{
							taskSystem.RunPromise.SetResult(false);
						}
					}
				}
				if (!taskSystem.InitState)
				{
					Log.Instance.Info((ELogModule)81, (ELogAuthor)3, "TaskSystem:结束", new ReadOnlySpan<(string, object)>(("InitState", (object)taskSystem.InitState)));
					taskSystem.RunPromise.SetResult(false);
					taskSystem.ClearInternal();
					result2 = false;
				}
				else
				{
					Log.Instance.Info((ELogModule)81, (ELogAuthor)3, "TaskSystem:结束", default(ReadOnlySpan<(string, object)>));
					taskSystem.RunPromise.SetResult(true);
					taskSystem.ClearInternal();
					result2 = true;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CYieldFrame_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:让出一帧打破自喂", default(ReadOnlySpan<(string, object)>));
					CustomPromise<bool> waiter = new CustomPromise<bool>();
					TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
					{
						waiter.SetResult(true);
					}), (Stat)null, "TaskSystem.SelfFeedYield");
					val = waiter.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CYieldFrame_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private const int SELF_FEED_STREAK_THRESHOLD = 100;

	private Queue<TaskBase> IncomingQueue = new Queue<TaskBase>(4);

	private Queue<TaskBase> DrainBuffer = new Queue<TaskBase>(4);

	private TaskBase? CurrentTask;

	private readonly Dictionary<ETaskPriority, int> QueuedTaskCountsByInterruptPriority = new Dictionary<ETaskPriority, int>();

	private int SelfFeedStreak;

	public bool HasLoadingTask;

	public bool Running;

	private CustomPromise<bool>? RunPromise;

	private bool InitState;

	private static TaskSystem? _instance;

	public Nullable Promise
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return RunPromise?.Promise;
		}
	}

	private int HighestQueuedInterruptPriority
	{
		get
		{
			for (ETaskPriority eTaskPriority = ETaskPriority.High; eTaskPriority >= ETaskPriority.Normal; eTaskPriority--)
			{
				if (((QueuedTaskCountsByInterruptPriority.TryGetValue(eTaskPriority, out var value) && value != 0) ? 1 : 0) > (false ? 1 : 0))
				{
					return (int)eTaskPriority;
				}
			}
			return -1;
		}
	}

	private int QueuedSize => IncomingQueue.Size + DrainBuffer.Size;

	public static TaskSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TaskSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Initialize()
	{
		InitState = true;
		return true;
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__13))]
	public UniTask<bool> Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddTask(TaskBase task)
	{
		if (InitState)
		{
			if (!task.Init())
			{
				Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:Task初始化失败,不入队", new ReadOnlySpan<(string, object)>(("Name", (object)task.Name)));
				return;
			}
			IncomingQueue.Push(task);
			IncreaseQueuedCount(task.InterruptPriority);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Name", task.Name);
			buffer[1] = ("InterruptPriority", task.InterruptPriority);
			buffer[2] = ("剩余Task个数", QueuedSize);
			instance.Info((ELogModule)81, (ELogAuthor)3, "TaskSystem:入队Task", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void Clear()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:Clear", default(ReadOnlySpan<(string, object)>));
		InitState = false;
		ClearInternal();
	}

	private void ClearInternal()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:清理内部状态", new ReadOnlySpan<(string, object)>(("剩余Task个数", (object)QueuedSize)));
		IncomingQueue.Clear();
		DrainBuffer.Clear();
		QueuedTaskCountsByInterruptPriority.Clear();
		CurrentTask = null;
		SelfFeedStreak = 0;
		HasLoadingTask = false;
		Running = false;
	}

	private void IncreaseQueuedCount(ETaskPriority priority)
	{
		int num = (QueuedTaskCountsByInterruptPriority.TryGetValue(priority, out var value) ? value : 0);
		QueuedTaskCountsByInterruptPriority[priority] = num + 1;
	}

	private void DecreaseQueuedCount(ETaskPriority priority)
	{
		int num = (QueuedTaskCountsByInterruptPriority.TryGetValue(priority, out var value) ? value : 0) - 1;
		QueuedTaskCountsByInterruptPriority[priority] = ((num > 0) ? num : 0);
	}

	private void TryInterruptCurrent()
	{
		TaskBase currentTask = CurrentTask;
		if (currentTask != null && currentTask.Interruptible && HighestQueuedInterruptPriority > (int)currentTask.InterruptPriority)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Name", currentTask.Name);
			buffer[1] = ("当前优先级", currentTask.InterruptPriority);
			buffer[2] = ("最高等待优先级", HighestQueuedInterruptPriority);
			instance.Info((ELogModule)81, (ELogAuthor)3, "TaskSystem:打断Task", (ReadOnlySpan<(string, object)>)buffer);
			currentTask.RequestInterrupt();
		}
	}

	private void SwapBuffers()
	{
		Queue<TaskBase> drainBuffer = DrainBuffer;
		DrainBuffer = IncomingQueue;
		IncomingQueue = drainBuffer;
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "TaskSystem:交换缓冲区,开始本轮排空", new ReadOnlySpan<(string, object)>(("本轮任务数", (object)DrainBuffer.Size)));
	}

	[AsyncStateMachine(typeof(_003CYieldFrame_003Ed__25))]
	private UniTask YieldFrame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CYieldFrame_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CYieldFrame_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunInternal_003Ed__26))]
	private UniTask<bool> RunInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunInternal_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunInternal_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TaskSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TaskSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
