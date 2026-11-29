using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class DangoDungeonCommandQueue
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoDungeonCommandQueue _003C_003E4__this;

		private double _003CstartTime_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoDungeonCommandQueue dangoDungeonCommandQueue = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0015;
				}
				goto IL_0125;
				IL_0015:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						_003CstartTime_003E5__2 = KuroTime.GetMicroseconds64();
						dangoDungeonCommandQueue.CurCommand = dangoDungeonCommandQueue.CommandQueue.Pop();
						if (dangoDungeonCommandQueue.CurCommand.ActionIndex > 0)
						{
							dangoDungeonCommandQueue.CurCommandActionIndex = dangoDungeonCommandQueue.CurCommand.ActionIndex;
						}
						UniTask val = dangoDungeonCommandQueue.CurCommand.Execute();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__10>(ref val2, ref this);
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
					double microseconds = KuroTime.GetMicroseconds64();
					dangoDungeonCommandQueue.TotalTime += microseconds - _003CstartTime_003E5__2;
					dangoDungeonCommandQueue.RecordCommandExecuteTime(dangoDungeonCommandQueue.CurCommand.CommandType, microseconds - _003CstartTime_003E5__2);
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)243, (ELogAuthor)59, "DangoDungeonCommandQueue Execute异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
				goto IL_0125;
				IL_0125:
				if (dangoDungeonCommandQueue.CommandQueue.Size > 0 && !dangoDungeonCommandQueue.IsAborted)
				{
					goto IL_0015;
				}
				dangoDungeonCommandQueue.PrintStatsInfo();
				dangoDungeonCommandQueue.OnEnd(dangoDungeonCommandQueue.IsAborted);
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

	public int CurCommandActionIndex;

	private bool IsAborted;

	private Queue<IDangoDungeonCommand> CommandQueue = new Queue<IDangoDungeonCommand>(4);

	private Action<bool>? OnCommandQueueEndCallBack;

	private readonly Dictionary<ERacingBetsCommandType, IDangoDungeonCommandStats> Stats = new Dictionary<ERacingBetsCommandType, IDangoDungeonCommandStats>();

	private IDangoDungeonCommand? CurCommand;

	private double TotalTime;

	public void Init()
	{
		Reset();
	}

	public void AddCommand(IDangoDungeonCommand command)
	{
		if (!IsAborted)
		{
			CommandQueue.Push(command);
		}
	}

	public void Abort()
	{
		if (CurCommand != null)
		{
			CurCommand.IsAborted = true;
		}
		IsAborted = true;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__10))]
	public UniTask Execute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecordCommandExecuteTime(ERacingBetsCommandType commandType, double time)
	{
	}

	private void PrintStatsInfo()
	{
	}

	public void OnEnd(bool isAborted)
	{
		OnCommandQueueEndCallBack?.Invoke(isAborted);
		Reset();
	}

	private void Reset()
	{
		TotalTime = 0.0;
		CurCommandActionIndex = 0;
		Stats.Clear();
		IsAborted = false;
		CommandQueue.Clear();
		OnCommandQueueEndCallBack = null;
	}

	public void BindCommandQueueEndCallBack(Action<bool> callBack)
	{
		OnCommandQueueEndCallBack = callBack;
	}
}
