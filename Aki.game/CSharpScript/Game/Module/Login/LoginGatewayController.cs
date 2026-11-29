using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Net;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginGatewayController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConnectGateWay_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<NetHostInfo> hostInfos;

		public GatewayLatencyConfigVo gatewayLatencyConfig;

		public LoginGatewayController _003C_003E4__this;

		public string token;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginGatewayController loginGatewayController = _003C_003E4__this;
			bool result;
			try
			{
				int num2;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num != 1)
					{
						if (hostInfos.Count > 1)
						{
							GatewayLatencyConfigVo val = gatewayLatencyConfig;
							if (val != null && val.enabled)
							{
								num2 = (((gatewayLatencyConfig?.count ?? 0) > 0) ? 1 : 0);
								goto IL_0055;
							}
						}
						num2 = 0;
						goto IL_0055;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01db;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_016b;
				IL_016b:
				result = val2.GetResult();
				goto end_IL_000e;
				IL_0055:
				bool flag = (byte)num2 != 0;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("是否开启网关延时检测", flag);
				buffer[1] = ("HostCount", hostInfos.Count);
				buffer[2] = ("GatewayLatencyConfig", gatewayLatencyConfig);
				buffer[3] = ("网络环境是否支持IPv6地址", loginGatewayController.SupportIpv6Address());
				instance.Info((ELogModule)57, (ELogAuthor)64, "LoginProcedure-登录网关", (ReadOnlySpan<(string, object)>)buffer);
				if (flag)
				{
					val2 = ConnectGateWayWithDetection(token, hostInfos, gatewayLatencyConfig).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConnectGateWay_003Ed__3>(ref val2, ref this);
						return;
					}
					goto IL_016b;
				}
				val2 = ConnectGatewayWithoutDetection(token, hostInfos).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConnectGateWay_003Ed__3>(ref val2, ref this);
					return;
				}
				goto IL_01db;
				IL_01db:
				result = val2.GetResult();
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
	private struct _003CConnectGateWayInternal_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string host;

		public int port;

		public bool showConfirmBox;

		public string token;

		public bool pickByDetection;

		public List<LoginGateWayDetection> detections;

		private Awaiter<EConnectResult> _003C_003Eu__1;

		private Awaiter<string> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				Awaiter<string> val;
				Awaiter<EConnectResult> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02a9;
					}
					LoginModel.Instance.SetLoginStatus(LoginDefine.ELoginStatus.ConvGate);
					LoginController.Instance.LogLoginProcessLink(LoginDefine.ELoginStatus.ConvGate, (ErrorCode)0);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("host", host);
					buffer[1] = ("port", port);
					buffer[2] = ("LoginTraceId", LoginModel.Instance.LoginTraceId);
					instance.Info((ELogModule)57, (ELogAuthor)8, "LoginProcedure-登录网关", (ReadOnlySpan<(string, object)>)buffer);
					val2 = Net.Instance.ConnectAsync(host, port, 3000, 1).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EConnectResult>, _003CConnectGateWayInternal_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EConnectResult result = val2.GetResult();
				if ((int)result == 0)
				{
					LoginModel.Instance.SetReconnectInfo(token, host, port);
					LoginModel.Instance.SetLoginStatus(LoginDefine.ELoginStatus.ConvRet);
					LoginModel.Instance.SelectedUdpHost = host;
					LoginModel.Instance.UdpHostPickByDetection = pickByDetection;
					val = ResolveHostToIp(host).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CConnectGateWayInternal_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_02a9;
				}
				if (showConfirmBox)
				{
					LoginModel.Instance.AddLoginFailCount();
					ErrorCodeController.Instance.OpenConfirmBoxByTextId("ConnectGateWayFail");
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("result", result);
				buffer2[1] = ("token", token);
				buffer2[2] = ("host", host);
				buffer2[3] = ("port", port);
				instance2.Info((ELogModule)57, (ELogAuthor)31, "LoginProcedure-登录网关失败！", (ReadOnlySpan<(string, object)>)buffer2);
				LoginController.Instance.LogLoginProcessLink(LoginDefine.ELoginStatus.ConvRet, (ErrorCode)1100063);
				result2 = false;
				goto end_IL_0007;
				IL_02a9:
				string result3 = val.GetResult();
				LoginModel.Instance.ResolvedIp = result3;
				LoginModel.Instance.ConnectFamily = (IsIPv6(result3) ? 6 : 4);
				LoginModel.Instance.UdpPort = port;
				if (detections != null)
				{
					Dictionary<string, List<double>> dictionary = new Dictionary<string, List<double>>();
					List<LoginGateWayDetection>.Enumerator enumerator = detections.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LoginGateWayDetection current = enumerator.Current;
							dictionary[$"{current.Host}:{current.Port}"] = current.GetPingCosts();
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					LoginModel.Instance.PingResults = Json.Stringify((object)dictionary, (JsonSerializerOptions)null);
				}
				LoginController.Instance.LogLoginProcessLink(LoginDefine.ELoginStatus.ConvRet, (ErrorCode)0);
				LoginModel.Instance.ClearDetectionCache();
				result2 = true;
				end_IL_0007:;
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
	private struct _003CConnectGateWayWithDetection_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GatewayLatencyConfigVo gatewayLatencyConfig;

		public List<NetHostInfo> hostInfos;

		public string token;

		private int _003CtimeoutMs_003E5__2;

		private List<LoginGateWayDetection> _003Cdetections_003E5__3;

		private bool _003Cret_003E5__4;

		private int _003CretryCount_003E5__5;

		private int _003Ci_003E5__6;

		private LoginGateWayBatchDetection _003CbatchDetection_003E5__7;

		private LoginGateWayDetection[] _003CsuccessDetections_003E5__8;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private int _003Cj_003E5__9;

		private void MoveNext()
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0396: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				bool result;
				int num2;
				switch (num)
				{
				default:
				{
					int count = gatewayLatencyConfig.count;
					_003CtimeoutMs_003E5__2 = gatewayLatencyConfig.timeoutMs;
					_003Cdetections_003E5__3 = new List<LoginGateWayDetection>();
					List<NetHostInfo>.Enumerator enumerator = hostInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							NetHostInfo current = enumerator.Current;
							(string, bool) tuple = RemoveHttpPrefix(current.host);
							_003Cdetections_003E5__3.Add(new LoginGateWayDetection(tuple.Item1, current.port, count, _003CtimeoutMs_003E5__2));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003Cret_003E5__4 = false;
					_003CretryCount_003E5__5 = 3;
					_003Ci_003E5__6 = 0;
					goto IL_044e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013a;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d4;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03e7;
					}
					IL_03e7:
					result = val.GetResult();
					_003Cret_003E5__4 = result;
					if (_003Cret_003E5__4)
					{
						result2 = _003Cret_003E5__4;
						break;
					}
					num2 = _003Cj_003E5__9 + 1;
					_003Cj_003E5__9 = num2;
					goto IL_041b;
					IL_044e:
					if (_003Ci_003E5__6 < _003CretryCount_003E5__5)
					{
						_003CbatchDetection_003E5__7 = new LoginGateWayBatchDetection(_003Cdetections_003E5__3, _003CtimeoutMs_003E5__2);
						UniTask val3 = _003CbatchDetection_003E5__7.Start();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CConnectGateWayWithDetection_003Ed__5>(ref val2, ref this);
							return;
						}
						goto IL_013a;
					}
					result2 = _003Cret_003E5__4;
					break;
					IL_041b:
					if (_003Cj_003E5__9 < _003CsuccessDetections_003E5__8.Length)
					{
						LoginGateWayDetection obj = _003CsuccessDetections_003E5__8[_003Cj_003E5__9];
						string host = obj.Host;
						int port = obj.Port;
						(string Host, bool HasHttp) tuple2 = RemoveHttpPrefix(host);
						host = tuple2.Host;
						bool item = tuple2.HasHttp;
						bool flag = _003Ci_003E5__6 == _003CretryCount_003E5__5 - 1 && _003Cj_003E5__9 == _003CsuccessDetections_003E5__8.Length - 1;
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray7<(string, object)> buffer = default;
						buffer[0] = ("index", _003Cj_003E5__9);
						buffer[1] = ("retryIndex", _003Ci_003E5__6);
						buffer[2] = ("TimeoutMs", _003CtimeoutMs_003E5__2);
						buffer[3] = ("host", host);
						buffer[4] = ("port", port);
						buffer[5] = ("hasHttp", item);
						buffer[6] = ("showConfirmBox", flag);
						instance.Info((ELogModule)57, (ELogAuthor)64, "LoginProcedure-连接网关(开启测速)", (ReadOnlySpan<(string, object)>)buffer);
						val = ConnectGateWayInternal(token, host, port, flag, pickByDetection: true, _003Cdetections_003E5__3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConnectGateWayWithDetection_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_03e7;
					}
					goto IL_042e;
					IL_01d4:
					result = val.GetResult();
					_003Cret_003E5__4 = result;
					result2 = _003Cret_003E5__4;
					break;
					IL_042e:
					_003CbatchDetection_003E5__7 = null;
					_003CsuccessDetections_003E5__8 = null;
					num2 = _003Ci_003E5__6 + 1;
					_003Ci_003E5__6 = num2;
					goto IL_044e;
					IL_013a:
					val2.GetResult();
					if (_003CbatchDetection_003E5__7.IsTimeOut())
					{
						Log.Instance.Info((ELogModule)57, (ELogAuthor)64, "LoginProcedure-登录网关,延时检测超时,将进行无检测登录", default(ReadOnlySpan<(string, object)>));
						val = ConnectGatewayWithoutDetection(token, hostInfos).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConnectGateWayWithDetection_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_01d4;
					}
					_003CsuccessDetections_003E5__8 = _003CbatchDetection_003E5__7.PickSuccessAndSortByLatency();
					if (_003CsuccessDetections_003E5__8 != null && _003CsuccessDetections_003E5__8.Length != 0)
					{
						_003Cj_003E5__9 = 0;
						goto IL_041b;
					}
					goto IL_042e;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdetections_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdetections_003E5__3 = null;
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
	private struct _003CConnectGatewayWithoutDetection_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<NetHostInfo> hostInfos;

		public string token;

		private int _003CretryCount_003E5__2;

		private int _003Ci_003E5__3;

		private int _003Cj_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				bool flag;
				if (num != 0)
				{
					flag = false;
					_003CretryCount_003E5__2 = 3;
					_003Ci_003E5__3 = 0;
					goto IL_021f;
				}
				Awaiter<bool> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_01d6;
				IL_01f7:
				if (_003Cj_003E5__4 < hostInfos.Count)
				{
					NetHostInfo val2 = hostInfos[_003Cj_003E5__4];
					string host = val2.host;
					(string Host, bool HasHttp) tuple = RemoveHttpPrefix(host);
					host = tuple.Host;
					bool item = tuple.HasHttp;
					bool flag2 = _003Ci_003E5__3 == _003CretryCount_003E5__2 - 1 && _003Cj_003E5__4 == hostInfos.Count - 1;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer = default;
					buffer[0] = ("index", _003Cj_003E5__4);
					buffer[1] = ("retryIndex", _003Ci_003E5__3);
					buffer[2] = ("host", host);
					buffer[3] = ("port", val2.port);
					buffer[4] = ("hasHttp", item);
					buffer[5] = ("showConfirmBox", flag2);
					instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-连接网关(不开启测速)", (ReadOnlySpan<(string, object)>)buffer);
					val = ConnectGateWayInternal(token, host, val2.port, flag2, pickByDetection: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConnectGatewayWithoutDetection_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_01d6;
				}
				int num2 = _003Ci_003E5__3 + 1;
				_003Ci_003E5__3 = num2;
				goto IL_021f;
				IL_01d6:
				flag = val.GetResult();
				if (!flag)
				{
					num2 = _003Cj_003E5__4 + 1;
					_003Cj_003E5__4 = num2;
					goto IL_01f7;
				}
				result = flag;
				goto end_IL_0007;
				IL_021f:
				if (_003Ci_003E5__3 < _003CretryCount_003E5__2)
				{
					_003Cj_003E5__4 = 0;
					goto IL_01f7;
				}
				result = flag;
				end_IL_0007:;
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
	private struct _003CResolveHostToIp_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public string host;

		private TimerHandle _003CtimeoutHandle_003E5__2;

		private Awaiter<(int winArgumentIndex, string result1, string result2)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				Awaiter<(int, string, string)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				UniTaskCompletionSource<string> dnsTcs;
				if (!IsIPv4(host) && !IsIPv6(host))
				{
					dnsTcs = new UniTaskCompletionSource<string>();
					UKuroDNS.DNSResolution(host, ref FName.NAME_None, DelegateUtils.ToManualReleaseDelegate<FDNSResolutionDelegate>((Delegate)new Action<int, TArray<string>>(Callback)));
					UniTaskCompletionSource<string> timeoutTcs = new UniTaskCompletionSource<string>();
					_003CtimeoutHandle_003E5__2 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						timeoutTcs.TrySetResult("");
					}), 1000f, (Stat)null, (string)null, true, 1f);
					val = UniTask.WhenAny<string, string>(dnsTcs.Task, timeoutTcs.Task).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, string, string)>, _003CResolveHostToIp_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				result = host;
				goto end_IL_0007;
				IL_0109:
				var (num2, text, _) = val.GetResult();
				TimerSystem.Instance.Remove(_003CtimeoutHandle_003E5__2);
				result = ((num2 == 0) ? text : "");
				end_IL_0007:
				void Callback(int ErrorCode, TArray<string> addr)
				{
					string text2 = "";
					if (ErrorCode == 0 && addr != null && addr.Num() > 0)
					{
						text2 = addr.Get(0);
					}
					DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int, TArray<string>>(Callback));
					dnsTcs.TrySetResult(text2);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtimeoutHandle_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtimeoutHandle_003E5__2 = null;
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

	private const string HTTP_PREFIX_STRING = "http://";

	private const string HTTPS_PREFIX_STRING = "https://";

	private static LoginGatewayController? _Instance;

	public static LoginGatewayController Instance => _Instance;

	public bool SupportIpv6Address()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> val = new TArray<string>();
		UKuroStaticLibrary.GetLocalHostAddresses(ref val, false);
		if (val == null)
		{
			return false;
		}
		Enumerator<string> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Contains(':'))
				{
					return true;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CConnectGateWay_003Ed__3))]
	public UniTask<bool> ConnectGateWay(string token, List<NetHostInfo> hostInfos, GatewayLatencyConfigVo? gatewayLatencyConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CConnectGateWay_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj.hostInfos = hostInfos;
		obj.gatewayLatencyConfig = gatewayLatencyConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConnectGateWay_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CConnectGatewayWithoutDetection_003Ed__4))]
	public static UniTask<bool> ConnectGatewayWithoutDetection(string token, List<NetHostInfo> hostInfos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CConnectGatewayWithoutDetection_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.token = token;
		obj.hostInfos = hostInfos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConnectGatewayWithoutDetection_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CConnectGateWayWithDetection_003Ed__5))]
	public static UniTask<bool> ConnectGateWayWithDetection(string token, List<NetHostInfo> hostInfos, GatewayLatencyConfigVo gatewayLatencyConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CConnectGateWayWithDetection_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.token = token;
		obj.hostInfos = hostInfos;
		obj.gatewayLatencyConfig = gatewayLatencyConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConnectGateWayWithDetection_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static (string Host, bool HasHttp) RemoveHttpPrefix(string host)
	{
		if (host.StartsWith("http://"))
		{
			return (Host: host.Substring("http://".Length), HasHttp: true);
		}
		if (host.StartsWith("https://"))
		{
			return (Host: host.Substring("https://".Length), HasHttp: true);
		}
		return (Host: host, HasHttp: false);
	}

	private static bool IsIPv4(string host)
	{
		return Regex.IsMatch(host, "^(\\d{1,3}\\.){3}\\d{1,3}$");
	}

	private static bool IsIPv6(string host)
	{
		if (host.Contains(':'))
		{
			return !host.Contains("://");
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CResolveHostToIp_003Ed__9))]
	public static UniTask<string> ResolveHostToIp(string host)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResolveHostToIp_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj.host = host;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResolveHostToIp_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CConnectGateWayInternal_003Ed__10))]
	private static UniTask<bool> ConnectGateWayInternal(string token, string host, int port, bool showConfirmBox, bool pickByDetection, List<LoginGateWayDetection>? detections = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CConnectGateWayInternal_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.token = token;
		obj.host = host;
		obj.port = port;
		obj.showConfirmBox = showConfirmBox;
		obj.pickByDetection = pickByDetection;
		obj.detections = detections;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConnectGateWayInternal_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static LoginGatewayController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LoginGatewayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoginGatewayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
