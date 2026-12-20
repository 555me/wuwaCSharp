using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Login;

public class LoginGateWayBatchDetection
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginGateWayBatchDetection _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginGateWayBatchDetection CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals11.TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						if (!CS_0024_003C_003E8__locals11.HasSuccessDetection())
						{
							CS_0024_003C_003E8__locals11.Result = ELoginGateWayBatchDetection.Timeout;
						}
					}), (float)CS_0024_003C_003E8__locals11.TimeoutMs, (Stat)null, (string)null, true, 1f);
					List<UniTask> list = new List<UniTask>();
					List<LoginGateWayDetection>.Enumerator enumerator = CS_0024_003C_003E8__locals11.Detections.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LoginGateWayDetection current = enumerator.Current;
							list.Add(current.Start());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__5>(ref val2, ref this);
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
				if (CS_0024_003C_003E8__locals11.Result == ELoginGateWayBatchDetection.Timeout)
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)64, "[登录网关]->网关批量检测超时", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					CS_0024_003C_003E8__locals11.CancelTimeoutHandle();
					CS_0024_003C_003E8__locals11.Result = ELoginGateWayBatchDetection.Fail;
					List<LoginGateWayDetection>.Enumerator enumerator = CS_0024_003C_003E8__locals11.Detections.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.IsSuccess)
							{
								CS_0024_003C_003E8__locals11.Result = ELoginGateWayBatchDetection.Success;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					CS_0024_003C_003E8__locals11.PrintResult();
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

	private readonly int TimeoutMs;

	private readonly List<LoginGateWayDetection> Detections = new List<LoginGateWayDetection>();

	private TimerHandle? TimeoutHandle;

	private ELoginGateWayBatchDetection Result;

	public LoginGateWayBatchDetection(List<LoginGateWayDetection> detections, int timeoutMs)
	{
		Detections = detections;
		TimeoutMs = timeoutMs;
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__5))]
	public UniTask Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PrintResult()
	{
		List<LoginGateWayDetection> list = new List<LoginGateWayDetection>(Detections);
		list.Sort((LoginGateWayDetection a, LoginGateWayDetection b) => a.AvgLatencyMs.CompareTo(b.AvgLatencyMs));
		StringBuilder stringBuilder = new StringBuilder();
		foreach (LoginGateWayDetection item in list)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 4, stringBuilder2);
			handler.AppendLiteral("IP:");
			handler.AppendFormatted(item.Host);
			handler.AppendLiteral(":");
			handler.AppendFormatted(item.Port);
			handler.AppendLiteral(" Latency:");
			handler.AppendFormatted(item.AvgLatencyMs);
			handler.AppendLiteral(" IsSuccess:");
			handler.AppendFormatted(item.IsSuccess);
			stringBuilder2.AppendLine(ref handler);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("测速结果", Result);
		buffer[1] = ("测速详情:", stringBuilder);
		instance.Info((ELogModule)57, (ELogAuthor)64, "[登录网关]->网关批量检测完成, 结果: ", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void Stop()
	{
		foreach (LoginGateWayDetection detection in Detections)
		{
			detection.Stop();
		}
	}

	private void CancelTimeoutHandle()
	{
		if (TimeoutHandle != null)
		{
			TimerSystem.Instance.Remove(TimeoutHandle);
			TimeoutHandle = null;
		}
	}

	public LoginGateWayDetection[]? PickSuccessAndSortByLatency()
	{
		if (Result == ELoginGateWayBatchDetection.Fail)
		{
			return null;
		}
		if (Result == ELoginGateWayBatchDetection.Timeout)
		{
			return null;
		}
		List<LoginGateWayDetection> list = new List<LoginGateWayDetection>();
		foreach (LoginGateWayDetection detection in Detections)
		{
			if (detection.IsSuccess)
			{
				list.Add(detection);
			}
		}
		list.Sort((LoginGateWayDetection a, LoginGateWayDetection b) => a.AvgLatencyMs.CompareTo(b.AvgLatencyMs));
		return list.ToArray();
	}

	public ELoginGateWayBatchDetection GetResult()
	{
		return Result;
	}

	public bool IsTimeOut()
	{
		return Result == ELoginGateWayBatchDetection.Timeout;
	}

	private bool HasSuccessDetection()
	{
		foreach (LoginGateWayDetection detection in Detections)
		{
			if (detection.IsSuccess)
			{
				return true;
			}
		}
		return false;
	}
}
