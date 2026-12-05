using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.NetworkDetection;

public class LauncherNetworkDetectionController : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartDetection_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		public INetworkDetectionEntry entry;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private Awaiter<INetworkDetectionPingResult> _003C_003Eu__2;

		private Awaiter<INetworkDetectionHttpResult> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionResult result;
			try
			{
				Awaiter<INetworkDetectionPingResult> val3;
				Awaiter<INetworkDetectionHttpResult> val2;
				Awaiter<INetworkDetectionResult> val;
				switch (num)
				{
				default:
				{
					INetworkDetectionResult networkDetectionResult = new INetworkDetectionResult
					{
						Success = false
					};
					if (launcherNetworkDetectionController.CheckDetectionConfig())
					{
						LauncherLog.Instance.Debug("[网络检测]->开始检测", ("EntryType", (object)entry.Type));
						switch (entry.Type)
						{
						case ENetworkDetectionType.Proxy:
							result = launcherNetworkDetectionController.StartProxyDetect();
							goto end_IL_000e;
						case ENetworkDetectionType.Domain:
							break;
						case ENetworkDetectionType.Ping:
							goto IL_011b;
						case ENetworkDetectionType.Http:
							goto IL_0183;
						case ENetworkDetectionType.UdpPort:
							goto IL_01eb;
						case ENetworkDetectionType.TraceRoute:
							goto IL_0253;
						default:
							LauncherLog.Instance.Debug("[网络检测]->没有注册对应的网络检测类型", ("EntryType", (object)entry.Type));
							result = networkDetectionResult;
							goto end_IL_000e;
						}
						val = launcherNetworkDetectionController.StartDomainDetect().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartDetection_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_010e;
					}
					result = networkDetectionResult;
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0176;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01de;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0246;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_010e:
					result = val.GetResult();
					goto end_IL_000e;
					IL_01de:
					result = val2.GetResult();
					goto end_IL_000e;
					IL_0253:
					val = launcherNetworkDetectionController.StartTraceRouteDetect().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartDetection_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0176:
					result = val3.GetResult();
					goto end_IL_000e;
					IL_01eb:
					val = launcherNetworkDetectionController.StartUdpDetect().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartDetection_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0246;
					IL_011b:
					val3 = launcherNetworkDetectionController.StartPingDetect().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionPingResult>, _003CStartDetection_003Ed__11>(ref val3, ref this);
						return;
					}
					goto IL_0176;
					IL_0246:
					result = val.GetResult();
					goto end_IL_000e;
					IL_0183:
					val2 = launcherNetworkDetectionController.StartHttpsDetect().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionHttpResult>, _003CStartDetection_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_01de;
				}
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
	private struct _003CStartDomainDetect_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionResult result2;
			try
			{
				Awaiter<INetworkDetectionResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				}
				LauncherNetworkDetectionController launcherNetworkDetectionController2 = _003C_003E4__this;
				INetworkDetectionResult result = new INetworkDetectionResult
				{
					Success = false
				};
				UniTaskCompletionSource<INetworkDetectionResult> tcs;
				if (launcherNetworkDetectionController.SkipDomainDetect())
				{
					result.Success = true;
					result2 = result;
				}
				else
				{
					string ip = launcherNetworkDetectionController.NetworkDetectionConfig.ip;
					if (ip != null)
					{
						string text = Regex.Replace(ip, "^https?:\\/\\/", "");
						tcs = new UniTaskCompletionSource<INetworkDetectionResult>();
						launcherNetworkDetectionController.OnResolveDomainName = OnResolve;
						FResolveDomainDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FResolveDomainDelegate>((Delegate)launcherNetworkDetectionController.OnResolveDomainName);
						UKuroNetworkDetection.ResolveDomainName(text, val2);
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartDomainDetect_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_010b;
					}
					result2 = result;
				}
				goto end_IL_000e;
				IL_010b:
				result2 = val.GetResult();
				end_IL_000e:
				void OnResolve(int errorCode)
				{
					if (launcherNetworkDetectionController2.OnResolveDomainName == null)
					{
						tcs.TrySetResult(result);
					}
					else
					{
						DelegateUtils.ReleaseManualReleaseDelegate(launcherNetworkDetectionController2.OnResolveDomainName);
						result.Code = errorCode;
						result.Success = errorCode == 0;
						tcs.TrySetResult(result);
					}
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
	private struct _003CStartGateWayUdpReachable_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionResult result2;
			try
			{
				Awaiter<INetworkDetectionResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				}
				LauncherLog.Instance.Debug("[网络检测]->开始网关Udp端口检测", default(ReadOnlySpan<(string, object)>));
				INetworkDetectionResult result = new INetworkDetectionResult
				{
					Success = true
				};
				List<string> list = new List<string>();
				if (launcherNetworkDetectionController.LoginNetworkDetectionConfig != null)
				{
					list.AddRange(launcherNetworkDetectionController.LoginNetworkDetectionConfig.Hosts);
					LauncherLog.Instance.Debug("[网络检测]->网关Udp端口检测", ("urlList", (object)list));
				}
				int[] udpPort = launcherNetworkDetectionController.NetworkDetectionConfig.UdpPort;
				if (list.Count > 0 && udpPort != null)
				{
					LauncherLog.Instance.Debug("[网络检测]->网关Udp端口检测", ("urlList", (object)list));
					string text = ((object)UKismetGuidLibrary.NewGuid()/*cast due to constrained. prefix*/).ToString();
					string payload = ((!string.IsNullOrEmpty(launcherNetworkDetectionController.GateWayUdpCheckUid)) ? (launcherNetworkDetectionController.GateWayUdpCheckUid + "_" + text) : ("_" + text));
					UniTaskCompletionSource<INetworkDetectionResult> tcs = new UniTaskCompletionSource<INetworkDetectionResult>();
					launcherNetworkDetectionController.CheckGateWayDdpReachable(list, 0, udpPort, payload, (bool success, int error) =>
					{
						result.Success = success;
						result.Code = error;
						tcs.TrySetResult(result);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartGateWayUdpReachable_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0195;
				}
				result.Success = false;
				result.Code = -1;
				result2 = result;
				goto end_IL_000e;
				IL_0195:
				result2 = val.GetResult();
				end_IL_000e:;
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
	private struct _003CStartHttpsDetect_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionHttpResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		private INetworkDetectionHttpResult _003Cresult_003E5__2;

		private string _003Curl_003E5__3;

		private Dictionary<string, string> _003Cheader_003E5__4;

		private int _003Ci_003E5__5;

		private Awaiter<IHttpPostResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionHttpResult result;
			try
			{
				if (num != 0)
				{
					_003Cresult_003E5__2 = new INetworkDetectionHttpResult
					{
						Success = false,
						Results = new List<IHttpPostResult>()
					};
					_003Curl_003E5__3 = (launcherNetworkDetectionController.LoginServersData.ip.StartsWith("http") ? (launcherNetworkDetectionController.LoginServersData.ip + "/api/ping") : ("http://" + launcherNetworkDetectionController.LoginServersData.ip + ":5500/api/ping"));
					_003Cheader_003E5__4 = new Dictionary<string, string> { ["Content-Type"] = "application/json" };
					_003Ci_003E5__5 = 0;
					goto IL_016e;
				}
				Awaiter<IHttpPostResult> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0117;
				IL_016e:
				if (_003Ci_003E5__5 < 3)
				{
					val = LauncherHttp.PostAsync(_003Curl_003E5__3, "", _003Cheader_003E5__4, 2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IHttpPostResult>, _003CStartHttpsDetect_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0117;
				}
				result = _003Cresult_003E5__2;
				goto end_IL_000e;
				IL_0117:
				IHttpPostResult result2 = val.GetResult();
				_003Cresult_003E5__2.Results.Add(result2);
				if (result2.Success)
				{
					_003Cresult_003E5__2.Success = true;
				}
				else
				{
					_003Cresult_003E5__2.Code = result2.Code;
				}
				int num2 = _003Ci_003E5__5 + 1;
				_003Ci_003E5__5 = num2;
				goto IL_016e;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = null;
				_003Curl_003E5__3 = null;
				_003Cheader_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = null;
			_003Curl_003E5__3 = null;
			_003Cheader_003E5__4 = null;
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
	private struct _003CStartPingDetect_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionPingResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		private INetworkDetectionPingResult _003Cresult_003E5__2;

		private INetworkDetectionPingResult _003C_003E7__wrap2;

		private Awaiter<IBatchPingResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionPingResult result2;
			try
			{
				Awaiter<IBatchPingResult> val;
				if (num != 0)
				{
					_003Cresult_003E5__2 = new INetworkDetectionPingResult
					{
						Success = false
					};
					string pingUrl = launcherNetworkDetectionController.NetworkDetectionConfig.PingUrl;
					if (pingUrl == null)
					{
						goto IL_0114;
					}
					_003C_003E7__wrap2 = _003Cresult_003E5__2;
					val = NetworkDetectionPingMgr.BatchPing(pingUrl, 2, 10).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IBatchPingResult>, _003CStartPingDetect_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IBatchPingResult result = val.GetResult();
				_003C_003E7__wrap2.Result = result;
				_003C_003E7__wrap2 = null;
				_003Cresult_003E5__2.Success = _003Cresult_003E5__2.Result.Loss < 1f;
				_003Cresult_003E5__2.Code = (_003Cresult_003E5__2.Success ? new int?(-1) : ((int?)null));
				launcherNetworkDetectionController.PingResultCacheForLog = _003Cresult_003E5__2;
				goto IL_0114;
				IL_0114:
				result2 = _003Cresult_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = null;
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
	private struct _003CStartTraceRouteDetect_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionResult result2;
			try
			{
				Awaiter<INetworkDetectionResult> val;
				if (num != 0)
				{
					INetworkDetectionResult result = new INetworkDetectionResult
					{
						Success = true
					};
					List<string> loginUrlList = launcherNetworkDetectionController.LoginServersData.LoginUrl;
					if (launcherNetworkDetectionController.LoginNetworkDetectionConfig != null)
					{
						loginUrlList = launcherNetworkDetectionController.LoginNetworkDetectionConfig.Hosts;
					}
					UniTaskCompletionSource<INetworkDetectionResult> tcs = new UniTaskCompletionSource<INetworkDetectionResult>();
					launcherNetworkDetectionController.CheckLoginUrlReachable(loginUrlList, 0, (bool isReachable) =>
					{
						result.Success = isReachable;
						tcs.TrySetResult(result);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartTraceRouteDetect_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result2 = val.GetResult();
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
	private struct _003CStartUdpCheckPingUrlList_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionResult result2;
			try
			{
				Awaiter<INetworkDetectionResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				INetworkDetectionResult result = new INetworkDetectionResult
				{
					Success = true
				};
				List<string> list = new List<string> { launcherNetworkDetectionController.NetworkDetectionConfig.PingUrl };
				int[] udpPort = launcherNetworkDetectionController.NetworkDetectionConfig.UdpPort;
				if (list.Count > 0 && udpPort != null)
				{
					UniTaskCompletionSource<INetworkDetectionResult> tcs = new UniTaskCompletionSource<INetworkDetectionResult>();
					launcherNetworkDetectionController.CheckDetectUdp(list, 0, udpPort, (bool success, int error) =>
					{
						result.Success = success;
						result.Code = error;
						tcs.TrySetResult(result);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartUdpCheckPingUrlList_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00e4;
				}
				result.Success = false;
				result.Code = -1;
				result2 = result;
				goto end_IL_000e;
				IL_00e4:
				result2 = val.GetResult();
				end_IL_000e:;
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
	private struct _003CStartUdpDetect_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<INetworkDetectionResult> _003C_003Et__builder;

		public LauncherNetworkDetectionController _003C_003E4__this;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherNetworkDetectionController launcherNetworkDetectionController = _003C_003E4__this;
			INetworkDetectionResult result;
			try
			{
				Awaiter<INetworkDetectionResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0196;
				}
				LauncherLog.Instance.Debug("[网络检测]->开始Udp端口检测", default(ReadOnlySpan<(string, object)>));
				List<string> list = new List<string>();
				int[] udpPort = launcherNetworkDetectionController.NetworkDetectionConfig.UdpPort;
				if (launcherNetworkDetectionController.LoginNetworkDetectionConfig != null)
				{
					list.AddRange(launcherNetworkDetectionController.LoginNetworkDetectionConfig.Hosts);
				}
				else
				{
					list.Add(launcherNetworkDetectionController.NetworkDetectionConfig.PingUrl);
				}
				LauncherLog.Instance.Debug("[网络检测]->Udp端口检测", ("pingUrl", (object)list));
				if (launcherNetworkDetectionController.LoginNetworkDetectionConfig != null && launcherNetworkDetectionController.LoginNetworkDetectionConfig.Hosts.Count > 0)
				{
					launcherNetworkDetectionController.GateWayUdpCheckState = true;
					val = launcherNetworkDetectionController.StartGateWayUdpReachable().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartUdpDetect_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0116;
				}
				if (list.Count > 0 && udpPort != null)
				{
					val = launcherNetworkDetectionController.StartUdpCheckPingUrlList().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CStartUdpDetect_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0196;
				}
				result = new INetworkDetectionResult
				{
					Success = false,
					Code = -1
				};
				goto end_IL_000e;
				IL_0116:
				INetworkDetectionResult result2 = val.GetResult();
				launcherNetworkDetectionController.GateWayUdpCheckState = false;
				launcherNetworkDetectionController.StartUdpCheckPingUrlList();
				result = result2;
				goto end_IL_000e;
				IL_0196:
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

	private const int TIME_OUT = 2;

	private INetworkDetectionConfig? NetworkDetectionConfig;

	private ILoginServersData? LoginServersData;

	private Action<int>? OnResolveDomainName;

	public INetworkDetectionPingResult? PingResultCacheForLog;

	public ILoginNetworkDetectionConfig? LoginNetworkDetectionConfig;

	private string? GateWayUdpCheckUid;

	private bool GateWayUdpCheckState;

	private static LauncherNetworkDetectionController? _instance;

	public static LauncherNetworkDetectionController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherNetworkDetectionController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool SetDetectionConfig(ILoginServersData data)
	{
		if (LoginServersData != data)
		{
			string detectionConfig = UKuroNetworkDetection.GetDetectionConfig(data.name);
			try
			{
				INetworkDetectionConfig networkDetectionConfig = LauncherJson.Parse<INetworkDetectionConfig>(detectionConfig, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});
				if (networkDetectionConfig != null && CheckDetectionConfigEntryValidate(data, networkDetectionConfig, log: true))
				{
					LoginServersData = data;
					NetworkDetectionConfig = networkDetectionConfig;
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("loginServersData", data);
				buffer[1] = ("error", ex.Message);
				buffer[2] = ("detectionConfigJson", detectionConfig);
				instance.Error("网络检测->SetDetectionConfig执行异常", buffer);
				return false;
			}
		}
		return true;
	}

	private bool CheckDetectionConfigEntryValidate(ILoginServersData data, INetworkDetectionConfig detectionConfig, bool log = false)
	{
		string pingUrl = detectionConfig.PingUrl;
		int[] udpPort = detectionConfig.UdpPort;
		if (string.IsNullOrEmpty(pingUrl) || udpPort == null || udpPort.Length == 0)
		{
			if (log)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("loginServersData", data);
				buffer[1] = ("detectionConfig", detectionConfig);
				buffer[2] = ("pingUrl", pingUrl);
				buffer[3] = ("udpPortArray", udpPort);
				instance.Error("网络检测->SetDetectionConfig执行异常,检测条目配置缺失", buffer);
			}
			return false;
		}
		return true;
	}

	private bool CheckDetectionConfig()
	{
		if (NetworkDetectionConfig == null)
		{
			LauncherLog.Instance.Debug("[网络检测]->没有拉取网络检测配置", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CStartDetection_003Ed__11))]
	public UniTask<INetworkDetectionResult> StartDetection(INetworkDetectionEntry entry)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartDetection_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionResult>.Create();
		obj._003C_003E4__this = this;
		obj.entry = entry;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartDetection_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public INetworkDetectionResult StartProxyDetect()
	{
		string currentProxyAddress = UKuroNetworkDetection.GetCurrentProxyAddress();
		bool flag = string.IsNullOrEmpty(currentProxyAddress);
		return new INetworkDetectionProxyResult
		{
			Success = flag,
			Address = currentProxyAddress,
			Code = ((!flag) ? (-1) : 0)
		};
	}

	public bool SkipDomainDetect()
	{
		string ip = NetworkDetectionConfig.ip;
		if (ip != null)
		{
			return !ip.StartsWith("http");
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CStartDomainDetect_003Ed__14))]
	public UniTask<INetworkDetectionResult> StartDomainDetect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartDomainDetect_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartDomainDetect_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ForceStopDomainDetect()
	{
		UKuroNetworkDetection.ResolveDomainFinish();
		if (OnResolveDomainName != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(OnResolveDomainName);
			OnResolveDomainName = null;
		}
	}

	[AsyncStateMachine(typeof(_003CStartPingDetect_003Ed__16))]
	public UniTask<INetworkDetectionPingResult> StartPingDetect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartPingDetect_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionPingResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartPingDetect_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartHttpsDetect_003Ed__17))]
	public UniTask<INetworkDetectionHttpResult> StartHttpsDetect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartHttpsDetect_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionHttpResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartHttpsDetect_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool GetGateWayUdpCheckState()
	{
		return GateWayUdpCheckState;
	}

	[AsyncStateMachine(typeof(_003CStartUdpDetect_003Ed__19))]
	public UniTask<INetworkDetectionResult> StartUdpDetect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartUdpDetect_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartUdpDetect_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetGateWayCheckInfo(ILoginNetworkDetectionConfig? data, string uid)
	{
		if (data != null && data.Hosts.TrueForAll((string host) => !string.IsNullOrEmpty(host)))
		{
			LoginNetworkDetectionConfig = data;
		}
		GateWayUdpCheckUid = uid;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("data", data);
		buffer[1] = ("uid", uid);
		instance.Debug("[网络检测]->设置网关检测信息", buffer);
	}

	[AsyncStateMachine(typeof(_003CStartGateWayUdpReachable_003Ed__21))]
	private UniTask<INetworkDetectionResult> StartGateWayUdpReachable()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartGateWayUdpReachable_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartGateWayUdpReachable_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartUdpCheckPingUrlList_003Ed__22))]
	private UniTask<INetworkDetectionResult> StartUdpCheckPingUrlList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartUdpCheckPingUrlList_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartUdpCheckPingUrlList_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckGateWayDdpReachable(List<string> urlList, int index, int[] udpPortArray, string payload, Action<bool, int> callBack)
	{
		string text = urlList[index];
		if (text != null)
		{
			FTestUdpResultDelegate val = DelegateUtils.ToManualReleaseDelegate<FTestUdpResultDelegate>((Delegate)new Action<int, int>(CheckCallback));
			TArray<int> val2 = new TArray<int>();
			int[] array = udpPortArray;
			foreach (int num in array)
			{
				val2.Add(num);
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("url", text);
			buffer[1] = ("payload", payload);
			instance.Info("[网络检测]->网关Udp端口检测", buffer);
			UKuroNetworkDetection.GatewayUdpReachable(text, ref val2, payload, val);
		}
		void CheckCallback(int successCount, int lastError)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<int, int>(CheckCallback));
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("successCount", successCount);
			buffer2[1] = ("lastError", lastError);
			instance2.Debug("[网络检测]->网关Udp端口检测", buffer2);
			bool flag = successCount > 0;
			if (!flag && index < urlList.Count - 1)
			{
				CheckGateWayDdpReachable(urlList, index + 1, udpPortArray, payload, callBack);
			}
			else
			{
				callBack(flag, lastError);
			}
		}
	}

	private void CheckDetectUdp(List<string> urlList, int index, int[] udpPortArray, Action<bool, int> callBack)
	{
		string url = urlList[index];
		if (url != null)
		{
			FTestUdpResultDelegate val = DelegateUtils.ToManualReleaseDelegate<FTestUdpResultDelegate>((Delegate)new Action<int, int>(CheckCallback));
			TArray<int> val2 = new TArray<int>();
			int[] array = udpPortArray;
			foreach (int num in array)
			{
				val2.Add(num);
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("url", url);
			buffer[1] = ("portUeArray", val2);
			instance.Debug("[网络检测]->UdpPort检测", buffer);
			UKuroNetworkDetection.TestUdpReachable(url, ref val2, val);
		}
		void CheckCallback(int successCount, int lastError)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<int, int>(CheckCallback));
			bool flag = successCount > 0;
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("url", url);
			buffer2[1] = ("index", index);
			buffer2[2] = ("isReachable", flag);
			buffer2[3] = ("successCount", successCount);
			buffer2[4] = ("lastError", lastError);
			instance2.Debug("[网络检测]->UdpPort检测Finish", buffer2);
			UKuroNetworkDetection.DetectionFinish(flag);
			if (!flag && index < urlList.Count - 1)
			{
				CheckDetectUdp(urlList, index + 1, udpPortArray, callBack);
			}
			else
			{
				callBack(flag, lastError);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CStartTraceRouteDetect_003Ed__25))]
	public UniTask<INetworkDetectionResult> StartTraceRouteDetect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartTraceRouteDetect_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<INetworkDetectionResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartTraceRouteDetect_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckLoginUrlReachable(List<string> loginUrlList, int index, Action<bool> callBack)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		string url = loginUrlList[index];
		if (url != null)
		{
			string text = ExtractDomain(url);
			FTracerouteDelegate val = DelegateUtils.ToManualReleaseDelegate<FTracerouteDelegate>((Delegate)new Action<bool>(CheckCallback));
			new UKuroTraceroute().Traceroute(text, val);
		}
		void CheckCallback(bool isReachable)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool>(CheckCallback));
			if (!isReachable && index < loginUrlList.Count - 1)
			{
				CheckLoginUrlReachable(loginUrlList, index + 1, callBack);
			}
			else
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("url", url);
				buffer[1] = ("index", index);
				buffer[2] = ("isReachable", isReachable);
				instance.Debug("[网络检测]->TraceRoute Finish", buffer);
				callBack(isReachable);
			}
		}
	}

	private string ExtractDomain(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return "";
		}
		string input2 = input.Trim();
		input2 = Regex.Replace(input2, "^[a-zA-Z][a-zA-Z0-9+.-]*:\\/\\/", "");
		input2 = Regex.Split(input2, "[/?#]")[0];
		if (string.IsNullOrEmpty(input2))
		{
			return "";
		}
		input2 = Regex.Replace(input2, ":\\d+$", "");
		return Regex.Replace(input2, "^www\\.", "", RegexOptions.IgnoreCase);
	}

	public bool IsGlobalPlayer()
	{
		return BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
	}

	public void ReportDetectionLog(LauncherNetworkDetectionBaseLog logData)
	{
		HotPatchLogReport.Instance.ReportNetworkDetection(logData);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherNetworkDetectionController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherNetworkDetectionController()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
