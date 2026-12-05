using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.NetworkDetection;

public static class NetworkDetectionPingMgr
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBatchPing_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IBatchPingResult> _003C_003Et__builder;

		public string url;

		public int timeOut;

		public int times;

		private List<IPingResult> _003CresultList_003E5__2;

		private int _003Ci_003E5__3;

		private Awaiter<IPingResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IBatchPingResult batchPingResult;
			try
			{
				if (num != 0)
				{
					_003CresultList_003E5__2 = new List<IPingResult>();
					_003Ci_003E5__3 = 0;
					goto IL_00aa;
				}
				Awaiter<IPingResult> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0084;
				IL_0084:
				IPingResult result = val.GetResult();
				_003CresultList_003E5__2.Add(result);
				int num2 = _003Ci_003E5__3 + 1;
				_003Ci_003E5__3 = num2;
				goto IL_00aa;
				IL_00aa:
				if (_003Ci_003E5__3 < times)
				{
					val = PingAsync(url, timeOut).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPingResult>, _003CBatchPing_003Ed__0>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				batchPingResult = GetBatchPingResult(_003CresultList_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CresultList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CresultList_003E5__2 = null;
			_003C_003Et__builder.SetResult(batchPingResult);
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
	private struct _003CPingAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IPingResult> _003C_003Et__builder;

		public string url;

		public int timeOut;

		private Awaiter<IPingResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IPingResult result;
			try
			{
				UniTaskCompletionSource<IPingResult> tcs;
				Awaiter<IPingResult> val2;
				if (num != 0)
				{
					tcs = new UniTaskCompletionSource<IPingResult>();
					FPingCallExDelegate val = DelegateUtils.ToManualReleaseDelegate<FPingCallExDelegate>((Delegate)new Action<string, float, int>(PingCallBack));
					UKuroStaticLibrary.IcmpPing(url, (float)timeOut, ref val);
					val2 = tcs.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPingResult>, _003CPingAsync_003Ed__1>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val2.GetResult();
				void PingCallBack(string ipAddress, float time, int responseState)
				{
					tcs.TrySetResult(new IPingResult
					{
						IpAddress = ipAddress,
						Time = time,
						ResponseState = responseState
					});
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<string, float, int>(PingCallBack));
				}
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

	[AsyncStateMachine(typeof(_003CBatchPing_003Ed__0))]
	public static UniTask<IBatchPingResult> BatchPing(string url, int timeOut, int times)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBatchPing_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IBatchPingResult>.Create();
		obj.url = url;
		obj.timeOut = timeOut;
		obj.times = times;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBatchPing_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPingAsync_003Ed__1))]
	public static UniTask<IPingResult> PingAsync(string url, int timeOut)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPingAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IPingResult>.Create();
		obj.url = url;
		obj.timeOut = timeOut;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPingAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static IBatchPingResult GetBatchPingResult(List<IPingResult> resultList)
	{
		IBatchPingResult batchPingResult = new IBatchPingResult
		{
			Min = 0f,
			Max = 0f,
			Avg = 0f,
			Loss = 0f
		};
		if (resultList.Count <= 0)
		{
			return batchPingResult;
		}
		float num = 0f;
		int num2 = 0;
		int num3 = 0;
		foreach (IPingResult result in resultList)
		{
			if (result.ResponseState == 0)
			{
				num += result.Time;
				num2++;
				batchPingResult.Min = ((batchPingResult.Min == 0f) ? result.Time : Math.Min(batchPingResult.Min, result.Time));
				batchPingResult.Max = Math.Min(batchPingResult.Max, result.Time);
			}
			else
			{
				num3++;
			}
		}
		batchPingResult.Avg = ((num2 == 0) ? 0f : (num / (float)num2));
		batchPingResult.Loss = (float)num3 / (float)resultList.Count;
		return batchPingResult;
	}
}
