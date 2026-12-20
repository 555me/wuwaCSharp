using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.BaseConfig;

public class BaseConfigController : Singleton
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CDoRequest_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

			public Func<UniTask<IDoResult>> doFunc;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00be: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_0106: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_007b: Unknown result type (might be due to invalid IL or missing references)
				//IL_007c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass14_0 obj = _003C_003E4__this;
				IDoResult result;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00b0;
					}
					Awaiter<IDoResult> val2;
					if (num == 1)
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0115;
					}
					if (obj.view != null)
					{
						val = obj.view.ShowDialog(false, "HotFixTipsTitle", "GetRemoteConfigFailed", null, null, "HotFixRetry").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDoRequest_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00b0;
					}
					obj.resResult = null;
					result = new IDoResult
					{
						Success = true
					};
					goto end_IL_000e;
					IL_0115:
					result = val2.GetResult();
					goto end_IL_000e;
					IL_00b0:
					val.GetResult();
					val2 = doFunc().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CDoRequest_003Eb__0_003Ed>(ref val2, ref this);
						return;
					}
					goto IL_0115;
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
		private struct _003C_003CDoRequest_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

			public Func<UniTask<IDoResult>> doFunc;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private Awaiter _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_009e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_0106: Unknown result type (might be due to invalid IL or missing references)
				//IL_010b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0113: Unknown result type (might be due to invalid IL or missing references)
				//IL_017b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0180: Unknown result type (might be due to invalid IL or missing references)
				//IL_0188: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0140: Unknown result type (might be due to invalid IL or missing references)
				//IL_0145: Unknown result type (might be due to invalid IL or missing references)
				//IL_0149: Unknown result type (might be due to invalid IL or missing references)
				//IL_014e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_0163: Unknown result type (might be due to invalid IL or missing references)
				//IL_0165: Unknown result type (might be due to invalid IL or missing references)
				//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass14_0 obj = _003C_003E4__this;
				IDoResult result;
				try
				{
					Awaiter<bool> val3;
					Awaiter<IDoResult> val2;
					Awaiter val;
					UniTask val4;
					switch (num)
					{
					default:
						if (obj.view != null)
						{
							val3 = obj.view.ShowDialog(true, "HotFixTipsTitle", "GetRemoteConfigFailed", "HotFixQuit", "HotFixRetry", null).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDoRequest_003Eb__1_003Ed>(ref val3, ref this);
								return;
							}
							goto IL_00b9;
						}
						obj.resResult = null;
						result = new IDoResult
						{
							Success = true
						};
						goto end_IL_000e;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00b9;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0122;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0122:
						result = val2.GetResult();
						goto end_IL_000e;
						IL_00b9:
						if (val3.GetResult())
						{
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CDoRequest_003Eb__1_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_0122;
						}
						AppUtil.QuitGame("BaseConfig");
						val4 = obj.view.WaitFrame();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDoRequest_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
						break;
					}
					val.GetResult();
					result = new IDoResult
					{
						Success = true
					};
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

		public HotFixManager view;

		public IResponse resResult;

		public List<string> httpList;

		public Func<string, string> getHttpFunction;

		public Func<string, IResponse, bool> resolveFunc;

		[AsyncStateMachine(typeof(_003C_003CDoRequest_003Eb__0_003Ed))]
		internal UniTask<IDoResult> _003CDoRequest_003Eb__0(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDoRequest_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDoRequest_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CDoRequest_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CDoRequest_003Eb__1(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDoRequest_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDoRequest_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public BaseConfigController _003C_003E4__this;

		public string contentRef;

		public Dictionary<string, EntryJson> resResult;

		public long latestTime;

		public long localModifyTime;

		internal bool _003CRequestBaseData_003Eb__1(string http, IResponse response)
		{
			if (!UKuroLauncherLibrary.Decrypt(response.Result, ref contentRef))
			{
				LauncherLog.Instance.Error("解析启动配置内容失败，异常流程", ("http", (object)http));
				return resResult != null;
			}
			using (JsonDocument jsonDocument = JsonDocument.Parse(contentRef))
			{
				JsonElement rootElement = jsonDocument.RootElement;
				if (!rootElement.TryGetProperty("ModifyTime", out var value) || value.ValueKind != JsonValueKind.Number)
				{
					return resResult != null;
				}
				long @int = value.GetInt64();
				if (resResult == null || @int > latestTime)
				{
					resResult = _003C_003E4__this.ParseEntryMap(rootElement);
					latestTime = @int;
				}
				if (@int < localModifyTime)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("http", http);
					buffer[1] = ("local", localModifyTime);
					buffer[2] = ("remote", @int);
					instance.Error("远程入口配置过期", buffer);
					return resResult != null;
				}
			}
			return resResult != null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoRequest_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IResponse> _003C_003Et__builder;

		public HotFixManager view;

		public List<string> httpList;

		public Func<string, string> getHttpFunction;

		public Func<string, IResponse, bool> resolveFunc;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IResponse result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0();
				_003C_003E8__1.view = view;
				_003C_003E8__1.httpList = httpList;
				_003C_003E8__1.getHttpFunction = getHttpFunction;
				_003C_003E8__1.resolveFunc = resolveFunc;
				_003C_003E8__1.resResult = null;
				if (_003C_003E8__1.httpList.Count != 0)
				{
					Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>> func = null;
					UniTask val2 = ProcedureUtil.whetherRepeatDoOnFailedAsync(postDoFailed: (!CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform()) ? ((Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eb__1_003Ed))] (object? obj2, Func<UniTask<IDoResult>> doFunc) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eb__1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.doFunc = doFunc;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eb__1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})) : ((Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eb__0_003Ed))] (object? obj2, Func<UniTask<IDoResult>> doFunc) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.doFunc = doFunc;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})), doSomething: requestHttp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoRequest_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0137;
				}
				LauncherLog.Instance.Error("CDN地址数量为0,请检查配置是否正确", default(ReadOnlySpan<(string, object)>));
				result = null;
				goto end_IL_0007;
				IL_0137:
				val.GetResult();
				result = _003C_003E8__1.resResult;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eg__requestHttp_007C2_003Ed))]
			UniTask<IDoResult> requestHttp()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eg__requestHttp_007C2_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CDoRequest_003Eg__requestHttp_007C2_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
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
	private struct _003CRequestBaseData_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseConfigController _003C_003E4__this;

		public HotFixManager view;

		private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

		private bool _003CneedCheckTime_003E5__2;

		private Awaiter<IResponse?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseConfigController baseConfigController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IResponse> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ee;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass9_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				string[] array = baseConfigController.GetPublicValue(TPublicConfigKey.InternalPrefix).Split(';');
				IResponse response = null;
				List<string> list = new List<string>();
				bool flag = KuroApplication.IsBuildShipping();
				foreach (string text in array)
				{
					bool num2;
					if (!flag)
					{
						if (text.StartsWith("http://"))
						{
							goto IL_008d;
						}
						num2 = text.StartsWith("https://");
					}
					else
					{
						num2 = text.StartsWith("https://");
					}
					if (!num2)
					{
						LauncherLog.Instance.Error("包内无效前缀", ("prefix", (object)text));
						continue;
					}
					goto IL_008d;
					IL_008d:
					list.Add(text);
				}
				if (list.Count >= 3)
				{
					ProcedureUtil.randomArray(list);
					_003CneedCheckTime_003E5__2 = baseConfigController.GetPublicValue(TPublicConfigKey.CheckEntryTime) == "1";
					_003C_003E8__1.resResult = null;
					_003C_003E8__1.localModifyTime = (_003CneedCheckTime_003E5__2 ? LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.EntryModifyTime, 0L) : 0);
					_003C_003E8__1.latestTime = 0L;
					_003C_003E8__1.contentRef = null;
					Func<string, IResponse, bool> func = (string http, IResponse response2) =>
					{
						if (!UKuroLauncherLibrary.Decrypt(response2.Result, ref _003C_003E8__1.contentRef))
						{
							LauncherLog.Instance.Error("解析启动配置内容失败，异常流程", ("http", (object)http));
							return _003C_003E8__1.resResult != null;
						}
						using (JsonDocument jsonDocument = JsonDocument.Parse(_003C_003E8__1.contentRef))
						{
							JsonElement rootElement = jsonDocument.RootElement;
							if (!rootElement.TryGetProperty("ModifyTime", out var value) || value.ValueKind != JsonValueKind.Number)
							{
								return _003C_003E8__1.resResult != null;
							}
							long @int = value.GetInt64();
							if (_003C_003E8__1.resResult == null || @int > _003C_003E8__1.latestTime)
							{
								_003C_003E8__1.resResult = _003C_003E8__1._003C_003E4__this.ParseEntryMap(rootElement);
								_003C_003E8__1.latestTime = @int;
							}
							if (@int < _003C_003E8__1.localModifyTime)
							{
								LauncherLog instance = LauncherLog.Instance;
								_003C_003Ey__InlineArray3<(string, object)> buffer = default;
								buffer[0] = ("http", http);
								buffer[1] = ("local", _003C_003E8__1.localModifyTime);
								buffer[2] = ("remote", @int);
								instance.Error("远程入口配置过期", buffer);
								return _003C_003E8__1.resResult != null;
							}
						}
						return _003C_003E8__1.resResult != null;
					};
					val = baseConfigController.DoRequest(list, getHttpFunction, view, _003CneedCheckTime_003E5__2 ? func : null).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestBaseData_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01ee;
				}
				LauncherLog.Instance.Error("获取远程基础配置失败，原因：应用内置cdn前缀有效数量少于3个！", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_02d6:
				string appParallel = UKuroLauncherLibrary.GetAppParallel();
				BaseConfigModel.Instance.parseClientEntryJson(appParallel, _003C_003E8__1.resResult);
				bool flag2 = baseConfigController.IsPatchRecoveryEnabled();
				LauncherLog.Instance.Info("[PatchTask] 首CDN Patch流程开关", ("enabled", (object)flag2));
				if (!flag2)
				{
					try
					{
						PatchTaskRecord.ClearAll();
					}
					catch (Exception item)
					{
						LauncherLog.Instance.Error("[PatchTask] 开关关闭，残留清理失败，继续原热更", ("exception", (object)item));
					}
				}
				baseConfigController.ApplyVulkanSettingsFromCdn();
				baseConfigController.ParseGrayBox();
				UKuroNetworkDetection.SetCDNConfig(_003C_003E8__1.contentRef ?? "");
				result = true;
				goto end_IL_000e;
				IL_01ee:
				response = val.GetResult();
				if (!_003CneedCheckTime_003E5__2)
				{
					if (response == null)
					{
						LauncherLog.Instance.Error("获取CDN数据失败，异常流程", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						if (UKuroLauncherLibrary.Decrypt(response.Result, ref _003C_003E8__1.contentRef))
						{
							_003C_003E8__1.resResult = baseConfigController.ParseEntryMap(_003C_003E8__1.contentRef);
							goto IL_02d6;
						}
						LauncherLog.Instance.Error("解析启动配置内容失败，异常流程", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
				}
				else
				{
					if (_003C_003E8__1.latestTime > _003C_003E8__1.localModifyTime)
					{
						LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.EntryModifyTime, _003C_003E8__1.latestTime);
					}
					if (_003C_003E8__1.resResult != null)
					{
						goto IL_02d6;
					}
					LauncherLog.Instance.Error("获取CDN数据失败，异常流程", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			string getHttpFunction(string httpPre)
			{
				return ((_003C_003Ec__DisplayClass9_0)(object)this)._003C_003E4__this.BuildHttp(httpPre);
			}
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

	private const string BUILD_INFO_BASE_PACKAGE = "/Package/ParamsConfig.ini";

	private const string BUILD_INFO_PATCH_OVERRIDE_OLD = "/Aki/ConfigDB/PackageParams.txt";

	private const string BUILD_INFO_PATCH_OVERRIDE = "/Aki/ConfigDB/Misc/BuildInfo.txt";

	private const string CONFIG_VERSION_PATCH_OVERRIDE = "/Aki/ConfigDB/Misc/ConfigVersion.txt";

	private int GarUrlIndex;

	private static BaseConfigController? _instance;

	public long GarUrlVersion { get; private set; }

	public static BaseConfigController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new BaseConfigController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CRequestBaseData_003Ed__9))]
	public UniTask<bool> RequestBaseData(HotFixManager view = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBaseData_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBaseData_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyVulkanSettingsFromCdn()
	{
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform() || CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			return;
		}
		string deviceProfileProfileName = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileProfileName();
		Dictionary<string, VulkanSettingConfig> dictionary = GetCdnReturnConfigInfo()?.VulkanSettings;
		VulkanSettingConfig value = default;
		bool flag = dictionary == null || !dictionary.TryGetValue(deviceProfileProfileName, out value) || value == null;
		bool flag2;
		int? defaultValue;
		if (!flag)
		{
			defaultValue = value.DefaultValue;
			if (defaultValue.HasValue)
			{
				int valueOrDefault = defaultValue.GetValueOrDefault();
				if ((uint)valueOrDefault <= 1u)
				{
					flag2 = true;
					goto IL_0074;
				}
			}
			flag2 = false;
			goto IL_0074;
		}
		goto IL_007b;
		IL_0074:
		flag = !flag2;
		goto IL_007b;
		IL_007b:
		if (flag)
		{
			return;
		}
		defaultValue = value.Revision;
		if (defaultValue.HasValue && defaultValue.GetValueOrDefault() > 0)
		{
			int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.VulkanSettingRefreshRevision");
			int valueOrDefault2 = LauncherStorageLib.Instance.GetGlobal<int?>(ELauncherStorageGlobalKey.VulkanRefreshRevision).GetValueOrDefault();
			if (value.Revision.Value > consoleVariableIntValue && value.Revision.Value > valueOrDefault2)
			{
				UKuroRenderingRuntimeBPPluginBPLibrary.SetVulkanPromotion(value.DefaultValue.Value > 0);
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("profileName", deviceProfileProfileName);
				buffer[1] = ("revision", value.Revision.Value);
				buffer[2] = ("defaultValue", value.DefaultValue.Value);
				instance.Info("CDN Vulkan配置已请求写入，下次启动生效", buffer);
			}
		}
	}

	private Dictionary<string, EntryJson> ParseEntryMap(string contentJson)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(contentJson);
		return ParseEntryMap(jsonDocument.RootElement);
	}

	private Dictionary<string, EntryJson> ParseEntryMap(JsonElement rootElement)
	{
		Dictionary<string, EntryJson> dictionary = new Dictionary<string, EntryJson>();
		foreach (JsonProperty item in rootElement.EnumerateObject())
		{
			if (item.Value.ValueKind == JsonValueKind.Object)
			{
				EntryJson entryJson = LauncherJson.Parse<EntryJson>(item.Value);
				if (entryJson != null)
				{
					dictionary.Add(item.Name, entryJson);
				}
			}
		}
		return dictionary;
	}

	private void ParseGrayBox()
	{
		IGrayBoxConfig grayBox = GetCdnReturnConfigInfo().GrayBox;
		if (grayBox == null)
		{
			LauncherLog.Instance.Debug("ParseGrayBox: 没有灰度配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (grayBox.Items == null || grayBox.Items.Count == 0)
		{
			LauncherLog.Instance.Error("ParseGrayBox: 灰度配置为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (int i = 0; i < grayBox.Items.Count; i++)
		{
			IGrayBoxItemConfig grayBoxItemConfig = grayBox.Items[i];
			if (grayBoxItemConfig.Name == null || grayBoxItemConfig.Name.Length == 0)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Name", grayBoxItemConfig.Name);
				buffer[1] = ("Content", LauncherJson.Stringify(grayBoxItemConfig));
				instance.Error("Name参数无效", buffer);
				continue;
			}
			if (BaseConfigModel.Instance.GrayBoxConfigMap.ContainsKey(grayBoxItemConfig.Name))
			{
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Name", grayBoxItemConfig.Name);
				buffer2[1] = ("Content", LauncherJson.Stringify(grayBoxItemConfig));
				instance2.Error("存在相同的Name", buffer2);
				continue;
			}
			if (grayBoxItemConfig.Divisor.HasValue)
			{
				if (grayBoxItemConfig.Divisor <= 1)
				{
					LauncherLog instance3 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("Name", grayBoxItemConfig.Name);
					buffer3[1] = ("Divisor", grayBoxItemConfig.Divisor);
					instance3.Error("Divisor必须大于1", buffer3);
					continue;
				}
				if (!grayBoxItemConfig.Left.HasValue)
				{
					LauncherLog instance4 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
					buffer4[0] = ("Name", grayBoxItemConfig.Name);
					buffer4[1] = ("Left", grayBoxItemConfig.Left);
					instance4.Error("Left参数无效", buffer4);
					continue;
				}
				if (!grayBoxItemConfig.Right.HasValue)
				{
					LauncherLog instance5 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
					buffer5[0] = ("Name", grayBoxItemConfig.Name);
					buffer5[1] = ("Right", grayBoxItemConfig.Right);
					instance5.Error("Right参数无效", buffer5);
					continue;
				}
				if (grayBoxItemConfig.Left >= grayBoxItemConfig.Right)
				{
					LauncherLog instance6 = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer6 = default;
					buffer6[0] = ("Name", grayBoxItemConfig.Name);
					buffer6[1] = ("Left", grayBoxItemConfig.Left);
					buffer6[2] = ("Right", grayBoxItemConfig.Right);
					instance6.Error("Left必须小于Right的值", buffer6);
					continue;
				}
				if (grayBoxItemConfig.Right > grayBoxItemConfig.Divisor)
				{
					LauncherLog instance7 = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer7 = default;
					buffer7[0] = ("Name", grayBoxItemConfig.Name);
					buffer7[1] = ("Right", grayBoxItemConfig.Right);
					buffer7[2] = ("Divisor", grayBoxItemConfig.Divisor);
					instance7.Error("Right必须小于等于Divisor的值", buffer7);
					continue;
				}
			}
			IGrayBoxItem grayBoxItem = new IGrayBoxItem
			{
				Divisor = grayBoxItemConfig.Divisor.GetValueOrDefault(),
				Left = grayBoxItemConfig.Left.GetValueOrDefault(),
				Right = grayBoxItemConfig.Right.GetValueOrDefault()
			};
			if (grayBoxItemConfig.Ids != null && grayBoxItemConfig.Ids.Count > 0)
			{
				grayBoxItem.PlayerIds = new HashSet<int>();
				for (int j = 0; j < grayBoxItemConfig.Ids.Count; j++)
				{
					grayBoxItem.PlayerIds.Add(grayBoxItemConfig.Ids[j]);
				}
			}
			BaseConfigModel.Instance.GrayBoxConfigMap[grayBoxItemConfig.Name] = grayBoxItem;
			LauncherLog.Instance.Debug("ParseGrayBox: 添加灰度配置", ("Name", (object)grayBoxItemConfig.Name));
		}
	}

	[AsyncStateMachine(typeof(_003CDoRequest_003Ed__14))]
	public UniTask<IResponse?> DoRequest(List<string> httpList, Func<string, string> getHttpFunction, HotFixManager? view, Func<string, IResponse, bool>? resolveFunc = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CDoRequest_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IResponse>.Create();
		obj.httpList = httpList;
		obj.getHttpFunction = getHttpFunction;
		obj.view = view;
		obj.resolveFunc = resolveFunc;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoRequest_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckGrayBoxHit(string name, int playerId)
	{
		if (string.IsNullOrEmpty(name))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Name", name);
			buffer[1] = ("PlayerId", playerId);
			instance.Error("name参数无效", buffer);
			return false;
		}
		if (playerId == 0)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Name", name);
			buffer2[1] = ("PlayerId", playerId);
			instance2.Error("playerId参数无效", buffer2);
			return false;
		}
		if (BaseConfigModel.Instance.BoxResultMap.TryGetValue(name, out var value))
		{
			return value == EHitResult.Hit;
		}
		if (!BaseConfigModel.Instance.GrayBoxConfigMap.TryGetValue(name, out IGrayBoxItem value2))
		{
			LauncherLog instance3 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Name", name);
			buffer3[1] = ("PlayerId", playerId);
			instance3.Error("不存在GrayBox数据", buffer3);
			return false;
		}
		if (value2.Divisor != 0)
		{
			int num = playerId % value2.Divisor;
			if (num >= value2.Left && num < value2.Right)
			{
				BaseConfigModel.Instance.BoxResultMap[name] = EHitResult.Hit;
				return true;
			}
		}
		if (value2.PlayerIds != null && value2.PlayerIds.Count > 0 && value2.PlayerIds.Contains(playerId))
		{
			BaseConfigModel.Instance.BoxResultMap[name] = EHitResult.Hit;
			return true;
		}
		BaseConfigModel.Instance.BoxResultMap[name] = EHitResult.Miss;
		return false;
	}

	public bool CheckGrayBoxHitByDeviceId(string name, string deviceId)
	{
		if (string.IsNullOrEmpty(name))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Name", name);
			buffer[1] = ("DeviceId", deviceId);
			instance.Error("灰度检查: name参数无效", buffer);
			return false;
		}
		if (string.IsNullOrEmpty(deviceId))
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Name", name);
			buffer2[1] = ("DeviceId", deviceId);
			instance2.Error("灰度检查: deviceId参数无效", buffer2);
			return false;
		}
		if (BaseConfigModel.Instance.BoxResultMap.TryGetValue(name, out var value))
		{
			return value == EHitResult.Hit;
		}
		if (!BaseConfigModel.Instance.GrayBoxConfigMap.TryGetValue(name, out IGrayBoxItem value2))
		{
			LauncherLog.Instance.Warn("灰度检查: 不存在GrayBox数据", ("Name", (object)name));
			return false;
		}
		if (value2.Divisor != 0)
		{
			string text = UKuroStaticLibrary.HashStringWithSHA1(deviceId);
			if (string.IsNullOrEmpty(text))
			{
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("Name", name);
				buffer3[1] = ("DeviceId", deviceId);
				buffer3[2] = ("SHA1", text ?? "");
				instance3.Error("灰度检查: deviceId的SHA1值不合法", buffer3);
				return false;
			}
			int num = (int)(Convert.ToInt64(text.Substring(0, 8), 16) % value2.Divisor);
			if (num >= value2.Left && num < value2.Right)
			{
				BaseConfigModel.Instance.BoxResultMap[name] = EHitResult.Hit;
				LauncherLog instance4 = LauncherLog.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
				buffer4[0] = ("Name", name);
				buffer4[1] = ("DeviceId", deviceId);
				buffer4[2] = ("Mod", num);
				buffer4[3] = ("Range", $"{value2.Left},{value2.Right}");
				buffer4[4] = ("Percent", (float)(value2.Right - value2.Left) / (float)value2.Divisor * 100f + "%");
				instance4.Info("灰度检查: 命中", buffer4);
				return true;
			}
			LauncherLog instance5 = LauncherLog.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
			buffer5[0] = ("Name", name);
			buffer5[1] = ("DeviceId", deviceId);
			buffer5[2] = ("Mod", num);
			buffer5[3] = ("Range", $"{value2.Left},{value2.Right}");
			buffer5[4] = ("Percent", (float)(value2.Right - value2.Left) / (float)value2.Divisor * 100f + "%");
			instance5.Info("灰度检查: 未命中", buffer5);
		}
		BaseConfigModel.Instance.BoxResultMap[name] = EHitResult.Miss;
		return false;
	}

	public EntryJson? GetCdnReturnConfigInfo()
	{
		return BaseConfigModel.Instance.EntryJson;
	}

	public List<ICdnUrlData>? GetCdnUrl()
	{
		return GetCdnReturnConfigInfo()?.CdnUrl ?? null;
	}

	public float? GetSpeedRatio()
	{
		return GetCdnReturnConfigInfo()?.SpeedRatio;
	}

	public float? GetPriceRatio()
	{
		return GetCdnReturnConfigInfo()?.PriceRatio;
	}

	public IEvalConfig? GetCdnEvalCfg()
	{
		return GetCdnReturnConfigInfo()?.CdnEvalCfg;
	}

	public ICdnScoreCfg? GetCdnScoreCfg()
	{
		return GetCdnReturnConfigInfo()?.CdnScoreCfg;
	}

	public string? GetNoticeUrl()
	{
		return GetCdnReturnConfigInfo()?.NoticeUrl;
	}

	public string? GetGARUrl()
	{
		string[] gARUrls = GetGARUrls();
		if (gARUrls.Length == 0)
		{
			return null;
		}
		GarUrlIndex %= gARUrls.Length;
		return gARUrls[GarUrlIndex];
	}

	public void SetGARRequestResult(bool success, long requestVersion)
	{
		if (!success && requestVersion == GarUrlVersion)
		{
			string[] gARUrls = GetGARUrls();
			if (gARUrls.Length > 1)
			{
				GarUrlIndex = (GarUrlIndex + 1) % gARUrls.Length;
				GarUrlVersion++;
				LauncherLog.Instance.Info("切换GAR地址", ("GARUrl", (object)gARUrls[GarUrlIndex]));
			}
		}
	}

	private string[] GetGARUrls()
	{
		EntryJson cdnReturnConfigInfo = GetCdnReturnConfigInfo();
		string[] array = cdnReturnConfigInfo?.GARUrls;
		if (array != null && array.Length > 0)
		{
			List<string> list = new List<string>();
			HashSet<string> hashSet = new HashSet<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text) && hashSet.Add(text))
				{
					list.Add(text);
				}
			}
			if (list.Count > 0)
			{
				return list.ToArray();
			}
		}
		if (string.IsNullOrEmpty(cdnReturnConfigInfo?.GARUrl))
		{
			return Array.Empty<string>();
		}
		return new string[1] { cdnReturnConfigInfo.GARUrl };
	}

	public bool GetGmIsOpen()
	{
		return GetCdnReturnConfigInfo()?.GmOpen.GetValueOrDefault() ?? false;
	}

	public bool GetRptIsOpen()
	{
		return GetCdnReturnConfigInfo()?.RptOpen ?? true;
	}

	public bool IsShaderEarlyCompileEnabled()
	{
		return GetCdnReturnConfigInfo()?.EnableShaderEarlyCompile == true;
	}

	public bool IsUseThreadCheck()
	{
		return GetCdnReturnConfigInfo()?.AsyncCheck.GetValueOrDefault() ?? false;
	}

	public bool IsPatchRecoveryEnabled()
	{
		return GetCdnReturnConfigInfo()?.EnablePatchRecovery == true;
	}

	public bool IsUseNewHttpTimer()
	{
		return GetCdnReturnConfigInfo()?.NewHttpTimer.GetValueOrDefault() ?? false;
	}

	public bool IsUseNewHttpApi()
	{
		return GetCdnReturnConfigInfo()?.NewHttpApi.GetValueOrDefault() ?? false;
	}

	public bool GetIosAuditFirstDownloadTip()
	{
		string text = KuroApplication.IniPlatformName();
		if (text != "IOS" && text != "Mac")
		{
			return false;
		}
		return GetCdnReturnConfigInfo()?.IosAuditFirstDownloadTip.GetValueOrDefault() ?? false;
	}

	public bool GetIosAuditFirstDownloadTipWithSkip()
	{
		string text = KuroApplication.IniPlatformName();
		if (text != "IOS" && text != "Mac")
		{
			return false;
		}
		bool flag = false;
		UKuroVariableFunctionLibrary.GetBoolValue("IosAuditNeedHotPatch", ref flag);
		if (!flag)
		{
			return GetIosAuditFirstDownloadTip();
		}
		return false;
	}

	public Dictionary<string, string>? GetSdkEnvironment()
	{
		return GetCdnReturnConfigInfo()?.SDKEnvironment;
	}

	public string GetMixUri()
	{
		EntryJson cdnReturnConfigInfo = GetCdnReturnConfigInfo();
		if (cdnReturnConfigInfo == null)
		{
			return "";
		}
		return cdnReturnConfigInfo.MixUri ?? "";
	}

	public string GetResUri()
	{
		EntryJson cdnReturnConfigInfo = GetCdnReturnConfigInfo();
		if (cdnReturnConfigInfo == null)
		{
			return "";
		}
		return cdnReturnConfigInfo.ResUri ?? "";
	}

	public List<ILoginServersData>? GetLoginServers()
	{
		return GetCdnReturnConfigInfo()?.LoginServers;
	}

	public ILoginServersData? GetLoginServerById(string serverId)
	{
		List<ILoginServersData> loginServers = GetLoginServers();
		if (loginServers != null)
		{
			int count = loginServers.Count;
			for (int i = 0; i < count; i++)
			{
				if (serverId == loginServers[i].id)
				{
					return loginServers[i];
				}
			}
		}
		return null;
	}

	public IGachaUrl? GetGachaUrl()
	{
		return GetCdnReturnConfigInfo()?.GachaUrl;
	}

	public IFeedBackData? GetFeedBackUrl()
	{
		return null;
	}

	public IPrivateServersData? GetPrivateServers()
	{
		return GetCdnReturnConfigInfo()?.PrivateServers;
	}

	public string GetPublicValue(TPublicConfigKey key)
	{
		return GetPublicValue(key.ToEnumString());
	}

	public string GetPublicValue(string key)
	{
		if (!BaseConfigModel.Instance.PublicConfigLoaded)
		{
			TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(BaseDefine.GetPublicConfigPath());
			for (int i = 0; i < val.Num(); i++)
			{
				string[] array = val.Get(i).Split('=');
				BaseConfigModel.Instance.BaseConfig[array[0]] = array[1];
			}
			BaseConfigModel.Instance.PublicConfigLoaded = true;
		}
		if (BaseConfigModel.Instance.BaseConfig.TryGetValue(key, out string value))
		{
			string text = value?.Trim();
			if (string.IsNullOrEmpty(text))
			{
				return "";
			}
			return text;
		}
		return "";
	}

	private string BuildHttp(string http)
	{
		string packageConfigOrDefault = GetPackageConfigOrDefault(TBuildInfoKey.Stream);
		string item = (KuroApplication.IsWithEditor() ? "editor" : "pack");
		string appReleaseType = KuroApplication.GetAppReleaseType();
		string item2 = ((GetPublicValue(TPublicConfigKey.UseSDK) == "1") ? "sdkon" : "sdkoff");
		string appInternalUseType = UKuroLauncherLibrary.GetAppInternalUseType();
		string buildHttpGameVersion = GetBuildHttpGameVersion();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("branch", packageConfigOrDefault);
		buffer[1] = ("platform", item);
		buffer[2] = ("edition", appReleaseType);
		buffer[3] = ("sdk", item2);
		buffer[4] = ("internalUseType", appInternalUseType);
		buffer[5] = ("version", buildHttpGameVersion);
		instance.Info("包构建参数", buffer);
		string publicValue = GetPublicValue(TPublicConfigKey.UrlPath);
		string text = http + "/" + publicValue + "/index.json";
		LauncherLog.Instance.Info("创建的cdn1地址", ("newHttp", (object)text));
		return text;
	}

	private string GetBuildHttpGameVersion()
	{
		return UKuroLauncherLibrary.GetAppVersion();
	}

	public string GetPackageConfigOrDefault(TBuildInfoKey key, string value = null)
	{
		return GetPackageConfigOrDefault(key.ToEnumString(), value);
	}

	public string GetPackageConfigOrDefault(string key, string value = null)
	{
		if (!BaseConfigModel.Instance.ParamsConfigInited)
		{
			string path = UBlueprintPathsLibrary.ProjectConfigDir() + "/Package/ParamsConfig.ini";
			BaseConfigModel.Instance.ParamsConfigInited = LoadBuildInfoFromFile(path);
			if (!BaseConfigModel.Instance.ParamsConfigInited)
			{
				LauncherLog.Instance.Error("找不到ParamsConfig文件!", default(ReadOnlySpan<(string, object)>));
			}
			LoadConfigVersion();
			LoadPatchBuildInfo(isReload: false);
		}
		if (BaseConfigModel.Instance.BuildInfoMap.TryGetValue(key, out string value2))
		{
			string text;
			if (string.IsNullOrEmpty(value2))
			{
				text = value;
				if (text == null)
				{
					return "";
				}
			}
			else
			{
				text = value2;
			}
			return text;
		}
		return value ?? "";
	}

	public string GetPackageClientFightConfig()
	{
		string text = UBlueprintPathsLibrary.ProjectContentDir() + "/Aki/Config/Json/CompareFightData/ClientFightDataInfo.json";
		string text2 = "";
		UKuroStaticLibrary.LoadFileToString(ref text2, text);
		ClientFightConfigData clientFightConfigData = LauncherJson.Parse<ClientFightConfigData>(text2);
		if (clientFightConfigData != null)
		{
			return clientFightConfigData.clientMd5;
		}
		return "";
	}

	public void LoadPatchBuildInfo(bool isReload)
	{
		if (!KuroApplication.IsWithEditor())
		{
			string path = UBlueprintPathsLibrary.ProjectContentDir() + "/Aki/ConfigDB/Misc/BuildInfo.txt";
			if (!LoadBuildInfoFromFile(path))
			{
				string path2 = UBlueprintPathsLibrary.ProjectContentDir() + "/Aki/ConfigDB/PackageParams.txt";
				LoadBuildInfoFromFile(path2);
			}
			string packageConfigOrDefault = GetPackageConfigOrDefault(TBuildInfoKey.JSDebugId);
			LauncherLog.Instance.SetJsDebugId(packageConfigOrDefault);
		}
	}

	private bool LoadBuildInfoFromFile(string path)
	{
		TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(path);
		for (int i = 0; i < val.Num(); i++)
		{
			string text = val.Get(i);
			string[] array = text.Split('=');
			if (array != null && array.Length >= 2)
			{
				BaseConfigModel.Instance.BuildInfoMap[array[0].Trim()] = array[1].Trim();
			}
			else
			{
				LauncherLog.Instance.Info("无法解析数据", ("param", (object)text));
			}
		}
		return val.Num() > 0;
	}

	public void LoadConfigVersion()
	{
		string path = UBlueprintPathsLibrary.ProjectContentDir() + "/Aki/ConfigDB/Misc/ConfigVersion.txt";
		LoadConfigVersionFromFile(path);
	}

	private bool LoadConfigVersionFromFile(string path)
	{
		TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(path);
		for (int i = 0; i < val.Num(); i++)
		{
			string text = val.Get(i);
			string[] array = text.Split('=');
			if (array != null && array.Length >= 2)
			{
				BaseConfigModel.Instance.ConfigVersionMap[array[0].Trim()] = array[1].Trim();
			}
			else
			{
				LauncherLog.Instance.Info("无法解析数据", ("param", (object)text));
			}
		}
		return val.Num() > 0;
	}

	public string GetConfigVersion(TConfigVersionKey key)
	{
		return GetConfigVersion(key.ToEnumString());
	}

	public string GetConfigVersion(string key)
	{
		if (!BaseConfigModel.Instance.ConfigVersionMap.TryGetValue(key, out string value))
		{
			return "";
		}
		return value;
	}

	public string GetP4Version()
	{
		string packageConfigOrDefault = GetPackageConfigOrDefault(TBuildInfoKey.Changelist);
		string deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved<string>(ELauncherStorageDeviceKey.PatchP4Version);
		string text = RemoteInfo.Instance?.NewConfig?.ChangeList;
		if (string.IsNullOrEmpty(deviceSaved))
		{
			if (string.IsNullOrEmpty(text) || text.Length == 0)
			{
				return packageConfigOrDefault;
			}
			return text;
		}
		return deviceSaved;
	}

	public string GetPatchVersion()
	{
		string packageConfigOrDefault = GetPackageConfigOrDefault(TBuildInfoKey.PatchVersion);
		string deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved<string>(ELauncherStorageDeviceKey.PatchVersion);
		string text = ((RemoteInfo.Instance.NewConfig?.ResVersions == null || !RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("resource", out VersionItem value)) ? null : value?.Version);
		if (string.IsNullOrEmpty(deviceSaved))
		{
			if (string.IsNullOrEmpty(text))
			{
				return packageConfigOrDefault;
			}
			return text;
		}
		return deviceSaved;
	}

	public string GetVersionString()
	{
		string value = "CN";
		if (GetPublicValue(TPublicConfigKey.SdkArea) != "CN")
		{
			value = "OS";
		}
		string text = KuroApplication.IniPlatformName();
		if (text == "WinGDK" || text == "XSX")
		{
			text = "Xbox";
		}
		string value2 = text;
		string appReleaseType = KuroApplication.GetAppReleaseType();
		string appChangeList = UKuroLauncherLibrary.GetAppChangeList();
		string patchVersion = GetPatchVersion();
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string p4Version = GetP4Version();
		return $"{value}_{value2}_{appReleaseType}_{appVersion}_{appChangeList}_{patchVersion}_{p4Version}";
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		BaseConfigController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static BaseConfigController()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
