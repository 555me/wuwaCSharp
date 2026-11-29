using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.NetworkDetection;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher;

public static class LauncherHttp
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IHttpPostResult> _003C_003Et__builder;

		public string url;

		public Dictionary<string, string> header;

		public int? timeoutSecs;

		private Awaiter<IHttpPostResult> _003C_003Eu__1;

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
			IHttpPostResult result;
			try
			{
				UniTaskCompletionSource<IHttpPostResult> tcs;
				Awaiter<IHttpPostResult> val;
				if (num != 0)
				{
					tcs = new UniTaskCompletionSource<IHttpPostResult>();
					Get(url, header, HttpCallBack, timeoutSecs);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IHttpPostResult>, _003CGetAsync_003Ed__2>(ref val, ref this);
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
				void HttpCallBack(bool success, int code, string data)
				{
					tcs.TrySetResult(new IHttpPostResult
					{
						Success = success,
						Code = code,
						Data = data
					});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPostAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IHttpPostResult> _003C_003Et__builder;

		public string url;

		public string content;

		public Dictionary<string, string> header;

		public int? inTimeoutSecs;

		private Awaiter<IHttpPostResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IHttpPostResult result;
			try
			{
				UniTaskCompletionSource<IHttpPostResult> tcs;
				Awaiter<IHttpPostResult> val;
				if (num != 0)
				{
					tcs = new UniTaskCompletionSource<IHttpPostResult>();
					Post(url, content, header, HttpCallBack, inTimeoutSecs);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IHttpPostResult>, _003CPostAsync_003Ed__4>(ref val, ref this);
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
				void HttpCallBack(bool success, int code, string data)
				{
					tcs.TrySetResult(new IHttpPostResult
					{
						Success = success,
						Code = code,
						Data = data
					});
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

	private const int BAD_REQUEST = 400;

	public static void Get(string url, Dictionary<string, string>? header = null, Action<bool, int, string>? responseCallBack = null, int? timeoutSecs = null)
	{
		TMap<string, string> val;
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
			UKuroHttp.Get(url, ref val, (FHttpResponseHandle)null, (float)timeoutSecs.GetValueOrDefault());
		}
		else
		{
			UKuroHttp.Get(url, ref val, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseInternal)), (float)timeoutSecs.GetValueOrDefault());
		}
		void ResponseInternal(bool success, int code, string data)
		{
			responseCallBack(success, code, data);
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseInternal));
		}
	}

	[AsyncStateMachine(typeof(_003CGetAsync_003Ed__2))]
	public static UniTask<IHttpPostResult> GetAsync(string url, Dictionary<string, string>? header = null, int? timeoutSecs = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IHttpPostResult>.Create();
		obj.url = url;
		obj.header = header;
		obj.timeoutSecs = timeoutSecs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void Post(string url, string content, Dictionary<string, string>? header = null, Action<bool, int, string>? responseCallBack = null, int? inTimeoutSecs = null)
	{
		TMap<string, string> val;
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
			UKuroHttp.Post(url, ref val, content, (FHttpResponseHandle)null, (float)inTimeoutSecs.GetValueOrDefault());
		}
		else
		{
			UKuroHttp.Post(url, ref val, content, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseInternal)), (float)inTimeoutSecs.GetValueOrDefault());
		}
		void ResponseInternal(bool success, int code, string data)
		{
			responseCallBack(success, code, data);
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseInternal));
		}
	}

	[AsyncStateMachine(typeof(_003CPostAsync_003Ed__4))]
	public static UniTask<IHttpPostResult> PostAsync(string url, string content, Dictionary<string, string>? header = null, int? inTimeoutSecs = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPostAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IHttpPostResult>.Create();
		obj.url = url;
		obj.content = content;
		obj.header = header;
		obj.inTimeoutSecs = inTimeoutSecs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void SetHttpThreadActiveMinimumSleepTimeInSeconds(float httpThreadActiveMinimumSleepTimeInSeconds)
	{
		UKuroStaticLibrary.SetHttpThreadActiveMinimumSleepTimeInSeconds(httpThreadActiveMinimumSleepTimeInSeconds);
	}

	public static void SetHttpThreadIdleMinimumSleepTimeInSeconds(float httpThreadIdleMinimumSleepTimeInSeconds)
	{
		UKuroStaticLibrary.SetHttpThreadIdleMinimumSleepTimeInSeconds(httpThreadIdleMinimumSleepTimeInSeconds);
	}

	public static bool IsConnectionInvalid(IHttpPostResult responseData)
	{
		bool num = !responseData.Success && responseData.Code == 0;
		bool flag = responseData.Success && responseData.Code >= 400;
		return num | flag;
	}
}
