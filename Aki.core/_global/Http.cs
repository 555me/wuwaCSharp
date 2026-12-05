using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class Http
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HttpResponseData> _003C_003Et__builder;

		public string url;

		public Dictionary<string, string> header;

		public float? timeoutSecs;

		private Awaiter<HttpResponseData> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HttpResponseData result;
			try
			{
				Awaiter<HttpResponseData> val;
				if (num != 0)
				{
					UniTaskCompletionSource<HttpResponseData> resultPromise = new UniTaskCompletionSource<HttpResponseData>();
					Get(url, header, (bool success, int code, string data) =>
					{
						HttpResponseData httpResponseData = new HttpResponseData(success, code, data);
						resultPromise.TrySetResult(httpResponseData);
					}, timeoutSecs);
					val = resultPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HttpResponseData>, _003CGetAsync_003Ed__1>(ref val, ref this);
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

	public static void Get(string url, Dictionary<string, string>? header = null, Action<bool, int, string>? responseCallBack = null, float? timeoutSecs = null)
	{
		TMap<string, string> val = null;
		if (header != null)
		{
			val = new TMap<string, string>();
			foreach (KeyValuePair<string, string> item in header)
			{
				val.Add(item.Key, item.Value);
			}
		}
		else
		{
			val = UKuroHttp.GetDefaultHeader();
		}
		if (responseCallBack == null)
		{
			UKuroHttp.Get(url, ref val, (FHttpResponseHandle)null, timeoutSecs.GetValueOrDefault());
			return;
		}
		Action<bool, int, string> responseInternal = null;
		responseInternal = (bool success, int code, string data) =>
		{
			responseCallBack(success, code, data);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)responseInternal);
		};
		UKuroHttp.Get(url, ref val, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)responseInternal), timeoutSecs.GetValueOrDefault());
	}

	[AsyncStateMachine(typeof(_003CGetAsync_003Ed__1))]
	public static UniTask<HttpResponseData> GetAsync(string url, Dictionary<string, string>? header = null, float? timeoutSecs = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HttpResponseData>.Create();
		obj.url = url;
		obj.header = header;
		obj.timeoutSecs = timeoutSecs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void Post(string url, string content, Dictionary<string, string>? header = null, Action<bool, int, string>? responseCallBack = null)
	{
		TMap<string, string> val = null;
		if (header != null)
		{
			val = new TMap<string, string>();
			foreach (KeyValuePair<string, string> item in header)
			{
				val.Add(item.Key, item.Value);
			}
		}
		else
		{
			val = UKuroHttp.GetDefaultHeader();
		}
		if (responseCallBack == null)
		{
			UKuroHttp.Post(url, ref val, content, (FHttpResponseHandle)null, 0f);
			return;
		}
		Action<bool, int, string> responseInternal = null;
		responseInternal = (bool success, int code, string data) =>
		{
			responseCallBack(success, code, data);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)responseInternal);
		};
		UKuroHttp.Post(url, ref val, content, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)responseInternal), 0f);
	}

	public static void SetHttpThreadActiveMinimumSleepTimeInSeconds(float httpThreadActiveMinimumSleepTimeInSeconds)
	{
		UKuroStaticLibrary.SetHttpThreadActiveMinimumSleepTimeInSeconds(httpThreadActiveMinimumSleepTimeInSeconds);
	}

	public static void SetHttpThreadIdleMinimumSleepTimeInSeconds(float httpThreadIdleMinimumSleepTimeInSeconds)
	{
		UKuroStaticLibrary.SetHttpThreadIdleMinimumSleepTimeInSeconds(httpThreadIdleMinimumSleepTimeInSeconds);
	}

	public static bool IsConnectionInvalid(HttpResponseData responseData)
	{
		bool num = !responseData.Success && responseData.Code == 0;
		bool flag = responseData.Success && responseData.Code >= 400;
		return num | flag;
	}
}
