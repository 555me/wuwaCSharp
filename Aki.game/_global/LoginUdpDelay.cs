using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using CSharpScript.Core.Common;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.ThinkDataReport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LoginUdpDelay : IStaticVariableResetter
{
	public enum AddressType
	{
		IPv4,
		IPv6,
		Domain,
		Unknown
	}

	public class Payload
	{
		public required string traceId;

		public required string clientIp;

		public required long timestamp;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public UniTaskCompletionSource<(bool IsSuccess, string Response)> completion;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetDomianIp_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TArray<string>> _003C_003Et__builder;

		public string address;

		private Awaiter<TArray<string>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TArray<string> result;
			try
			{
				Awaiter<TArray<string>> val2;
				if (num != 0)
				{
					string address = this.address;
					UniTaskCompletionSource<TArray<string>> tcs = new UniTaskCompletionSource<TArray<string>>();
					Action<int, TArray<string>> callback = null;
					callback = (int ErrorCode, TArray<string> addr) =>
					{
						if (ErrorCode != 0)
						{
							Log.Instance.Info((ELogModule)55, (ELogAuthor)99, $"DNSResolution failed for {address}, error code: {ErrorCode}", default(ReadOnlySpan<(string, object)>));
						}
						tcs.TrySetResult(addr);
						DelegateUtils.ReleaseManualReleaseDelegate((Delegate)callback);
					};
					string text = address;
					FName val = new FName("");
					UKuroDNS.DNSResolution(text, ref val, DelegateUtils.ToManualReleaseDelegate<FDNSResolutionDelegate>((Delegate)callback));
					val2 = tcs.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TArray<string>>, _003CGetDomianIp_003Ed__17>(ref val2, ref this);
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
	private struct _003CGetIP_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<(string, IUdpProbe)>> _003C_003Et__builder;

		public List<IUdpProbe> address;

		private Awaiter<List<(string, IUdpProbe)>[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<(string, IUdpProbe)> result2;
			try
			{
				Awaiter<List<(string, IUdpProbe)>[]> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<List<(string, IUdpProbe)>>(EnumerableAsyncExtensions.Select<IUdpProbe, List<(string, IUdpProbe)>>((IEnumerable<IUdpProbe>)address, (Func<IUdpProbe, UniTask<List<(string, IUdpProbe)>>>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003CGetIP_003Eb__18_0_003Ed))] (IUdpProbe address) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec._003C_003CGetIP_003Eb__18_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<(string, IUdpProbe)>>.Create();
						obj.address = address;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CGetIP_003Eb__18_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}))).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<(string, IUdpProbe)>[]>, _003CGetIP_003Ed__18>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				List<(string, IUdpProbe)>[] result = val.GetResult();
				List<(string, IUdpProbe)> list = new List<(string, IUdpProbe)>();
				List<(string, IUdpProbe)>[] array = result;
				foreach (List<(string, IUdpProbe)> collection in array)
				{
					list.AddRange(collection);
				}
				result2 = list;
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
	private struct _003CInitClientIp_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int probeVersion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected Obj, but got Unknown
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0176;
				}
				int probeVersion = this.probeVersion;
				string text = ((!KuroSdkController.Instance.CanUseSdk() && !PlatformSdkManagerNew.Instance.IsSdkOn) ? LoginModel.Instance.GetServerIp() : LoginServerModel.Instance.GetCurrentSelectServerIp());
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = (text.StartsWith("http") ? (text + "/api/ping") : $"http://{text}:{5500}/api/ping");
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					Action<bool, int, string> action = (bool isSuccess, int httpResponseCode, string data) =>
					{
						if (probeVersion != ProbeState.Version)
						{
							tcs.TrySetResult();
						}
						else
						{
							if (isSuccess)
							{
								Dictionary<string, object> dictionary = Json.Decode<Dictionary<string, object>>(data, (JsonSerializerOptions)null);
								if (dictionary != null && dictionary.ContainsKey("clientIp"))
								{
									ClientIp = dictionary["clientIp"].ToString();
									Log.Instance.Info((ELogModule)55, (ELogAuthor)99, "get client ip success", default(ReadOnlySpan<(string, object)>));
								}
							}
							else
							{
								Log.Instance.Info((ELogModule)55, (ELogAuthor)99, $"get client ip failed, http code: {httpResponseCode}", default(ReadOnlySpan<(string, object)>));
							}
							tcs.TrySetResult();
						}
					};
					Http.Get(text2, new Dictionary<string, string> { { "Content-Type", "application/json" } }, action, (float?)null);
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitClientIp_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0176;
				}
				Log.Instance.Info((ELogModule)55, (ELogAuthor)99, "server ip is undefined", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_0176:
				val.GetResult();
				end_IL_0007:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitProbeInfo_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int probeVersion;

		private IUdpRegion _003CudpDelayConfig_003E5__2;

		private List<(string, IUdpProbe)> _003Cprobes_003E5__3;

		private Awaiter<List<(string, IUdpProbe)>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<List<(string, IUdpProbe)>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cb;
				}
				EntryJson cdnReturnConfigInfo = BaseConfigController.Instance.GetCdnReturnConfigInfo();
				if (cdnReturnConfigInfo == null)
				{
					Log.Instance.Info((ELogModule)55, (ELogAuthor)99, "udp delay config is undefined", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					string text = ((!LoginController.Instance.IsGlobalSdkLoginMode()) ? "CN" : (LoginServerModel.Instance.CurrentSelectServerData.Region ?? ""));
					_003CudpDelayConfig_003E5__2 = cdnReturnConfigInfo.UdpDelay?[text];
					if (_003CudpDelayConfig_003E5__2 != null)
					{
						_003Cprobes_003E5__3 = new List<(string, IUdpProbe)>();
						List<IUdpProbe> list = new List<IUdpProbe>();
						List<IUdpProbe>.Enumerator enumerator = _003CudpDelayConfig_003E5__2.Probe.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								IUdpProbe current = enumerator.Current;
								switch (GetAddressType(current.ip))
								{
								case AddressType.IPv4:
								case AddressType.IPv6:
									_003Cprobes_003E5__3.Add((current.ip, current));
									break;
								case AddressType.Domain:
									list.Add(current);
									break;
								default:
									Log.Instance.Info((ELogModule)55, (ELogAuthor)99, "invalid udp probe address: " + current.ip + ", skip", default(ReadOnlySpan<(string, object)>));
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
						val = GetIP(list).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<(string, IUdpProbe)>>, _003CInitProbeInfo_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_01cb;
					}
					Log.Instance.Info((ELogModule)55, (ELogAuthor)99, "not found udp delay config for region: " + text, default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_0007;
				IL_01cb:
				List<(string, IUdpProbe)> result = val.GetResult();
				if (probeVersion == ProbeState.Version)
				{
					_003Cprobes_003E5__3.AddRange(result);
					UdpRegionCfg = _003CudpDelayConfig_003E5__2;
					UdpProbe = _003Cprobes_003E5__3;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CudpDelayConfig_003E5__2 = null;
				_003Cprobes_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CudpDelayConfig_003E5__2 = null;
			_003Cprobes_003E5__3 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CProbeRoundAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int probeVersion;

		private (string, IUdpProbe)[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private (string, IUdpProbe) _003CsrvInfo_003E5__4;

		private long _003CsendTs_003E5__5;

		private Awaiter<(bool IsSuccess, string Response)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_0057;
				}
				(string, IUdpProbe)[] array = default;
				if (!ProbeState.RoundRunning && probeVersion == ProbeState.Version && UdpProbe != null && UdpProbe.Count != 0)
				{
					array = UdpProbe.ToArray();
					ProbeState.RoundRunning = true;
					goto IL_0057;
				}
				goto end_IL_0007;
				IL_0057:
				try
				{
					if (num != 0)
					{
						_003C_003E7__wrap1 = array;
						_003C_003E7__wrap2 = 0;
						goto IL_03eb;
					}
					Awaiter<(bool, string)> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0169;
					IL_03fe:
					_003C_003E7__wrap1 = null;
					goto end_IL_0057;
					IL_0169:
					(bool, string) result = val.GetResult();
					if (probeVersion == ProbeState.Version)
					{
						if (result.Item1)
						{
							long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - _003CsendTs_003E5__5;
							Dictionary<string, object> dictionary = new Dictionary<string, object>
							{
								{ "traceId", TraceId },
								{ "clientIp", ClientIp },
								{
									"serverIp",
									_003CsrvInfo_003E5__4.Item2.ip
								},
								{
									"port",
									_003CsrvInfo_003E5__4.Item2.port
								},
								{ "cdnCfg", _003CsrvInfo_003E5__4.Item1 },
								{ "delay", num2 }
							};
							if (_003CsrvInfo_003E5__4.Item2.ext != null)
							{
								Dictionary<string, string>.Enumerator enumerator = _003CsrvInfo_003E5__4.Item2.ext.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										KeyValuePair<string, string> current = enumerator.Current;
										dictionary[current.Key] = current.Value;
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
							ThinkDataLaunchReporter.Instance.Report("UDP_PROBE", JsonSerializer.Serialize(dictionary));
							Log.Instance.Info((ELogModule)55, (ELogAuthor)99, $"udp delay ip: {_003CsrvInfo_003E5__4.Item2.ip}, {num2} ms, cdn config: {_003CsrvInfo_003E5__4.Item1}, traceID: {TraceId}", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							Log.Instance.Info((ELogModule)55, (ELogAuthor)99, $"udp delay failed, msg: {result.Item2}, ip: {_003CsrvInfo_003E5__4.Item2.ip}, cdn config: {_003CsrvInfo_003E5__4.Item1}", default(ReadOnlySpan<(string, object)>));
						}
						_003CsrvInfo_003E5__4 = default;
						_003C_003E7__wrap2++;
						goto IL_03eb;
					}
					goto IL_03fe;
					IL_03eb:
					if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
					{
						_003CsrvInfo_003E5__4 = _003C_003E7__wrap1[_003C_003E7__wrap2];
						_003C_003Ec__DisplayClass26_0 obj = new _003C_003Ec__DisplayClass26_0();
						if (probeVersion == ProbeState.Version)
						{
							_003CsendTs_003E5__5 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
							string text = GenUdpPayload(_003CsendTs_003E5__5);
							obj.completion = new UniTaskCompletionSource<(bool, string)>();
							UKuroUdp.SendUdpMessage(_003CsrvInfo_003E5__4.Item2.ip, _003CsrvInfo_003E5__4.Item2.port, text, 512, DelegateUtils.ToManualReleaseDelegate<FUdpDelegate>((Delegate)new Action<bool, string>(obj._003CProbeRoundAsync_003Eg__udpCallback_007C0)));
							val = obj.completion.Task.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, string)>, _003CProbeRoundAsync_003Ed__26>(ref val, ref this);
								return;
							}
							goto IL_0169;
						}
					}
					goto IL_03fe;
					end_IL_0057:;
				}
				finally
				{
					if (num < 0)
					{
						ProbeState.RoundRunning = false;
					}
				}
				end_IL_0007:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private int _003CprobeVersion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0137;
					}
					_003CprobeVersion_003E5__2 = ++ProbeState.Version;
					if (TimerId != null)
					{
						TimerSystem.RealTimeInstance.Remove(TimerId);
						TimerId = null;
					}
					ClientIp = "anonymous";
					UdpRegionCfg = null;
					UdpProbe = null;
					InitTraceId();
					val2 = InitClientIp(_003CprobeVersion_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__19>(ref val, ref this);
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
				if (_003CprobeVersion_003E5__2 == ProbeState.Version)
				{
					val2 = InitProbeInfo(_003CprobeVersion_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0137;
				}
				goto end_IL_0007;
				IL_0137:
				val.GetResult();
				if (_003CprobeVersion_003E5__2 == ProbeState.Version)
				{
					SetTimer(_003CprobeVersion_003E5__2);
				}
				end_IL_0007:;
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

	private static string ClientIp;

	private static string TraceId;

	private static IUdpRegion? UdpRegionCfg;

	private static List<(string, IUdpProbe)>? UdpProbe;

	private static TimerHandle? TimerId;

	private static (bool RoundRunning, int Version) ProbeState;

	private const string CLIENT_IP_KEY = "clientIp";

	private const int TEST_PORT = 5500;

	private const string REPORT_KEY = "UDP_PROBE";

	static LoginUdpDelay()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ClientIp = "anonymous";
		TraceId = "";
		UdpProbe = new List<(string, IUdpProbe)>();
	}

	public static void ResetStaticDefaultValue()
	{
		ProbeState = (RoundRunning: ProbeState.RoundRunning, Version: ProbeState.Version + 1);
		ClientIp = "anonymous";
		TraceId = "";
		UdpRegionCfg = null;
		TimerId = null;
		UdpProbe = null;
	}

	private static bool IsIPv4(string address)
	{
		return new Regex("^(25[0-5]|2[0-4]\\d|1\\d{2}|[1-9]?\\d)(\\.(25[0-5]|2[0-4]\\d|1\\d{2}|[1-9]?\\d)){3}$").IsMatch(address);
	}

	private static bool IsIPv6(string address)
	{
		if (string.IsNullOrEmpty(address))
		{
			return false;
		}
		if (address.Contains("."))
		{
			return false;
		}
		string[] array = address.Split(new string[1] { "::" }, StringSplitOptions.None);
		if (array.Length > 2)
		{
			return false;
		}
		string text = array[0];
		string text2 = ((array.Length > 1) ? array[1] : null);
		string[] array2 = ((!string.IsNullOrEmpty(text)) ? text.Split(':') : new string[0]);
		string[] array3 = ((!string.IsNullOrEmpty(text2)) ? text2.Split(':') : new string[0]);
		string[] array4 = array2;
		for (int i = 0; i < array4.Length; i++)
		{
			if (!IsValidBlock(array4[i]))
			{
				return false;
			}
		}
		array4 = array3;
		for (int i = 0; i < array4.Length; i++)
		{
			if (!IsValidBlock(array4[i]))
			{
				return false;
			}
		}
		int num = array2.Length + array3.Length;
		if (text2 != null)
		{
			return num < 8;
		}
		return num == 8;
		static bool IsValidBlock(string s)
		{
			if (s.Length > 0)
			{
				return Regex.IsMatch(s, "^[0-9a-fA-F]{1,4}$");
			}
			return false;
		}
	}

	private static bool IsDomain(string address)
	{
		return new Regex("^(?=.{1,253}$)(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\\.)+[a-zA-Z]{2,63}$").IsMatch(address);
	}

	private static AddressType GetAddressType(string address)
	{
		address = address.Trim();
		if (string.IsNullOrEmpty(address))
		{
			return AddressType.Unknown;
		}
		if (IsIPv4(address))
		{
			return AddressType.IPv4;
		}
		if (IsIPv6(address))
		{
			return AddressType.IPv6;
		}
		if (IsDomain(address))
		{
			return AddressType.Domain;
		}
		return AddressType.Unknown;
	}

	[AsyncStateMachine(typeof(_003CGetDomianIp_003Ed__17))]
	private static UniTask<TArray<string>> GetDomianIp(string address)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetDomianIp_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<TArray<string>>.Create();
		obj.address = address;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetDomianIp_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetIP_003Ed__18))]
	private static UniTask<List<(string, IUdpProbe)>> GetIP(List<IUdpProbe> address)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetIP_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<(string, IUdpProbe)>>.Create();
		obj.address = address;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetIP_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__19))]
	public static UniTask Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitClientIp_003Ed__20))]
	private static UniTask InitClientIp(int probeVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitClientIp_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.probeVersion = probeVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitClientIp_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitProbeInfo_003Ed__21))]
	private static UniTask InitProbeInfo(int probeVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitProbeInfo_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.probeVersion = probeVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitProbeInfo_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void InitTraceId()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		TraceId = (LoginModel.Instance.GetSdkLoginConfig()?.Uid ?? "") + "_" + ((object)UKismetGuidLibrary.NewGuid()/*cast due to constrained. prefix*/).ToString();
	}

	private static string GenUdpPayload(long ts)
	{
		return Json.Encode((object)new Payload
		{
			traceId = TraceId,
			clientIp = ClientIp,
			timestamp = ts
		}, (JsonSerializerOptions)null);
	}

	private static void SetTimer(int probeVersion)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		if (probeVersion == ProbeState.Version && UdpRegionCfg != null && UdpRegionCfg.ProbeOpen)
		{
			TTimerAction val = (float _) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(ProbeRoundAsync(probeVersion));
			};
			val.Invoke(0f);
			TimerId = TimerSystem.RealTimeInstance.Forever(val, (float)(UdpRegionCfg.ProbeInterval * 1000), 1f, (Stat)null, (string)null, false);
		}
	}

	[AsyncStateMachine(typeof(_003CProbeRoundAsync_003Ed__26))]
	private static UniTask ProbeRoundAsync(int probeVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProbeRoundAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.probeVersion = probeVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProbeRoundAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
