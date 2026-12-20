using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.PreDownload;

public class PreDownloadManager : IPreDownload, IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckPreDownloadConfig_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreDownloadManager _003C_003E4__this;

		private int _003ClastModifyTime_003E5__2;

		private int _003ClatestTime_003E5__3;

		private List<string> _003CprefixList_003E5__4;

		private string _003Curi_003E5__5;

		private int _003Ci_003E5__6;

		private string _003Curl_003E5__7;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadManager preDownloadManager = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					LauncherLog.Instance.Info("check remote preDownload config", default(ReadOnlySpan<(string, object)>));
					_003ClastModifyTime_003E5__2 = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadUpdateTime, 0);
					_003ClatestTime_003E5__3 = _003ClastModifyTime_003E5__2;
					_003CprefixList_003E5__4 = UrlPrefixSelector.Instance.GetAllPrefixList();
					_003Curi_003E5__5 = BaseConfigController.Instance.GetMixUri() + "/" + preDownloadManager.Platform + "/PreDownload.json";
					_003Ci_003E5__6 = 0;
					goto IL_030a;
				}
				Awaiter<IResponse> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_013a;
				IL_013a:
				IResponse result = val.GetResult();
				if (result.Code != 200)
				{
					LauncherLog.Instance.Warn("url request failed.", ("code", (object)result.Code));
					goto IL_02f8;
				}
				if (result.Result == null || result.Result.Trim().Length == 0)
				{
					LauncherLog.Instance.Warn("pre download content is empty.", ("url", (object)_003Curl_003E5__7));
					goto IL_02f8;
				}
				string text = result.Result.Trim();
				string text2 = null;
				if (UKuroLauncherLibrary.Decrypt(text, ref text2))
				{
					PreDownloadConfig preDownloadConfig = LauncherJson.Parse<PreDownloadConfig>(text2);
					if (preDownloadConfig.ModifyTime == 0)
					{
						LauncherLog.Instance.Error("pre download time invalid.", default(ReadOnlySpan<(string, object)>));
					}
					else if (preDownloadConfig.ModifyTime < _003ClastModifyTime_003E5__2)
					{
						LauncherLog.Instance.Error("pre download is out date.", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						LauncherLog.Instance.Info("begin set pre download info.", default(ReadOnlySpan<(string, object)>));
						if ((preDownloadManager.Config == null && preDownloadConfig.ResUri != null && preDownloadConfig.MixUri != null) || (preDownloadConfig.ModifyTime > _003ClatestTime_003E5__3 && preDownloadConfig.ResUri != null && preDownloadConfig.MixUri != null))
						{
							LauncherLog.Instance.Info("set pre download info.", default(ReadOnlySpan<(string, object)>));
							preDownloadManager.Config = preDownloadConfig;
						}
						if (preDownloadConfig.ModifyTime > _003ClatestTime_003E5__3)
						{
							LauncherLog.Instance.Info("update pre download time.", default(ReadOnlySpan<(string, object)>));
							_003ClatestTime_003E5__3 = preDownloadConfig.ModifyTime;
						}
						_003Curl_003E5__7 = null;
					}
					goto IL_02f8;
				}
				goto end_IL_000e;
				IL_02f8:
				_003Ci_003E5__6++;
				goto IL_030a;
				IL_030a:
				if (_003Ci_003E5__6 < _003CprefixList_003E5__4.Count)
				{
					string text3 = _003CprefixList_003E5__4[_003Ci_003E5__6];
					_003Curl_003E5__7 = text3 + _003Curi_003E5__5;
					LauncherLog.Instance.Info("pre download url", ("url", (object)_003Curl_003E5__7));
					val = UrlPrefixHttpRequest.httpRequest(_003Curl_003E5__7).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CCheckPreDownloadConfig_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_013a;
				}
				if (_003ClatestTime_003E5__3 > _003ClastModifyTime_003E5__2)
				{
					LauncherLog.Instance.Info("update pre download local time.", default(ReadOnlySpan<(string, object)>));
					LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadUpdateTime, _003ClatestTime_003E5__3);
				}
				if (preDownloadManager.Config != null)
				{
					LauncherLog.Instance.Info("remote exist preDownload config", default(ReadOnlySpan<(string, object)>));
					preDownloadManager.RemoveTick();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CprefixList_003E5__4 = null;
				_003Curi_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CprefixList_003E5__4 = null;
			_003Curi_003E5__5 = null;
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
	private struct _003CCheckResource_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreDownloadManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__3;

		private Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadManager preDownloadManager = _003C_003E4__this;
			try
			{
				if ((uint)num > 5u)
				{
					LauncherLog.Instance.Info("analyze pre download resources.", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val4;
					Awaiter<List<RequestFileInfo>> val3;
					Awaiter<bool> val2;
					Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> val;
					List<RequestFileInfo> result;
					switch (num)
					{
					default:
					{
						UniTask preDownloadVersionCfg = preDownloadManager.GetPreDownloadVersionCfg();
						val4 = preDownloadVersionCfg.GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckResource_003Ed__43>(ref val4, ref this);
							return;
						}
						goto IL_00a4;
					}
					case 0:
						val4 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a4;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0106;
					case 2:
						val3 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01b7;
					case 3:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0220;
					case 4:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02a6;
					case 5:
						{
							val = _003C_003Eu__4;
							_003C_003Eu__4 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0220:
						if (val2.GetResult())
						{
							val2 = preDownloadManager.DiffUpdater.ResolveManifests().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckResource_003Ed__43>(ref val2, ref this);
								return;
							}
							goto IL_02a6;
						}
						LauncherLog.Instance.Error("get pre download manifest failed.", default(ReadOnlySpan<(string, object)>));
						goto end_IL_002b;
						IL_00a4:
						val4.GetResult();
						val2 = preDownloadManager.GetPreDownloadTierVersionCfg().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckResource_003Ed__43>(ref val2, ref this);
							return;
						}
						goto IL_0106;
						IL_01b7:
						result = val3.GetResult();
						val2 = preDownloadManager.DiffUpdater.DownloadManifests(result).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckResource_003Ed__43>(ref val2, ref this);
							return;
						}
						goto IL_0220;
						IL_0106:
						if (!val2.GetResult())
						{
							LauncherLog.Instance.Error("pre download tier config failed, skip pre download.", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							preDownloadManager.InitPreDownloadVersion();
							if (preDownloadManager.DiffUpdater != null)
							{
								val3 = preDownloadManager.DiffUpdater.HasContentOnRemote().GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__3 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CCheckResource_003Ed__43>(ref val3, ref this);
									return;
								}
								goto IL_01b7;
							}
							LauncherLog.Instance.Error("pre download updater is not exist.", default(ReadOnlySpan<(string, object)>));
						}
						goto end_IL_002b;
						IL_02a6:
						if (val2.GetResult())
						{
							val = preDownloadManager.DiffUpdater.AnalyzeRequireFiles(EUpdateMode.Diff).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__4 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)>, _003CCheckResource_003Ed__43>(ref val, ref this);
								return;
							}
							break;
						}
						LauncherLog.Instance.Error("analyze pre download manifest failed.", default(ReadOnlySpan<(string, object)>));
						goto end_IL_002b;
					}
					(bool, List<RequireFileInfo>, long, EUpdateMode, long, long) result2 = val.GetResult();
					List<RequireFileInfo> item = result2.Item2;
					long item2 = result2.Item3;
					preDownloadManager.RequireFiles = item;
					preDownloadManager.NeedSpace = item2;
					preDownloadManager.CheckedRes = true;
					preDownloadManager.TotalDownSize = 0L;
					for (int i = 0; i < item.Count; i++)
					{
						RequireFileInfo requireFileInfo = item[i];
						preDownloadManager.TotalDownSize += requireFileInfo.Size;
					}
					LauncherLog.Instance.Info("pre download is enabled.", default(ReadOnlySpan<(string, object)>));
					preDownloadManager.PreDownloadState = EPreDownloadState.Enabled;
					HashSet<Action>.Enumerator enumerator = preDownloadManager.EnabledCbSet.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current();
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					preDownloadManager.EnabledCbSet.Clear();
					string deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadRecord, "");
					if (deviceSaved == RemoteInfo.Instance.PreVerConfig.PackageVersion)
					{
						LauncherLog.Instance.Info("pre download is Finished.", default(ReadOnlySpan<(string, object)>));
						preDownloadManager.PreDownloadState = EPreDownloadState.Finished;
						enumerator = preDownloadManager.CompleteCbSet.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								enumerator.Current();
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						preDownloadManager.CompleteCbSet.Clear();
					}
					else if (deviceSaved != null && deviceSaved.Length > 0)
					{
						LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadRecord, "");
					}
					end_IL_002b:;
				}
				catch (Exception error)
				{
					LauncherLog.Instance.ErrorWithStack("预下载检测资源失败", error, default(ReadOnlySpan<(string, object)>));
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDownloadPreResources_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreDownloadManager _003C_003E4__this;

		private object _003CmyRun_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadManager preDownloadManager = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00e2;
				}
				LauncherLog.Instance.Info("download next ver res.", default(ReadOnlySpan<(string, object)>));
				if (preDownloadManager.DiffUpdater == null)
				{
					LauncherLog.Instance.Error("pre download updater is not exist", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (preDownloadManager.PreDownloadState != EPreDownloadState.Finished && preDownloadManager.PreDownloadState != EPreDownloadState.Downloading)
					{
						LauncherLog.Instance.Info("pre download begin ...", default(ReadOnlySpan<(string, object)>));
						_003CmyRun_003E5__2 = new object();
						preDownloadManager.PreDownloadRunToken = _003CmyRun_003E5__2;
						preDownloadManager.PreDownloadState = EPreDownloadState.Downloading;
						LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadState, "1");
						bool flag = false;
						goto IL_00e2;
					}
					LauncherLog.Instance.Warn("cause of pre download state", ("state", (object)preDownloadManager.PreDownloadState));
				}
				goto end_IL_000e;
				IL_00e2:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = preDownloadManager.DiffUpdater.DownloadFiles(preDownloadManager.RequireFiles, preDownloadManager.NeedSpace, bUseBgDownload: true).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadPreResources_003Ed__44>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool flag = val.GetResult();
					if (preDownloadManager.PreDownloadRunToken != _003CmyRun_003E5__2)
					{
						LauncherLog.Instance.Info("pre download run retired, skip all state writeback.", ("success", (object)flag));
					}
					else if (!flag)
					{
						LauncherLog.Instance.Error("pre download failed.", default(ReadOnlySpan<(string, object)>));
						preDownloadManager.PreDownloadState = EPreDownloadState.Enabled;
					}
					else
					{
						preDownloadManager.PreDownloadState = EPreDownloadState.Patching;
						LauncherLog.Instance.Info("pre download complete.", default(ReadOnlySpan<(string, object)>));
						LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadState, "");
						if (LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadRecord, RemoteInfo.Instance.PreVerConfig.PackageVersion))
						{
							LauncherLog.Instance.Info("notify pre download complete.", default(ReadOnlySpan<(string, object)>));
							preDownloadManager.PreDownloadState = EPreDownloadState.Finished;
							HashSet<Action>.Enumerator enumerator = preDownloadManager.CompleteCbSet.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									enumerator.Current();
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							preDownloadManager.CompleteCbSet.Clear();
						}
					}
				}
				catch (Exception error)
				{
					LauncherLog.Instance.Info("notify pre catch err.", default(ReadOnlySpan<(string, object)>));
					if (preDownloadManager.PreDownloadRunToken == _003CmyRun_003E5__2)
					{
						preDownloadManager.PreDownloadState = EPreDownloadState.Enabled;
					}
					LauncherLog.Instance.ErrorWithStack("预下载资源失败", error, default(ReadOnlySpan<(string, object)>));
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmyRun_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmyRun_003E5__2 = null;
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
	private struct _003CGetPreDownloadTierVersionCfg_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PreDownloadManager _003C_003E4__this;

		private string _003CtierLabel_003E5__2;

		private string _003CtierCfgRoute_003E5__3;

		private List<string> _003CprefixList_003E5__4;

		private RemoteVersionConfig _003Cconfig_003E5__5;

		private int _003Ci_003E5__6;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadManager preDownloadManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IResponse> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0168;
				}
				preDownloadManager.PreTierConfig = null;
				_003CtierLabel_003E5__2 = preDownloadManager.ResolvePreDownloadTierLabel();
				if (!string.IsNullOrEmpty(_003CtierLabel_003E5__2))
				{
					_003CtierCfgRoute_003E5__3 = $"{preDownloadManager.Config.MixUri}/{preDownloadManager.Platform}/config_{_003CtierLabel_003E5__2.ToLowerInvariant()}.json";
					_003CprefixList_003E5__4 = UrlPrefixSelector.Instance.GetAllPrefixList();
					_003Cconfig_003E5__5 = null;
					_003Ci_003E5__6 = 0;
					goto IL_0218;
				}
				result = true;
				goto end_IL_000e;
				IL_0218:
				if (_003Ci_003E5__6 < _003CprefixList_003E5__4.Count)
				{
					string text = _003CprefixList_003E5__4[_003Ci_003E5__6] + _003CtierCfgRoute_003E5__3;
					LauncherLog.Instance.Info("pre download tier version url", ("url", (object)text));
					val = UrlPrefixHttpRequest.httpRequest(text).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CGetPreDownloadTierVersionCfg_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_0168;
				}
				if (_003Cconfig_003E5__5 == null)
				{
					LauncherLog.Instance.Error("预下载分级配置拉取失败", ("tier", (object)_003CtierLabel_003E5__2));
					result = false;
				}
				else if (_003Cconfig_003E5__5.PackageVersion != RemoteInfo.Instance.PreVerConfig.PackageVersion)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("tier", _003CtierLabel_003E5__2);
					buffer[1] = ("tierPkg", _003Cconfig_003E5__5.PackageVersion);
					buffer[2] = ("pkg", RemoteInfo.Instance.PreVerConfig.PackageVersion);
					instance.Error("预下载分级配置母包版本与common不一致", buffer);
					result = false;
				}
				else
				{
					preDownloadManager.PreTierConfig = _003Cconfig_003E5__5;
					LauncherLog.Instance.Info("预下载分级配置拉取成功", ("tier", (object)_003CtierLabel_003E5__2));
					result = true;
				}
				goto end_IL_000e;
				IL_0168:
				IResponse result2 = val.GetResult();
				if (result2.Code == 200 && result2.Result != null && result2.Result.Trim().Length != 0)
				{
					string text2 = null;
					if (UKuroLauncherLibrary.Decrypt(result2.Result.Trim(), ref text2))
					{
						RemoteVersionConfig remoteVersionConfig = new RemoteVersionConfig(new Partial<RemoteVersionConfig>(LauncherJson.Parse<RemoteVersionConfig>(text2)));
						if (remoteVersionConfig.UpdateTime.HasValue && (_003Cconfig_003E5__5 == null || remoteVersionConfig.UpdateTime.Value > _003Cconfig_003E5__5.UpdateTime.Value))
						{
							_003Cconfig_003E5__5 = remoteVersionConfig;
						}
					}
				}
				_003Ci_003E5__6++;
				goto IL_0218;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtierLabel_003E5__2 = null;
				_003CtierCfgRoute_003E5__3 = null;
				_003CprefixList_003E5__4 = null;
				_003Cconfig_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtierLabel_003E5__2 = null;
			_003CtierCfgRoute_003E5__3 = null;
			_003CprefixList_003E5__4 = null;
			_003Cconfig_003E5__5 = null;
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
	private struct _003CGetPreDownloadVersionCfg_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreDownloadManager _003C_003E4__this;

		private string _003CverCfgRoute_003E5__2;

		private List<string> _003CprefixList_003E5__3;

		private int _003CsaveTime_003E5__4;

		private RemoteVersionConfig _003Cconfig_003E5__5;

		private int _003Ci_003E5__6;

		private Awaiter<IResponse> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_0439: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadManager preDownloadManager = _003C_003E4__this;
			try
			{
				Awaiter<IResponse> val3;
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val4;
				IResponse result;
				string text2;
				string text3;
				switch (num)
				{
				default:
					LauncherLog.Instance.Info("get pre download version config", default(ReadOnlySpan<(string, object)>));
					_003CverCfgRoute_003E5__2 = preDownloadManager.Config.MixUri + "/" + preDownloadManager.Platform + "/config.json";
					_003CprefixList_003E5__3 = UrlPrefixSelector.Instance.GetAllPrefixList();
					_003CsaveTime_003E5__4 = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadVerCfgUpdateTime, 0);
					_003Cconfig_003E5__5 = null;
					_003Ci_003E5__6 = 0;
					goto IL_0298;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0132;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03e9;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0298:
					if (_003Ci_003E5__6 < _003CprefixList_003E5__3.Count)
					{
						string text = _003CprefixList_003E5__3[_003Ci_003E5__6] + _003CverCfgRoute_003E5__2;
						LauncherLog.Instance.Info("pre download version url", ("url", (object)text));
						val3 = UrlPrefixHttpRequest.httpRequest(text).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CGetPreDownloadVersionCfg_003Ed__39>(ref val3, ref this);
							return;
						}
						goto IL_0132;
					}
					if (_003Cconfig_003E5__5 != null)
					{
						if (_003Cconfig_003E5__5.UpdateTime.Value > _003CsaveTime_003E5__4)
						{
							LauncherLog.Instance.Info("update local time of pre download version.", default(ReadOnlySpan<(string, object)>));
							LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadVerCfgUpdateTime, _003Cconfig_003E5__5.UpdateTime.Value);
						}
						LauncherLog.Instance.Info("set pre download version", default(ReadOnlySpan<(string, object)>));
						RemoteInfo.Instance.PreVerConfig = _003Cconfig_003E5__5;
						if (LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadConfig, "") != RemoteInfo.Instance.PreVerConfig.PackageVersion)
						{
							LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadConfig, RemoteInfo.Instance.PreVerConfig.PackageVersion);
						}
						val2 = preDownloadManager.GetPreDownloadTierVersionCfg().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CGetPreDownloadVersionCfg_003Ed__39>(ref val2, ref this);
							return;
						}
						goto IL_03e9;
					}
					LauncherLog.Instance.Error("pre download version is not exist.", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
					IL_03e9:
					val2.GetResult();
					val4 = VideoPreDownload.Instance.InitVideoPreDownload(preDownloadManager.Config.MixUri, RemoteInfo.Instance.PreVerConfig.PackageVersion, preDownloadManager.Platform);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetPreDownloadVersionCfg_003Ed__39>(ref val, ref this);
						return;
					}
					break;
					IL_0132:
					result = val3.GetResult();
					if (result.Code != 200)
					{
						LauncherLog.Instance.Warn("request pre download version failed.", ("code", (object)result.Code));
						goto IL_0286;
					}
					if (result.Result == null || result.Result.Trim().Length == 0)
					{
						LauncherLog.Instance.Warn("pre download version content is empty.", default(ReadOnlySpan<(string, object)>));
						goto IL_0286;
					}
					text2 = result.Result.Trim();
					text3 = null;
					if (UKuroLauncherLibrary.Decrypt(text2, ref text3))
					{
						RemoteVersionConfig remoteVersionConfig = new RemoteVersionConfig(new Partial<RemoteVersionConfig>(LauncherJson.Parse<RemoteVersionConfig>(text3)));
						if (!remoteVersionConfig.UpdateTime.HasValue)
						{
							LauncherLog.Instance.Error("time of pre download version is invalid.", default(ReadOnlySpan<(string, object)>));
						}
						else if (remoteVersionConfig.UpdateTime.Value < _003CsaveTime_003E5__4)
						{
							LauncherLog.Instance.Error("pre download version is out date.", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							LauncherLog.Instance.Info("get the pre download version", default(ReadOnlySpan<(string, object)>));
							if (_003Cconfig_003E5__5 == null || remoteVersionConfig.UpdateTime.Value > _003Cconfig_003E5__5.UpdateTime.Value)
							{
								_003Cconfig_003E5__5 = remoteVersionConfig;
							}
						}
						goto IL_0286;
					}
					goto end_IL_000e;
					IL_0286:
					_003Ci_003E5__6++;
					goto IL_0298;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CverCfgRoute_003E5__2 = null;
				_003CprefixList_003E5__3 = null;
				_003Cconfig_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CverCfgRoute_003E5__2 = null;
			_003CprefixList_003E5__3 = null;
			_003Cconfig_003E5__5 = null;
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
	private struct _003CInit_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string platform;

		public PreDownloadManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadManager preDownloadManager = _003C_003E4__this;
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
						goto IL_0120;
					}
					LauncherLog.Instance.Info("PreDownloadManager Init", ("platform", (object)platform));
					preDownloadManager.Platform = platform;
					val2 = preDownloadManager.CheckPreDownloadConfig();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__24>(ref val, ref this);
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
				if (preDownloadManager.HasPreDownloadConfig())
				{
					LauncherLog.Instance.Info("PreDownloadManager Init, exist preDownload config, check resource", default(ReadOnlySpan<(string, object)>));
					val2 = preDownloadManager.CheckResource();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0120;
				}
				goto end_IL_000e;
				IL_0120:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CTick_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreDownloadManager _003C_003E4__this;

		public float deltaSeconds;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadManager preDownloadManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				preDownloadManager.Interval += deltaSeconds;
				UniTask val2;
				if (preDownloadManager.Interval >= 600f)
				{
					preDownloadManager.Interval -= 600f;
					val2 = preDownloadManager.CheckPreDownloadConfig();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTick_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				if (preDownloadManager.HasPreDownloadConfig())
				{
					val2 = preDownloadManager.CheckResource();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTick_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0107;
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

	private const int TICK_INTERVAL_S = 600;

	private static IPreDownload? PreDownload;

	private string Platform = "";

	private EPreDownloadState PreDownloadState;

	private object? PreDownloadRunToken;

	private PreDownloadConfig? Config;

	private readonly HashSet<Action> EnabledCbSet = new HashSet<Action>();

	private readonly HashSet<Action> CompleteCbSet = new HashSet<Action>();

	private UKuroTickManager? TickMgr;

	private Action<float>? TickDelegate;

	private float Interval;

	private PreDownloadUiEvent? UiAgent;

	private bool CheckedRes;

	private DiffUpdate? DiffUpdater;

	private RemoteVersionConfig? PreTierConfig;

	private List<RequireFileInfo> RequireFiles = new List<RequireFileInfo>();

	private long TotalDownSize;

	private long NeedSpace;

	static PreDownloadManager()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PreDownload = null;
	}

	public static IPreDownload Get()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (PreDownload == null)
		{
			string text = KuroApplication.IniPlatformNameIncludeEditor();
			switch (text)
			{
			case "Android":
			case "IOS":
			case "OpenHarmony":
				UniTaskExtensions.Forget(((PreDownloadManager)(PreDownload = new PreDownloadManager())).Init(text));
				break;
			default:
				PreDownload = new NullPreDownload();
				break;
			}
		}
		return PreDownload;
	}

	private PreDownloadManager()
	{
	}

	public static string getLocalText(string? textTableId, params string[] args)
	{
		if (string.IsNullOrEmpty(textTableId))
		{
			return string.Empty;
		}
		string hotPatchText = LauncherConfigLib.Instance.GetHotPatchText(textTableId);
		if (hotPatchText == null)
		{
			return string.Empty;
		}
		string text = hotPatchText;
		for (int i = 0; i < args.Length; i++)
		{
			string newValue = args[i];
			string oldValue = "{" + i + "}";
			text = text.Replace(oldValue, newValue);
		}
		return text;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__24))]
	protected UniTask Init(string platform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.platform = platform;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CheckEnabledWithTick()
	{
		LauncherLog.Instance.Info("PreDownloadManager add tick to check preDownload config", default(ReadOnlySpan<(string, object)>));
		if (!IsPreDownloadEnabled())
		{
			AddTick();
		}
	}

	public void TryRemoveTick()
	{
		RemoveTick();
	}

	protected void AddTick()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		if (TickMgr == null || !((UnrealObject)TickMgr).IsValid())
		{
			if (Launch.LaunchGameInstance == null || !((UnrealObject)Launch.LaunchGameInstance).IsValid())
			{
				LauncherLog.Instance.Error("PreDownaloadManager AddTick ->Launch game instance is not valid", default(ReadOnlySpan<(string, object)>));
				return;
			}
			TickMgr = new UKuroTickManager((UnrealUObject)(object)Launch.LaunchGameInstance, (string)null, (EObjectFlags)0);
			TickDelegate = TickCallback;
			Interval = 0f;
			TickMgr.AddTick((ETickingGroup)0, DelegateUtils.ToManualReleaseDelegate<FTickHandler>((Delegate)TickDelegate), 0);
		}
		void TickCallback(float deltaSeconds)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(Tick(deltaSeconds));
		}
	}

	protected void RemoveTick()
	{
		if (TickDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(TickDelegate);
			TickDelegate = null;
		}
		if (TickMgr != null)
		{
			TickMgr.RemoveTick((ETickingGroup)0);
			TickMgr = null;
		}
		Interval = 0f;
	}

	[AsyncStateMachine(typeof(_003CTick_003Ed__29))]
	protected UniTask Tick(float deltaSeconds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTick_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.deltaSeconds = deltaSeconds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTick_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckPreDownloadConfig_003Ed__30))]
	protected UniTask CheckPreDownloadConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPreDownloadConfig_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPreDownloadConfig_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddEnabledEvent(Action cb)
	{
		if (HasPreDownloadConfig())
		{
			cb();
		}
		else if (cb != null)
		{
			EnabledCbSet.Add(cb);
		}
	}

	public void RemoveEnabledEvent(Action cb)
	{
		if (cb != null)
		{
			EnabledCbSet.Remove(cb);
		}
	}

	public void AddCompleteEvent(Action cb)
	{
		if (cb != null)
		{
			CompleteCbSet.Add(cb);
		}
	}

	public void RemoveCompleteEvent(Action cb)
	{
		if (cb != null)
		{
			CompleteCbSet.Remove(cb);
		}
	}

	private bool HasPreDownloadConfig()
	{
		return Config != null;
	}

	public bool IsPreDownloadEnabled()
	{
		if (HasPreDownloadConfig())
		{
			return CheckedRes;
		}
		return false;
	}

	public void SetView(IPreDownloadUiEvent ui)
	{
		if (UiAgent != null)
		{
			UiAgent.SetView(ui);
		}
	}

	public void ClearView()
	{
		if (UiAgent != null)
		{
			UiAgent.ClearView();
		}
	}

	[AsyncStateMachine(typeof(_003CGetPreDownloadVersionCfg_003Ed__39))]
	protected UniTask GetPreDownloadVersionCfg()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetPreDownloadVersionCfg_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetPreDownloadVersionCfg_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetPreDownloadTierVersionCfg_003Ed__40))]
	protected UniTask<bool> GetPreDownloadTierVersionCfg()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetPreDownloadTierVersionCfg_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetPreDownloadTierVersionCfg_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string? ResolvePreDownloadTierLabel()
	{
		if (!RemoteInfo.Instance.IsResourceQualityTierEnabled())
		{
			return null;
		}
		string text = LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	protected void InitPreDownloadVersion()
	{
		if (RemoteInfo.Instance.PreVerConfig == null)
		{
			LauncherLog.Instance.Error("pre download version is not exist", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LauncherLog.Instance.Info("init pre download version config", default(ReadOnlySpan<(string, object)>));
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		string packageVersion = RemoteInfo.Instance.PreVerConfig.PackageVersion;
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		var (flag, a) = VersionInfo.TryParse(packageVersion);
		var (flag2, b) = VersionInfo.TryParse(appVersion);
		if (!flag || !flag2)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("appVer", appVersion);
			buffer[1] = ("nextAppVersion", packageVersion);
			instance.Error("app version is invalid", buffer);
			return;
		}
		if (VersionInfo.LessThanOrEqual(a, b))
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("appVer", appVersion);
			buffer2[1] = ("nextAppVersion", packageVersion);
			instance2.Error("next app version is invalid", buffer2);
			return;
		}
		if (!RemoteInfo.Instance.PreVerConfig.ResVersions.TryGetValue("resource", out VersionItem value))
		{
			throw new Exception("预下载远程版本配置中，没有resource的信息");
		}
		string mixUri = Config.MixUri;
		ResPackageInfo item = new ResPackageInfo(mixUri, new ResourceVersionInfo(packageVersion, packageVersion, value.IndexSha1), IsPreDownload: true);
		list.Add(item);
		if (!RemoteInfo.Instance.PreVerConfig.ResVersions.TryGetValue("shader", out VersionItem value2))
		{
			throw new Exception("预下载远程版本配置中，没有shader类型的信息");
		}
		list.Add(new ResPackageInfo(mixUri, new ShaderVersionInfo(packageVersion, packageVersion, value2.IndexSha1), IsPreDownload: true));
		LauncherLog.Instance.Info("add shader pre download ver info", ("version", (object)value2.Version));
		HashSet<string> hashSet = new HashSet<string>();
		IReadOnlyList<LaunchLangDefine> allLanguageDefines = LauncherLanguageLib.Instance.GetAllLanguageDefines();
		for (int i = 0; i < allLanguageDefines.Count; i++)
		{
			LaunchLangDefine launchLangDefine = allLanguageDefines[i];
			if (!hashSet.Contains(launchLangDefine.AudioCode))
			{
				if (!RemoteInfo.Instance.PreVerConfig.ResVersions.TryGetValue(launchLangDefine.AudioCode, out VersionItem value3))
				{
					throw new Exception("预下载远程版本配置中，没有多语言" + launchLangDefine.AudioCode + "的信息");
				}
				ResPackageInfo item2 = new ResPackageInfo(mixUri, new LanguageVersionInfo(packageVersion, packageVersion, value3.IndexSha1, launchLangDefine.AudioCode), IsPreDownload: true);
				hashSet.Add(launchLangDefine.AudioCode);
				list.Add(item2);
			}
		}
		foreach (KeyValuePair<string, VersionItem> resVersion in RemoteInfo.Instance.PreVerConfig.ResVersions)
		{
			string key = resVersion.Key;
			VersionItem value4 = resVersion.Value;
			if (key.StartsWith("Option_"))
			{
				string text = key.Replace("Option_", "");
				ResPackageInfo resPackageInfo = new ResPackageInfo(mixUri, new OptionalDownloadVersionInfo(packageVersion, packageVersion, value4.IndexSha1, text), IsPreDownload: true);
				bool flag3 = resPackageInfo.ResourceVersionInfo.RecordVersion != "";
				bool flag4 = !ResPackageInfo.OptionalDownLoadInfo.ContainsKey(text);
				if (!flag3 && !flag4)
				{
					LauncherLog.Instance.Info("skip optional pre download (未下过且非新增)", ("packName", (object)text));
					continue;
				}
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("packName", text);
				buffer3[1] = ("downloaded", flag3);
				buffer3[2] = ("isNewBlock", flag4);
				instance3.Info("add optional download pre download ver info", buffer3);
				list.Add(resPackageInfo);
			}
		}
		string text2 = ((PreTierConfig != null) ? ResolvePreDownloadTierLabel() : null);
		if (!string.IsNullOrEmpty(text2) && PreTierConfig != null)
		{
			if (PreTierConfig.ResVersions.TryGetValue("resource", out VersionItem value5))
			{
				list.Add(new ResPackageInfo(mixUri, new TierResourceVersionInfo(packageVersion, packageVersion, value5.IndexSha1, text2), IsPreDownload: true));
			}
			HashSet<string> hashSet2 = new HashSet<string>();
			for (int j = 0; j < allLanguageDefines.Count; j++)
			{
				LaunchLangDefine launchLangDefine2 = allLanguageDefines[j];
				if (!hashSet2.Contains(launchLangDefine2.AudioCode) && PreTierConfig.ResVersions.TryGetValue(launchLangDefine2.AudioCode, out VersionItem value6))
				{
					hashSet2.Add(launchLangDefine2.AudioCode);
					list.Add(new ResPackageInfo(mixUri, new TierLanguageVersionInfo(packageVersion, packageVersion, value6.IndexSha1, launchLangDefine2.AudioCode, text2), IsPreDownload: true));
				}
			}
			foreach (KeyValuePair<string, VersionItem> resVersion2 in PreTierConfig.ResVersions)
			{
				if (resVersion2.Key.StartsWith("Option_"))
				{
					string packKey = resVersion2.Key.Replace("Option_", "");
					list.Add(new ResPackageInfo(mixUri, new TierOptionalDownloadVersionInfo(packageVersion, packageVersion, resVersion2.Value.IndexSha1, packKey, text2), IsPreDownload: true));
				}
			}
			LauncherLog.Instance.Info("预下载已追加当前档位的分级包", ("tier", (object)text2));
		}
		UrlPrefixDownload downloader = new UrlPrefixDownload();
		UpdateReportEvent reportEvent = new UpdateReportEvent("PreDownload");
		UiAgent = new PreDownloadUiEvent();
		DiffUpdater = new DiffUpdate(list, downloader, UiAgent, reportEvent, forceUpdate: false, EUpdateType.PreDownload);
		var (extraFileSpace, extraRequireFileInfo) = VideoPreDownload.Instance.AnalyzePreDownloadRequireFiles();
		DiffUpdater.RegisterExtraRequireFiles(extraFileSpace, extraRequireFileInfo);
	}

	[AsyncStateMachine(typeof(_003CCheckResource_003Ed__43))]
	protected UniTask CheckResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckResource_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckResource_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadPreResources_003Ed__44))]
	protected UniTask DownloadPreResources()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadPreResources_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadPreResources_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public long GetDownloadSize()
	{
		return TotalDownSize;
	}

	public long GetNeedSpace()
	{
		return NeedSpace;
	}

	public void Start(EPreDownloadMode mode)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("start pre download.", ("mode", (object)mode));
		UniTaskExtensions.Forget(DownloadPreResources());
	}

	public void Stop()
	{
		if (PreDownloadState == EPreDownloadState.Patching)
		{
			LauncherLog.Instance.Info("doing patch now.", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LauncherLog.Instance.Info("stop pre download.", default(ReadOnlySpan<(string, object)>));
		if (DiffUpdater != null)
		{
			DiffUpdater.Stop();
		}
		PreDownloadState = EPreDownloadState.Stopped;
	}

	public void Resume()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (PreDownloadState == EPreDownloadState.Patching)
		{
			LauncherLog.Instance.Info("still doing patch now.", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LauncherLog.Instance.Info("resume pre download.", default(ReadOnlySpan<(string, object)>));
		if (DiffUpdater != null)
		{
			DiffUpdater.Resume();
		}
		UniTaskExtensions.Forget(DownloadPreResources());
	}

	public bool IsDownloading()
	{
		return PreDownloadState == EPreDownloadState.Downloading;
	}

	public bool IsComplete()
	{
		return PreDownloadState == EPreDownloadState.Finished;
	}

	public EPreDownloadState GetState()
	{
		return PreDownloadState;
	}
}
