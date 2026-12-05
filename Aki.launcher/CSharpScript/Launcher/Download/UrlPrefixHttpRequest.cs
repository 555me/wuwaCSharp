using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Download;

public class UrlPrefixHttpRequest
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHttpRequest_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IResponse> _003C_003Et__builder;

		public string url;

		private List<string>.Enumerator _003C_003E7__wrap1;

		private string _003Cprefix_003E5__3;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IResponse result;
			try
			{
				IResponse response = default;
				if (num != 0)
				{
					List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
					response = null;
					_003C_003E7__wrap1 = allPrefixList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_013c;
					}
					Awaiter<IResponse> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
					IL_00a9:
					response = val.GetResult();
					if (response.Code != 200)
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("prefix", _003Cprefix_003E5__3);
						buffer[1] = ("file", url);
						buffer[2] = ("ErrorCode", response.Code);
						instance.Error("带cdn前缀http请求失败！", buffer);
						goto IL_013c;
					}
					goto end_IL_0025;
					IL_013c:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003Cprefix_003E5__3 = _003C_003E7__wrap1.Current;
						val = httpRequest(_003Cprefix_003E5__3 + url).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CHttpRequest_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_00a9;
					}
					end_IL_0025:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				result = response;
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
	private struct _003ChttpRequest_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IResponse> _003C_003Et__builder;

		public string url;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IResponse result;
			try
			{
				UniTaskCompletionSource<IResponse> tcs;
				Awaiter<IResponse> val;
				if (num != 0)
				{
					tcs = new UniTaskCompletionSource<IResponse>();
					string text = url;
					TMap<string, string> defaultHeader = UKuroHttp.GetDefaultHeader();
					UKuroHttp.Get(text, ref defaultHeader, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResolveInternal)), 3f);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003ChttpRequest_003Ed__1>(ref val, ref this);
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
				void ResolveInternal(bool success, int code, string result2)
				{
					tcs.TrySetResult((IResponse)new Response
					{
						Code = code,
						Result = result2
					});
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResolveInternal));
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

	private const float TimeOut = 3f;

	[AsyncStateMachine(typeof(_003ChttpRequest_003Ed__1))]
	public static UniTask<IResponse> httpRequest(string url)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003ChttpRequest_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IResponse>.Create();
		obj.url = url;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003ChttpRequest_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHttpRequest_003Ed__2))]
	public static UniTask<IResponse?> HttpRequest(string url)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHttpRequest_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IResponse>.Create();
		obj.url = url;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHttpRequest_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
