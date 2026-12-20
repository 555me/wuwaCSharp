using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class PakKeyUpdate : Singleton
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public PakKeyUpdate _003C_003E4__this;

		public string hash;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public PakKeyUpdate _003C_003E4__this;

		public string hash;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckPakKey_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PakKeyUpdate _003C_003E4__this;

		public Action callback;

		public Action failCallback;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PakKeyUpdate pakKeyUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ca;
				}
				if (!pakKeyUpdate.NeedExtPakKeys || BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
				{
					if (callback != null)
					{
						callback();
					}
					result = true;
				}
				else
				{
					double num2 = (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 0.001;
					double num3 = num2 - pakKeyUpdate.LastUpdateTime;
					if (pakKeyUpdate.LastUpdateTime > 0.0 && num3 < 60.0)
					{
						LauncherLog.Instance.Info("尝试更新过于频繁...", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						pakKeyUpdate.LastUpdateTime = num2;
						if (!pakKeyUpdate.IsUpdating)
						{
							pakKeyUpdate.IsUpdating = true;
							val = pakKeyUpdate.GetKeyListConfig().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckPakKey_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_013c;
						}
						LauncherLog.Instance.Info("已经在更新中...", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
				}
				goto end_IL_000e;
				IL_013c:
				if (val.GetResult())
				{
					val = pakKeyUpdate.TryDownloadFile(callback, failCallback).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckPakKey_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_01ca;
				}
				pakKeyUpdate.Finish(isDone: false);
				if (failCallback != null)
				{
					failCallback();
				}
				result = false;
				goto end_IL_000e;
				IL_01ca:
				if (val.GetResult())
				{
					pakKeyUpdate.Finish(isDone: true);
					if (callback != null)
					{
						callback();
					}
					result = true;
				}
				else
				{
					result = false;
				}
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
	private struct _003CCheckVideoPakKey_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PakKeyUpdate _003C_003E4__this;

		public Action callback;

		public Action failCallback;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PakKeyUpdate pakKeyUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0131;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bf;
				}
				if (!pakKeyUpdate.NeedExtPakKeys)
				{
					if (callback != null)
					{
						callback();
					}
					result = true;
				}
				else
				{
					double num2 = (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 0.001;
					double num3 = num2 - pakKeyUpdate.LastVideoUpdateTime;
					if (pakKeyUpdate.LastVideoUpdateTime > 0.0 && num3 < 60.0)
					{
						LauncherLog.Instance.Info("尝试更新过于频繁...", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						pakKeyUpdate.LastVideoUpdateTime = num2;
						if (!pakKeyUpdate.IsVideoUpdating)
						{
							pakKeyUpdate.IsVideoUpdating = true;
							val = pakKeyUpdate.GetVideoKeyListInfo().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckVideoPakKey_003Ed__29>(ref val, ref this);
								return;
							}
							goto IL_0131;
						}
						LauncherLog.Instance.Info("已经在更新中...", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
				}
				goto end_IL_000e;
				IL_0131:
				if (val.GetResult())
				{
					val = pakKeyUpdate.TryDownloadVideoFile(callback, failCallback).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckVideoPakKey_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_01bf;
				}
				pakKeyUpdate.VideoFinish(isDone: false);
				if (failCallback != null)
				{
					failCallback();
				}
				result = false;
				goto end_IL_000e;
				IL_01bf:
				if (val.GetResult())
				{
					pakKeyUpdate.VideoFinish(isDone: true);
					if (callback != null)
					{
						callback();
					}
					result = true;
				}
				else
				{
					result = false;
				}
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
	private struct _003CGetKeyListConfig_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PakKeyUpdate _003C_003E4__this;

		private string _003CkeyListUrl_003E5__2;

		private PakKeyLog _003CserverTimeLog_003E5__3;

		private HotPatchLogResult _003CserverTimeLogRet_003E5__4;

		private long _003CtimeOffset_003E5__5;

		private long _003ClocalUpdateTime_003E5__6;

		private long _003ClatestTime_003E5__7;

		private PakListConfig _003Ccfg_003E5__8;

		private List<string> _003CprefixList_003E5__9;

		private bool _003Csuccess_003E5__10;

		private object _003ClastError_003E5__11;

		private string[] _003C_003E7__wrap11;

		private int _003C_003E7__wrap12;

		private string _003Curl_003E5__14;

		private Awaiter<IResponse> _003C_003Eu__1;

		private string _003ChttpUrl_003E5__15;

		private void MoveNext()
		{
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PakKeyUpdate pakKeyUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IResponse> val;
				if (num != 0)
				{
					if (num != 1)
					{
						string value = KuroApplication.IniPlatformNameIncludeEditor();
						string packageVersion = RemoteInfo.Instance.NewConfig.PackageVersion;
						string mixUri = BaseConfigController.Instance.GetMixUri();
						_003CkeyListUrl_003E5__2 = $"{mixUri}/{value}/KeyList_{packageVersion}.json";
						_003CserverTimeLog_003E5__3 = new PakKeyLog();
						_003CserverTimeLog_003E5__3.s_step_id = "request_server_time";
						_003CserverTimeLogRet_003E5__4 = new HotPatchLogResult
						{
							success = true
						};
						_003CtimeOffset_003E5__5 = 0L;
						string[] array = BaseConfigController.Instance.GetCdnReturnConfigInfo()?.ServerTimeUrl;
						if (array == null || array.Length == 0)
						{
							LauncherLog.Instance.Error("服务器时间URL未配置，无法获取服务器时间", default(ReadOnlySpan<(string, object)>));
							_003CserverTimeLogRet_003E5__4.success = false;
							_003CserverTimeLogRet_003E5__4.info = "failed, server time url is not configured";
							_003CserverTimeLog_003E5__3.s_step_result = LauncherJson.Stringify(_003CserverTimeLogRet_003E5__4);
							HotPatchLogReport.Instance.ReportKeyListConfig(_003CserverTimeLog_003E5__3, _003CtimeOffset_003E5__5);
							goto IL_04b5;
						}
						_003Csuccess_003E5__10 = false;
						_003ClastError_003E5__11 = null;
						_003C_003E7__wrap11 = array;
						_003C_003E7__wrap12 = 0;
						goto IL_0419;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0601;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_020d;
				IL_042c:
				_003C_003E7__wrap11 = null;
				if (!_003Csuccess_003E5__10)
				{
					_003CserverTimeLogRet_003E5__4.success = false;
					_003CserverTimeLogRet_003E5__4.info = new Dictionary<string, object>
					{
						["Success"] = "failed",
						["Reason"] = _003ClastError_003E5__11 ?? "all server time urls failed"
					};
				}
				_003CserverTimeLog_003E5__3.s_step_result = LauncherJson.Stringify(_003CserverTimeLogRet_003E5__4);
				HotPatchLogReport.Instance.ReportKeyListConfig(_003CserverTimeLog_003E5__3, _003CtimeOffset_003E5__5);
				_003ClastError_003E5__11 = null;
				goto IL_04b5;
				IL_0419:
				if (_003C_003E7__wrap12 < _003C_003E7__wrap11.Length)
				{
					_003Curl_003E5__14 = _003C_003E7__wrap11[_003C_003E7__wrap12];
					LauncherLog.Instance.Info("尝试获取服务器时间", ("url", (object)_003Curl_003E5__14));
					val = UrlPrefixHttpRequest.httpRequest(_003Curl_003E5__14).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CGetKeyListConfig_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_020d;
				}
				goto IL_042c;
				IL_09eb:
				if (_003C_003E7__wrap12 < _003CprefixList_003E5__9.Count)
				{
					_003Curl_003E5__14 = _003CprefixList_003E5__9[_003C_003E7__wrap12];
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("prefix", _003Curl_003E5__14);
					buffer[1] = ("configUrl", _003CkeyListUrl_003E5__2);
					instance.Info("开始获取KeyList配置文件", buffer);
					_003ChttpUrl_003E5__15 = _003Curl_003E5__14 + _003CkeyListUrl_003E5__2;
					val = UrlPrefixHttpRequest.httpRequest(_003ChttpUrl_003E5__15).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CGetKeyListConfig_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0601;
				}
				if (_003Ccfg_003E5__8 == null)
				{
					LauncherLog.Instance.Error("未能获取到任一KeyList配置！", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					PakKeyLog pakKeyLog = new PakKeyLog();
					HotPatchLogResult hotPatchLogResult = new HotPatchLogResult
					{
						success = true
					};
					pakKeyLog.s_step_id = "end_download_pak_key_list";
					hotPatchLogResult.success = true;
					hotPatchLogResult.info = "success";
					pakKeyLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
					HotPatchLogReport.Instance.ReportKeyListConfig(pakKeyLog, _003CtimeOffset_003E5__5);
					pakKeyUpdate.Config = _003Ccfg_003E5__8;
					if (_003Ccfg_003E5__8.UpdateTime > _003ClocalUpdateTime_003E5__6)
					{
						LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PakKeyUpdateTime, _003Ccfg_003E5__8.UpdateTime);
					}
					result = true;
				}
				goto end_IL_000e;
				IL_020d:
				IResponse result2 = val.GetResult();
				if (result2.Code != 200)
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("url", _003Curl_003E5__14);
					buffer2[1] = ("reason", result2.Result);
					buffer2[2] = ("errorCode", result2.Code);
					instance2.Error("获取服务器时间失败", buffer2);
					_003ClastError_003E5__11 = new Dictionary<string, object>
					{
						["Reason"] = result2.Result,
						["HttpCode"] = result2.Code
					};
					goto IL_0404;
				}
				try
				{
					JsonDocument jsonDocument = JsonDocument.Parse(result2.Result);
					try
					{
						if (!jsonDocument.RootElement.TryGetProperty("time", out var value2) || value2.ValueKind != JsonValueKind.Number)
						{
							throw new FormatException("invalid server time field");
						}
						long num2 = (long)value2.GetDouble();
						_003CtimeOffset_003E5__5 = num2 - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
						_003Csuccess_003E5__10 = true;
						LauncherLog instance3 = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
						buffer3[0] = ("url", _003Curl_003E5__14);
						buffer3[1] = ("serverTime", num2);
						buffer3[2] = ("timeOffset", _003CtimeOffset_003E5__5);
						instance3.Info("获取服务器时间成功", buffer3);
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)jsonDocument)?.Dispose();
						}
					}
				}
				catch (Exception error)
				{
					_003ClastError_003E5__11 = "failed to parse server time response";
					LauncherLog.Instance.ErrorWithStack("解析服务器时间失败", error, default(ReadOnlySpan<(string, object)>));
					goto IL_0404;
				}
				goto IL_042c;
				IL_04b5:
				PakKeyLog data = new PakKeyLog
				{
					s_step_id = "start_download_pak_key_list"
				};
				HotPatchLogReport.Instance.ReportKeyListConfig(data, _003CtimeOffset_003E5__5);
				_003ClocalUpdateTime_003E5__6 = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PakKeyUpdateTime, 0L);
				_003ClatestTime_003E5__7 = 0L;
				_003Ccfg_003E5__8 = null;
				_003CprefixList_003E5__9 = UrlPrefixSelector.Instance.GetAllPrefixList();
				_003C_003E7__wrap12 = 0;
				goto IL_09eb;
				IL_0404:
				_003Curl_003E5__14 = null;
				_003C_003E7__wrap12++;
				goto IL_0419;
				IL_0601:
				IResponse result3 = val.GetResult();
				PakKeyLog pakKeyLog2 = new PakKeyLog
				{
					s_url_prefix = _003Curl_003E5__14,
					s_file_name = _003ChttpUrl_003E5__15,
					s_step_id = "request_pak_key_list"
				};
				HotPatchLogResult hotPatchLogResult2 = new HotPatchLogResult
				{
					success = true
				};
				if (result3.Code != 200)
				{
					LauncherLog instance4 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
					buffer4[0] = ("reason", result3.Result);
					buffer4[1] = ("errorCode", result3.Code);
					instance4.Error("获取KeyList配置失败", buffer4);
					Dictionary<string, object> info = new Dictionary<string, object>
					{
						["Success"] = "failed",
						["Reason"] = result3.Result,
						["HttpCode"] = result3.Code
					};
					hotPatchLogResult2.success = false;
					hotPatchLogResult2.info = info;
					pakKeyLog2.s_step_result = LauncherJson.Stringify(hotPatchLogResult2);
					HotPatchLogReport.Instance.ReportKeyListConfig(pakKeyLog2, _003CtimeOffset_003E5__5);
				}
				else
				{
					LauncherLog.Instance.Info("获取KeyList配置文件成功", default(ReadOnlySpan<(string, object)>));
					pakKeyLog2.s_step_result = LauncherJson.Stringify(hotPatchLogResult2);
					HotPatchLogReport.Instance.ReportKeyListConfig(pakKeyLog2, _003CtimeOffset_003E5__5);
					string text = null;
					if (!UKuroLauncherLibrary.Decrypt(result3.Result, ref text))
					{
						LauncherLog.Instance.Error("解析KeyList配置文件内容失败", default(ReadOnlySpan<(string, object)>));
						hotPatchLogResult2.success = false;
						hotPatchLogResult2.info = "failed, can not decrypt file";
						pakKeyLog2.s_step_result = LauncherJson.Stringify(hotPatchLogResult2);
						HotPatchLogReport.Instance.ReportKeyListConfig(pakKeyLog2, _003CtimeOffset_003E5__5);
					}
					else
					{
						try
						{
							PakListConfig pakListConfig = LauncherJson.Parse<PakListConfig>(text);
							if (pakListConfig != null)
							{
								pakKeyLog2.s_hash = pakListConfig.Hash;
								hotPatchLogResult2.success = true;
								pakKeyLog2.s_step_result = LauncherJson.Stringify(hotPatchLogResult2);
								HotPatchLogReport.Instance.ReportKeyListConfig(pakKeyLog2, _003CtimeOffset_003E5__5);
								if (_003Ccfg_003E5__8 == null || pakListConfig.UpdateTime > _003ClatestTime_003E5__7)
								{
									_003Ccfg_003E5__8 = pakListConfig;
									_003ClatestTime_003E5__7 = pakListConfig.UpdateTime;
								}
								if (pakListConfig.UpdateTime >= _003ClocalUpdateTime_003E5__6)
								{
									goto IL_09cb;
								}
								PakKeyLog pakKeyLog3 = new PakKeyLog
								{
									s_step_id = "pak_key_list_invalid"
								};
								Dictionary<string, object> dictionary = new Dictionary<string, object>
								{
									["Url"] = _003ChttpUrl_003E5__15,
									["Value"] = pakListConfig.UpdateTime,
									["Reason"] = ""
								};
								if (pakListConfig.UpdateTime >= 0)
								{
									LauncherLog instance5 = LauncherLog.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
									buffer5[0] = ("cdn", pakListConfig.UpdateTime);
									buffer5[1] = ("local", _003ClocalUpdateTime_003E5__6);
									instance5.Error("cdn上KeyList配置过时", buffer5);
									dictionary["Reason"] = "cdn is out date";
									pakKeyLog3.s_step_result = LauncherJson.Stringify(dictionary);
									HotPatchLogReport.Instance.ReportKeyListConfig(pakKeyLog3, _003CtimeOffset_003E5__5);
									goto IL_09cb;
								}
								LauncherLog.Instance.Error("KeyList配置时间字段非法", ("Url", (object)_003ChttpUrl_003E5__15));
								dictionary["Reason"] = "UpdateTime field is invalid";
								pakKeyLog3.s_step_result = LauncherJson.Stringify(dictionary);
								HotPatchLogReport.Instance.ReportKeyListConfig(pakKeyLog3, _003CtimeOffset_003E5__5);
							}
						}
						catch (Exception error2)
						{
							LauncherLog.Instance.ErrorWithStack("解析KeyList配置出错", error2, default(ReadOnlySpan<(string, object)>));
							goto IL_09cb;
						}
					}
				}
				goto IL_09d9;
				IL_09cb:
				_003Curl_003E5__14 = null;
				_003ChttpUrl_003E5__15 = null;
				goto IL_09d9;
				IL_09d9:
				_003C_003E7__wrap12++;
				goto IL_09eb;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyListUrl_003E5__2 = null;
				_003CserverTimeLog_003E5__3 = null;
				_003CserverTimeLogRet_003E5__4 = null;
				_003Ccfg_003E5__8 = null;
				_003CprefixList_003E5__9 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyListUrl_003E5__2 = null;
			_003CserverTimeLog_003E5__3 = null;
			_003CserverTimeLogRet_003E5__4 = null;
			_003Ccfg_003E5__8 = null;
			_003CprefixList_003E5__9 = null;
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
	private struct _003CGetKeyListInfo_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PakKeyUpdate _003C_003E4__this;

		public int urlIndex;

		private int _003CnextUrlIndex_003E5__2;

		private string _003Cprefix_003E5__3;

		private Awaiter<IResponse> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PakKeyUpdate pakKeyUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IResponse> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028d;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0400;
				}
				string value = KuroApplication.IniPlatformNameIncludeEditor();
				string packageVersion = RemoteInfo.Instance.NewConfig.PackageVersion;
				string mixUri = BaseConfigController.Instance.GetMixUri();
				string text = $"{mixUri}/{value}/KeyList_{packageVersion}.json";
				pakKeyUpdate.KeyListTryCount++;
				_003CnextUrlIndex_003E5__2 = urlIndex;
				if (pakKeyUpdate.KeyListTryCount > 3)
				{
					_003CnextUrlIndex_003E5__2++;
					pakKeyUpdate.KeyListTryCount = 1;
				}
				List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
				if (_003CnextUrlIndex_003E5__2 < allPrefixList.Count)
				{
					_003Cprefix_003E5__3 = allPrefixList[urlIndex];
					string text2 = _003Cprefix_003E5__3 + text;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("fullUrl", text2);
					buffer[1] = ("tryCount", pakKeyUpdate.KeyListTryCount);
					instance.Info("开始获取KeyList配置文件", buffer);
					PakKeyLog data = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_url_prefix = _003Cprefix_003E5__3,
						s_step_id = "start_download_pak_key_list",
						i_try_count = pakKeyUpdate.KeyListTryCount.ToString(),
						s_file_name = text
					};
					HotPatchLogReport.Instance.Report(data);
					val = UrlPrefixHttpRequest.httpRequest(text2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CGetKeyListInfo_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_028d;
				}
				LauncherLog.Instance.Error("KeyList配置文件url前缀获取失败!无法下载KeyList配置!", default(ReadOnlySpan<(string, object)>));
				PakKeyLog data2 = new PakKeyLog
				{
					event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
					s_step_id = "end_download_pak_key_list",
					s_step_result = "all_failed"
				};
				HotPatchLogReport.Instance.Report(data2);
				result = false;
				goto end_IL_000e;
				IL_028d:
				IResponse result2 = val.GetResult();
				if (result2.Code < 200 || result2.Code > 206)
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("reason", result2.Result);
					buffer2[1] = ("errorCode", result2.Code);
					buffer2[2] = ("tryCount", pakKeyUpdate.KeyListTryCount);
					instance2.Error("获取KeyList配置失败", buffer2);
					PakKeyLog data3 = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_url_prefix = _003Cprefix_003E5__3,
						s_step_id = "end_download_pak_key_list",
						i_try_count = pakKeyUpdate.KeyListTryCount.ToString(),
						s_step_result = "failed"
					};
					HotPatchLogReport.Instance.Report(data3);
					val2 = pakKeyUpdate.GetKeyListInfo(_003CnextUrlIndex_003E5__2).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CGetKeyListInfo_003Ed__25>(ref val2, ref this);
						return;
					}
					goto IL_0400;
				}
				LauncherLog.Instance.Info("获取KeyList配置文件成功", default(ReadOnlySpan<(string, object)>));
				PakKeyLog data4 = new PakKeyLog
				{
					event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
					s_url_prefix = _003Cprefix_003E5__3,
					s_step_id = "end_download_pak_key_list",
					s_step_result = "success"
				};
				HotPatchLogReport.Instance.Report(data4);
				string text3 = null;
				if (!UKuroLauncherLibrary.Decrypt(result2.Result, ref text3))
				{
					LauncherLog.Instance.Error("解析KeyList配置文件内容失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					pakKeyUpdate.Config = LauncherJson.Parse<PakListConfig>(text3);
					result = true;
				}
				goto end_IL_000e;
				IL_0400:
				result = val2.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cprefix_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cprefix_003E5__3 = null;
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
	private struct _003CGetVideoKeyListInfo_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PakKeyUpdate _003C_003E4__this;

		public int urlIndex;

		private int _003CnextUrlIndex_003E5__2;

		private string _003Cprefix_003E5__3;

		private Awaiter<IResponse> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PakKeyUpdate pakKeyUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IResponse> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023b;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ae;
				}
				string text = KuroApplication.IniPlatformNameIncludeEditor();
				string text2 = BaseConfigController.Instance.GetMixUri() + "/" + text + "/KeyList.json";
				pakKeyUpdate.VideoKeyListTryCount++;
				_003CnextUrlIndex_003E5__2 = urlIndex;
				if (pakKeyUpdate.VideoKeyListTryCount > 3)
				{
					_003CnextUrlIndex_003E5__2++;
					pakKeyUpdate.VideoKeyListTryCount = 1;
				}
				List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
				if (_003CnextUrlIndex_003E5__2 < allPrefixList.Count)
				{
					_003Cprefix_003E5__3 = allPrefixList[urlIndex];
					string text3 = _003Cprefix_003E5__3 + text2;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("fullUrl", text3);
					buffer[1] = ("tryCount", pakKeyUpdate.VideoKeyListTryCount);
					instance.Info("开始获取KeyList配置文件", buffer);
					PakKeyLog data = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_url_prefix = _003Cprefix_003E5__3,
						s_step_id = "start_download_pak_key_list",
						i_try_count = pakKeyUpdate.VideoKeyListTryCount.ToString(),
						s_file_name = text2
					};
					HotPatchLogReport.Instance.Report(data);
					val = UrlPrefixHttpRequest.httpRequest(text3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CGetVideoKeyListInfo_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_023b;
				}
				LauncherLog.Instance.Error("KeyList配置文件url前缀获取失败!无法下载KeyList配置!", default(ReadOnlySpan<(string, object)>));
				PakKeyLog data2 = new PakKeyLog
				{
					event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
					s_step_id = "end_download_pak_key_list",
					s_step_result = "all_failed"
				};
				HotPatchLogReport.Instance.Report(data2);
				result = false;
				goto end_IL_000e;
				IL_023b:
				IResponse result2 = val.GetResult();
				if (result2.Code < 200 || result2.Code > 206)
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("reason", result2.Result);
					buffer2[1] = ("errorCode", result2.Code);
					buffer2[2] = ("tryCount", pakKeyUpdate.VideoKeyListTryCount);
					instance2.Error("获取KeyList配置失败", buffer2);
					PakKeyLog data3 = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_url_prefix = _003Cprefix_003E5__3,
						s_step_id = "end_download_pak_key_list",
						i_try_count = pakKeyUpdate.VideoKeyListTryCount.ToString(),
						s_step_result = "failed"
					};
					HotPatchLogReport.Instance.Report(data3);
					val2 = pakKeyUpdate.GetVideoKeyListInfo(_003CnextUrlIndex_003E5__2).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CGetVideoKeyListInfo_003Ed__30>(ref val2, ref this);
						return;
					}
					goto IL_03ae;
				}
				LauncherLog.Instance.Info("获取KeyList配置文件成功", default(ReadOnlySpan<(string, object)>));
				PakKeyLog data4 = new PakKeyLog
				{
					event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
					s_url_prefix = _003Cprefix_003E5__3,
					s_step_id = "end_download_pak_key_list",
					s_step_result = "success"
				};
				HotPatchLogReport.Instance.Report(data4);
				string text4 = null;
				if (!UKuroLauncherLibrary.Decrypt(result2.Result, ref text4))
				{
					LauncherLog.Instance.Error("解析KeyList配置文件内容失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					pakKeyUpdate.VideoConfig = LauncherJson.Parse<PakListConfig>(text4);
					result = true;
				}
				goto end_IL_000e;
				IL_03ae:
				result = val2.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cprefix_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cprefix_003E5__3 = null;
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
	private struct _003CTryDownloadFile_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PakKeyUpdate _003C_003E4__this;

		public Action callback;

		private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

		public Action failCallback;

		private string _003Ckey_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PakKeyUpdate pakKeyUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029d;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass27_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (pakKeyUpdate.Config == null)
				{
					result = false;
				}
				else
				{
					List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
					_003C_003E8__1.hash = pakKeyUpdate.Config.Hash;
					string random = pakKeyUpdate.Config.Random;
					_003Ckey_003E5__2 = pakKeyUpdate.Config.Key;
					string value = KuroApplication.IniPlatformNameIncludeEditor();
					string packageVersion = RemoteInfo.Instance.NewConfig.PackageVersion;
					string mixUri = BaseConfigController.Instance.GetMixUri();
					string text = $"{mixUri}/{value}/client_key/{packageVersion}/{random}/PakData";
					if (_003C_003E8__1.hash == "" && _003Ckey_003E5__2 == "")
					{
						result = true;
					}
					else
					{
						if (!(_003C_003E8__1.hash == pakKeyUpdate.CurDataHash))
						{
							LauncherLog.Instance.Info("开始下载PakData文件", default(ReadOnlySpan<(string, object)>));
							PakKeyLog data = new PakKeyLog
							{
								event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
								s_step_id = "start_download_pak_data",
								s_file_name = text
							};
							HotPatchLogReport.Instance.Report(data);
							UrlPrefixDownload urlPrefixDownload = new UrlPrefixDownload();
							RequestFileInfo item = new RequestFileInfo
							{
								HashString = _003C_003E8__1.hash,
								Size = 0L,
								bUseDownloadCache = false,
								Url = text,
								SavePath = pakKeyUpdate.SavePath
							};
							List<RequestFileInfo> infos = new List<RequestFileInfo> { item };
							val = urlPrefixDownload.RequestFilesWithPrefix(infos, allPrefixList, 3).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryDownloadFile_003Ed__27>(ref val, ref this);
								return;
							}
							goto IL_029d;
						}
						LauncherLog.Instance.Info("无需更新PakData", ("hash", (object)_003C_003E8__1.hash));
						result = true;
					}
				}
				goto end_IL_000e;
				IL_029d:
				if (val.GetResult())
				{
					LauncherLog.Instance.Info("下载PakData文件完成", default(ReadOnlySpan<(string, object)>));
					PakKeyLog data2 = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_step_id = "end_download_pak_data",
						s_step_result = "success"
					};
					HotPatchLogReport.Instance.Report(data2);
					if (callback != null)
					{
						pakKeyUpdate.UpdateCallback = callback;
					}
					pakKeyUpdate.LoadFileCallbacks[_003C_003E8__1.hash] = completeCallback;
					UKuroPakKeyLibrary.LoadKeys(_003Ckey_003E5__2, pakKeyUpdate.SavePath, _003C_003E8__1.hash);
					result = false;
				}
				else
				{
					LauncherLog.Instance.Error("PakData文件下载失败", default(ReadOnlySpan<(string, object)>));
					if (failCallback != null)
					{
						failCallback();
					}
					PakKeyLog data3 = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_step_id = "end_download_pak_data",
						s_step_result = "all_failed"
					};
					HotPatchLogReport.Instance.Report(data3);
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ckey_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ckey_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
			void completeCallback(bool success)
			{
				if (success)
				{
					((_003C_003Ec__DisplayClass27_0)(object)this)._003C_003E4__this.CurDataHash = ((_003C_003Ec__DisplayClass27_0)(object)this).hash;
				}
				if (UBlueprintPathsLibrary.FileExists(((_003C_003Ec__DisplayClass27_0)(object)this)._003C_003E4__this.SavePath))
				{
					UKuroLauncherLibrary.DeleteFile(((_003C_003Ec__DisplayClass27_0)(object)this)._003C_003E4__this.SavePath);
				}
				LauncherLog.Instance.Info("PakData文件数据读取结束~", default(ReadOnlySpan<(string, object)>));
				PakKeyLog data4 = new PakKeyLog
				{
					event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
					s_step_id = "end_apply_pak_data",
					s_step_result = (success ? "success" : "failed")
				};
				HotPatchLogReport.Instance.Report(data4);
				((_003C_003Ec__DisplayClass27_0)(object)this)._003C_003E4__this.Finish(isDone: true);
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
	private struct _003CTryDownloadVideoFile_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PakKeyUpdate _003C_003E4__this;

		public Action callback;

		private _003C_003Ec__DisplayClass31_0 _003C_003E8__1;

		public Action failCallback;

		private string _003Ckey_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PakKeyUpdate pakKeyUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029d;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass31_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (pakKeyUpdate.VideoConfig == null)
				{
					result = false;
				}
				else
				{
					List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
					_003C_003E8__1.hash = pakKeyUpdate.VideoConfig.Hash;
					string random = pakKeyUpdate.VideoConfig.Random;
					_003Ckey_003E5__2 = pakKeyUpdate.VideoConfig.Key;
					string value = KuroApplication.IniPlatformNameIncludeEditor();
					string packageVersion = RemoteInfo.Instance.NewConfig.PackageVersion;
					string mixUri = BaseConfigController.Instance.GetMixUri();
					string text = $"{mixUri}/{value}/client_key/{packageVersion}/{random}/PakData";
					if (_003C_003E8__1.hash == "" && _003Ckey_003E5__2 == "")
					{
						result = true;
					}
					else
					{
						if (!(_003C_003E8__1.hash == pakKeyUpdate.CurVideoDataHash))
						{
							LauncherLog.Instance.Info("开始下载VideoPakData文件", default(ReadOnlySpan<(string, object)>));
							PakKeyLog data = new PakKeyLog
							{
								event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
								s_step_id = "start_download_pak_data",
								s_file_name = text
							};
							HotPatchLogReport.Instance.Report(data);
							UrlPrefixDownload urlPrefixDownload = new UrlPrefixDownload();
							RequestFileInfo item = new RequestFileInfo
							{
								HashString = _003C_003E8__1.hash,
								Size = 0L,
								bUseDownloadCache = false,
								Url = text,
								SavePath = pakKeyUpdate.VideoSavePath
							};
							List<RequestFileInfo> infos = new List<RequestFileInfo> { item };
							val = urlPrefixDownload.RequestFilesWithPrefix(infos, allPrefixList, 3).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryDownloadVideoFile_003Ed__31>(ref val, ref this);
								return;
							}
							goto IL_029d;
						}
						LauncherLog.Instance.Info("无需更新VideoPakData", ("hash", (object)_003C_003E8__1.hash));
						result = true;
					}
				}
				goto end_IL_000e;
				IL_029d:
				if (val.GetResult())
				{
					LauncherLog.Instance.Info("下载VideoPakData文件完成", default(ReadOnlySpan<(string, object)>));
					PakKeyLog data2 = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_step_id = "end_download_video_pak_data",
						s_step_result = "success"
					};
					HotPatchLogReport.Instance.Report(data2);
					if (callback != null)
					{
						pakKeyUpdate.VideoUpdateCallback = callback;
					}
					pakKeyUpdate.LoadFileCallbacks[_003C_003E8__1.hash] = completeCallback;
					UKuroPakKeyLibrary.LoadKeys(_003Ckey_003E5__2, pakKeyUpdate.VideoSavePath, _003C_003E8__1.hash);
					result = false;
				}
				else
				{
					LauncherLog.Instance.Error("VideoPakData文件下载失败", default(ReadOnlySpan<(string, object)>));
					if (failCallback != null)
					{
						failCallback();
					}
					PakKeyLog data3 = new PakKeyLog
					{
						event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
						s_step_id = "end_download_video_pak_data",
						s_step_result = "all_failed"
					};
					HotPatchLogReport.Instance.Report(data3);
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ckey_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ckey_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
			void completeCallback(bool success)
			{
				if (success)
				{
					((_003C_003Ec__DisplayClass31_0)(object)this)._003C_003E4__this.CurVideoDataHash = ((_003C_003Ec__DisplayClass31_0)(object)this).hash;
				}
				if (UBlueprintPathsLibrary.FileExists(((_003C_003Ec__DisplayClass31_0)(object)this)._003C_003E4__this.VideoSavePath))
				{
					UKuroLauncherLibrary.DeleteFile(((_003C_003Ec__DisplayClass31_0)(object)this)._003C_003E4__this.VideoSavePath);
				}
				LauncherLog.Instance.Info("VideoPakData文件数据读取结束~", default(ReadOnlySpan<(string, object)>));
				PakKeyLog data4 = new PakKeyLog
				{
					event_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
					s_step_id = "end_apply_pak_data",
					s_step_result = (success ? "success" : "failed")
				};
				HotPatchLogReport.Instance.Report(data4);
				((_003C_003Ec__DisplayClass31_0)(object)this)._003C_003E4__this.VideoFinish(isDone: true);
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

	private const int DOWNLOAD_TRY_COUNT = 3;

	private const int KEYLIST_TRY_COUNT = 3;

	private const int MIN_UPDATE_INTERVAL = 60;

	private bool IsUpdating;

	private double LastUpdateTime;

	public bool NeedExtPakKeys;

	public int UpdateCheckInterval = -1;

	private int KeyListTryCount;

	private string CurDataHash = "";

	private string SavePath = "";

	private PakListConfig? Config;

	private Action? UpdateCallback;

	private int VideoKeyListTryCount;

	private bool IsVideoUpdating;

	private double LastVideoUpdateTime;

	private string VideoSavePath = "";

	private string CurVideoDataHash = "";

	private PakListConfig? VideoConfig;

	private Action? VideoUpdateCallback;

	private readonly Dictionary<string, Action<bool>> LoadFileCallbacks = new Dictionary<string, Action<bool>>();

	private Action<bool, string>? LoadCompleteCallbackDelegate;

	private static PakKeyUpdate? _instance;

	public static PakKeyUpdate Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PakKeyUpdate();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init(AppPathMisc pathMisc)
	{
		NeedExtPakKeys = UKuroPakKeyLibrary.NeedExtPakKeys();
		UpdateCheckInterval = UKuroPakKeyLibrary.GetUpdateInterval();
		SavePath = pathMisc.GetPatchSaveDir() + "PakData";
		VideoSavePath = pathMisc.GetPatchSaveDir() + "VideoPakData";
		LoadCompleteCallbackDelegate = LoadCompleteCallback;
		UKuroPakKeyLibrary.SetLoadCallback(DelegateUtils.ToManualReleaseDelegate<FKuroKeysLoadComplete>((Delegate)LoadCompleteCallbackDelegate));
	}

	public void Destroy()
	{
		if (LoadCompleteCallbackDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(LoadCompleteCallbackDelegate);
			LoadCompleteCallbackDelegate = null;
		}
		UKuroPakKeyLibrary.UnbindLoadCallback();
	}

	private void Finish(bool isDone)
	{
		IsUpdating = false;
		Config = null;
		KeyListTryCount = 0;
		if (isDone)
		{
			LastUpdateTime = 0.0;
			if (UpdateCallback != null)
			{
				UpdateCallback();
				UpdateCallback = null;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckPakKey_003Ed__24))]
	public UniTask<bool> CheckPakKey(Action? callback, Action? failCallback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPakKey_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj.failCallback = failCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPakKey_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetKeyListInfo_003Ed__25))]
	public UniTask<bool> GetKeyListInfo(int urlIndex = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetKeyListInfo_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.urlIndex = urlIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetKeyListInfo_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetKeyListConfig_003Ed__26))]
	private UniTask<bool> GetKeyListConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetKeyListConfig_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetKeyListConfig_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryDownloadFile_003Ed__27))]
	public UniTask<bool> TryDownloadFile(Action? callback, Action? failCallback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryDownloadFile_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj.failCallback = failCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryDownloadFile_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LoadCompleteCallback(bool success, string tag)
	{
		if (LoadFileCallbacks.ContainsKey(tag))
		{
			LoadFileCallbacks[tag](success);
			LoadFileCallbacks.Remove(tag);
		}
	}

	[AsyncStateMachine(typeof(_003CCheckVideoPakKey_003Ed__29))]
	public UniTask<bool> CheckVideoPakKey(Action? callback, Action? failCallback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckVideoPakKey_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj.failCallback = failCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckVideoPakKey_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetVideoKeyListInfo_003Ed__30))]
	private UniTask<bool> GetVideoKeyListInfo(int urlIndex = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetVideoKeyListInfo_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.urlIndex = urlIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetVideoKeyListInfo_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryDownloadVideoFile_003Ed__31))]
	public UniTask<bool> TryDownloadVideoFile(Action? callback, Action? failCallback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryDownloadVideoFile_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj.failCallback = failCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryDownloadVideoFile_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void VideoFinish(bool isDone)
	{
		IsVideoUpdating = false;
		VideoConfig = null;
		VideoKeyListTryCount = 0;
		if (isDone)
		{
			LastVideoUpdateTime = 0.0;
			if (VideoUpdateCallback != null)
			{
				VideoUpdateCallback();
				VideoUpdateCallback = null;
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PakKeyUpdate? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PakKeyUpdate()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
