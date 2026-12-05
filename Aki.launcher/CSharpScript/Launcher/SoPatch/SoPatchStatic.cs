using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Framework;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.SoPatch;

public class SoPatchStatic : Singleton, ITickable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckSoHash_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public SoPatchStatic _003C_003E4__this;

		public string soHash;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SoPatchStatic soPatchStatic = _003C_003E4__this;
			int result;
			try
			{
				SoPatchStatic soPatchStatic2;
				UniTaskCompletionSource<int> tcs;
				Awaiter<int> val;
				if (num != 0)
				{
					soPatchStatic2 = _003C_003E4__this;
					if (soPatchStatic.Verify == null)
					{
						soPatchStatic.Verify = new UKuroVerify();
					}
					tcs = new UniTaskCompletionSource<int>();
					soPatchStatic.Verify.CheckCallback.Add((Action<int>)Cb);
					soPatchStatic.Verify.CheckLib(soHash);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCheckSoHash_003Ed__12>(ref val, ref this);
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
				void Cb(int code)
				{
					soPatchStatic2.Verify.CheckCallback.Remove((Action<int>)Cb);
					tcs.TrySetResult(code);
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
	private struct _003CDownloadPatch_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public SoPatchStatic _003C_003E4__this;

		public int curVer;

		public string mixRoute;

		public string platform;

		private RequestFileInfo _003Cinfo_003E5__2;

		private Awaiter<IDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SoPatchStatic soPatchStatic = _003C_003E4__this;
			string result2;
			try
			{
				Awaiter<IDownloadResult> val;
				if (num != 0)
				{
					UrlPrefixDownload urlPrefixDownload = new UrlPrefixDownload();
					(int, string, string) fileInfo = soPatchStatic.Config.GetFileInfo(curVer);
					int item = fileInfo.Item1;
					string item2 = fileInfo.Item2;
					string item3 = fileInfo.Item3;
					string text = UKuroLauncherLibrary.GameSavedDir() + "Resources/" + UKuroLauncherLibrary.GetAppVersion() + "/So";
					if (!UBlueprintPathsLibrary.DirectoryExists(text))
					{
						UKuroLauncherLibrary.MakeDirectory(text);
					}
					_003Cinfo_003E5__2 = new RequestFileInfo();
					_003Cinfo_003E5__2.FileName = item2;
					_003Cinfo_003E5__2.Size = item;
					_003Cinfo_003E5__2.HashString = item3;
					_003Cinfo_003E5__2.bUseDownloadCache = true;
					_003Cinfo_003E5__2.SavePath = text + "/" + item2;
					_003Cinfo_003E5__2.Url = $"{mixRoute}/{platform}/So/{item2}";
					val = urlPrefixDownload.RequestFiles(new List<RequestFileInfo>(1) { _003Cinfo_003E5__2 }, bRestUrl: true, 3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003CDownloadPatch_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IDownloadResult result = val.GetResult();
				HotPatchLog data = new HotPatchLog
				{
					s_step_id = "so_download_patch",
					s_step_result = (result.Success ? "success" : "failed")
				};
				HotPatchLogReport.Instance.Report(data);
				if (result.Success)
				{
					LauncherLog.Instance.Info("download so patch.", ("success", (object)result.Success));
				}
				else
				{
					LauncherLog.Instance.Error("download so patch.", ("success", (object)result.Success));
				}
				result2 = (result.Success ? _003Cinfo_003E5__2.SavePath : "");
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cinfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cinfo_003E5__2 = null;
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
	private struct _003CFix_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SoPatchStatic _003C_003E4__this;

		private bool _003CisSkip_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SoPatchStatic soPatchStatic = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CisSkip_003E5__2 = false;
				}
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a0;
					}
					if (!soPatchStatic.IsProcessing)
					{
						UniTask val2 = soPatchStatic.FixInternal();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFix_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
					_003CisSkip_003E5__2 = true;
					LauncherLog.Instance.Info("so patch is processing, skip.", default(ReadOnlySpan<(string, object)>));
					goto end_IL_0019;
					IL_00a0:
					val.GetResult();
					end_IL_0019:;
				}
				catch (Exception error)
				{
					LauncherLog.Instance.ErrorWithStack("so fix failed.", error, default(ReadOnlySpan<(string, object)>));
				}
				finally
				{
					if (num < 0 && !_003CisSkip_003E5__2)
					{
						soPatchStatic.IsProcessing = false;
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
	private struct _003CFixInternal_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SoPatchStatic _003C_003E4__this;

		private string _003CappPlatform_003E5__2;

		private string _003CappParallel_003E5__3;

		private HotPatchLog _003CcleanLog_003E5__4;

		private string _003ClocalVer_003E5__5;

		private int _003CcurNum_003E5__6;

		private string _003CcurVer_003E5__7;

		private int _003ClocalNum_003E5__8;

		private HotPatchLog _003CcheckLog_003E5__9;

		private Dictionary<string, object> _003CcheckInfo_003E5__10;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private Awaiter<string> _003C_003Eu__3;

		private Awaiter<(bool IsSuccess, string Message)> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0729: Unknown result type (might be due to invalid IL or missing references)
			//IL_072e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0736: Unknown result type (might be due to invalid IL or missing references)
			//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_070e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0710: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0673: Unknown result type (might be due to invalid IL or missing references)
			//IL_0678: Unknown result type (might be due to invalid IL or missing references)
			//IL_067c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0681: Unknown result type (might be due to invalid IL or missing references)
			//IL_0696: Unknown result type (might be due to invalid IL or missing references)
			//IL_0698: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SoPatchStatic soPatchStatic = _003C_003E4__this;
			try
			{
				Awaiter val4;
				Awaiter<int> val3;
				Awaiter<string> val2;
				Awaiter<(bool, string)> val;
				string result;
				int result2;
				switch (num)
				{
				default:
					_003CappPlatform_003E5__2 = KuroApplication.IniPlatformNameIncludeEditor();
					if (!(_003CappPlatform_003E5__2 != "Android"))
					{
						if (UKuroTinkerTools.IsTinkerPackaged())
						{
							soPatchStatic.IsProcessing = true;
							_003CappParallel_003E5__3 = UKuroAndroidModelTools.GetAppParallel();
							_003CappParallel_003E5__3 = ((_003CappParallel_003E5__3 != null) ? _003CappParallel_003E5__3.Trim() : "");
							string mixUri = BaseConfigController.Instance.GetMixUri();
							UrlPrefixSelector.Instance.Init();
							List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
							UKuroSPTools.SetCDNConfig(string.Join(";", allPrefixList), mixUri);
							UniTask val5 = soPatchStatic.RequestConfig(_003CappParallel_003E5__3, allPrefixList, mixUri, _003CappPlatform_003E5__2);
							val4 = val5.GetAwaiter();
							if (!val4.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val4;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFixInternal_003Ed__13>(ref val4, ref this);
								return;
							}
							goto IL_0138;
						}
						LauncherLog.Instance.Info("so patch is not packaged, skip.", default(ReadOnlySpan<(string, object)>));
					}
					goto end_IL_000e;
				case 0:
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0138;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03fe;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06cd;
				case 3:
					{
						val = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_04c8:
					if (_003ClocalVer_003E5__5 == _003CcurVer_003E5__7)
					{
						LauncherLog.Instance.Info("so using version == remote version.", default(ReadOnlySpan<(string, object)>));
					}
					else if (UKuroTinkerTools.GetCurLoadingVersion() == _003CcurVer_003E5__7)
					{
						LauncherLog.Instance.Info("so loading version == remote version.", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						if (_003ClocalNum_003E5__8 <= 0)
						{
							UKuroTinkerTools.CleanPatch();
							_003CcleanLog_003E5__4.s_step_result = "local patch is invalid on remote";
							HotPatchLogReport.Instance.Report(_003CcleanLog_003E5__4);
							LauncherLog.Instance.Info("clean so patch, local: -1", default(ReadOnlySpan<(string, object)>));
						}
						if (_003CcurNum_003E5__6 > 0)
						{
							HotPatchLog hotPatchLog = new HotPatchLog
							{
								s_step_id = "so_discover_new"
							};
							Dictionary<string, object> dictionary = new Dictionary<string, object>
							{
								["Parallel"] = _003CappParallel_003E5__3,
								["NewNum"] = _003CcurNum_003E5__6,
								["NewVer"] = _003CcurVer_003E5__7,
								["OldNum"] = _003ClocalNum_003E5__8,
								["OldVer"] = _003ClocalVer_003E5__5 ?? ""
							};
							hotPatchLog.s_step_result = LauncherJson.Stringify(dictionary);
							HotPatchLogReport.Instance.Report(hotPatchLog);
							LauncherLog.Instance.Info("discover so new version.", ("info", (object)dictionary));
							string resUri = BaseConfigController.Instance.GetResUri();
							val2 = soPatchStatic.DownloadPatch(resUri, _003CappPlatform_003E5__2, _003CcurNum_003E5__6).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CFixInternal_003Ed__13>(ref val2, ref this);
								return;
							}
							goto IL_06cd;
						}
						LauncherLog.Instance.Info("there is no so patch.", default(ReadOnlySpan<(string, object)>));
					}
					goto end_IL_000e;
					IL_0138:
					val4.GetResult();
					_003CcleanLog_003E5__4 = new HotPatchLog();
					_003CcleanLog_003E5__4.s_step_id = "so_clean_patch";
					_003ClocalVer_003E5__5 = UKuroTinkerTools.GetCurApplyingVersion();
					if (soPatchStatic.Config != null)
					{
						soPatchStatic.GetDeviceAndAppInfo();
						(int, string, Dictionary<int, SoEnableInfo>) latestAvailableVer = soPatchStatic.Config.GetLatestAvailableVer(soPatchStatic.DeviceValue, soPatchStatic.OsVersion, soPatchStatic.Manufacturer, soPatchStatic.Model);
						_003CcurNum_003E5__6 = latestAvailableVer.Item1;
						_003CcurVer_003E5__7 = latestAvailableVer.Item2;
						Dictionary<int, SoEnableInfo> item = latestAvailableVer.Item3;
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("curNum", _003CcurNum_003E5__6);
						buffer[1] = ("curVer", _003CcurVer_003E5__7);
						buffer[2] = ("meetInfo", item);
						instance.Info("local can use available so path ver info.", buffer);
						(int, string) tuple = soPatchStatic.Config.FindVerNum(_003ClocalVer_003E5__5 ?? "", soPatchStatic.DeviceValue, soPatchStatic.OsVersion, soPatchStatic.Manufacturer, soPatchStatic.Model);
						_003ClocalNum_003E5__8 = tuple.Item1;
						string item2 = tuple.Item2;
						_003CcheckLog_003E5__9 = new HotPatchLog();
						_003CcheckLog_003E5__9.s_step_id = "so_local_check";
						_003CcheckInfo_003E5__10 = new Dictionary<string, object>
						{
							["Parallel"] = _003CappParallel_003E5__3,
							["VerNum"] = _003ClocalNum_003E5__8,
							["So"] = item2,
							["Check"] = false,
							["RetCode"] = -1,
							["MeetInfo"] = item
						};
						if (item2 != "")
						{
							LauncherLog.Instance.Info("so using.", default(ReadOnlySpan<(string, object)>));
							val3 = soPatchStatic.CheckSoHash(item2).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CFixInternal_003Ed__13>(ref val3, ref this);
								return;
							}
							goto IL_03fe;
						}
						_003CcheckLog_003E5__9.s_step_result = LauncherJson.Stringify(_003CcheckInfo_003E5__10);
						HotPatchLogReport.Instance.Report(_003CcheckLog_003E5__9);
						LauncherLog.Instance.Info("so not using.", default(ReadOnlySpan<(string, object)>));
						goto IL_04c8;
					}
					if (_003ClocalVer_003E5__5 != null && _003ClocalVer_003E5__5.Length > 0)
					{
						UKuroTinkerTools.CleanPatch();
						_003CcleanLog_003E5__4.s_step_result = "ts - remote has no patch";
						HotPatchLogReport.Instance.Report(_003CcleanLog_003E5__4);
						LauncherLog.Instance.Info("clean so patch, remote: -1", default(ReadOnlySpan<(string, object)>));
					}
					LauncherLog.Instance.Info("there is no so config.", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
					IL_06cd:
					result = val2.GetResult();
					if (result != null && result.Length > 0)
					{
						val = SoPatchWrapper.LoadPatch(result).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__4 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, string)>, _003CFixInternal_003Ed__13>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_03fe:
					result2 = val3.GetResult();
					_003CcheckInfo_003E5__10["Check"] = true;
					_003CcheckInfo_003E5__10["RetCode"] = result2;
					_003CcheckLog_003E5__9.s_step_result = LauncherJson.Stringify(_003CcheckInfo_003E5__10);
					HotPatchLogReport.Instance.Report(_003CcheckLog_003E5__9);
					if (result2 >= 0)
					{
						goto IL_04c8;
					}
					LauncherLog.Instance.Error("check lib failed!", default(ReadOnlySpan<(string, object)>));
					AppUtil.QuitGame("check lib failed!");
					goto end_IL_000e;
				}
				(bool, string) result3 = val.GetResult();
				if (result3.Item1)
				{
					UKuroTinkerTools.SetCurLoadingVersion(_003CcurVer_003E5__7);
				}
				HotPatchLog hotPatchLog2 = new HotPatchLog
				{
					s_step_id = "so_load_patch"
				};
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>
				{
					["Parallel"] = _003CappParallel_003E5__3,
					["NewNum"] = _003CcurNum_003E5__6,
					["NewVer"] = _003CcurVer_003E5__7,
					["Success"] = result3.Item1,
					["Message"] = result3.Item2 ?? ""
				};
				hotPatchLog2.s_step_result = LauncherJson.Stringify(dictionary2);
				HotPatchLogReport.Instance.Report(hotPatchLog2);
				if (result3.Item1)
				{
					LauncherLog.Instance.Info("load so patch.", ("info", (object)dictionary2));
				}
				else
				{
					LauncherLog.Instance.Error("load so patch.", ("info", (object)dictionary2));
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CappPlatform_003E5__2 = null;
				_003CappParallel_003E5__3 = null;
				_003CcleanLog_003E5__4 = null;
				_003ClocalVer_003E5__5 = null;
				_003CcurVer_003E5__7 = null;
				_003CcheckLog_003E5__9 = null;
				_003CcheckInfo_003E5__10 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CappPlatform_003E5__2 = null;
			_003CappParallel_003E5__3 = null;
			_003CcleanLog_003E5__4 = null;
			_003ClocalVer_003E5__5 = null;
			_003CcurVer_003E5__7 = null;
			_003CcheckLog_003E5__9 = null;
			_003CcheckInfo_003E5__10 = null;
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
	private struct _003CRequestConfig_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<string> prefixList;

		public string mixRoute;

		public string platform;

		public string appParallel;

		public SoPatchStatic _003C_003E4__this;

		private List<string> _003ChttpList_003E5__2;

		private SoPathConfig _003Ccfg_003E5__3;

		private int _003CsavedTime_003E5__4;

		private int _003ClatestTime_003E5__5;

		private int _003Cidx_003E5__6;

		private string _003Curl_003E5__7;

		private string _003Chttp_003E5__8;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SoPatchStatic soPatchStatic = _003C_003E4__this;
			try
			{
				Awaiter<IResponse> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0203;
				}
				IResponse response = null;
				_003ChttpList_003E5__2 = new List<string>();
				bool flag = KuroApplication.IsBuildShipping();
				for (int i = 0; i < prefixList.Count; i++)
				{
					string text = prefixList[i];
					bool num2;
					if (!flag)
					{
						if (text.StartsWith("http://"))
						{
							goto IL_006b;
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
					goto IL_006b;
					IL_006b:
					_003ChttpList_003E5__2.Add(text);
				}
				if (_003ChttpList_003E5__2.Count >= 3)
				{
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "so_request_cfg_start"
					};
					HotPatchLogReport.Instance.Report(data);
					ProcedureUtil.randomArray(_003ChttpList_003E5__2);
					_003Ccfg_003E5__3 = null;
					_003CsavedTime_003E5__4 = UKuroSPTools.GetSoVersionUpdateTime();
					_003ClatestTime_003E5__5 = _003CsavedTime_003E5__4;
					_003Cidx_003E5__6 = 0;
					goto IL_0541;
				}
				LauncherLog.Instance.Error("获取远程基础配置失败，原因：应用内置cdn前缀有效数量少于3个！", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0203:
				response = val.GetResult();
				if (response.Code != 200)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("reason", response.Result);
					buffer[1] = ("errorCode", response.Code);
					buffer[2] = ("http", _003Chttp_003E5__8);
					instance.Warn("从CDN获取so配置失败", buffer);
				}
				else if (response != null && response.Result != null && response.Result.Trim().Length != 0)
				{
					try
					{
						SoPathConfig soPathConfig = SoPathConfig.Parse(appParallel, response.Result);
						if (soPathConfig.UpdateTime < _003CsavedTime_003E5__4)
						{
							HotPatchLog hotPatchLog = new HotPatchLog
							{
								s_step_id = "so_cfg_invalid"
							};
							Dictionary<string, object> dictionary = new Dictionary<string, object>(3)
							{
								{ "Url", _003Chttp_003E5__8 },
								{ "Value", soPathConfig.UpdateTime }
							};
							if (soPathConfig.UpdateTime < 0)
							{
								LauncherLog.Instance.Error("so配置时间字段非法", ("Url", (object)_003Chttp_003E5__8));
								dictionary["Reason"] = "UpdateTime field is invalid";
								hotPatchLog.s_step_result = LauncherJson.Stringify(dictionary);
								HotPatchLogReport.Instance.Report(hotPatchLog);
							}
							else
							{
								LauncherLog instance2 = LauncherLog.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
								buffer2[0] = ("cdn", soPathConfig.UpdateTime);
								buffer2[1] = ("local", _003CsavedTime_003E5__4);
								instance2.Error("cdn上so配置过时", buffer2);
								dictionary["Reason"] = "cdn is out date";
								hotPatchLog.s_step_result = LauncherJson.Stringify(dictionary);
								HotPatchLogReport.Instance.Report(hotPatchLog);
							}
							goto IL_052f;
						}
						if (!soPathConfig.IsValid)
						{
							LauncherLog instance3 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
							buffer3[0] = ("urlPrefix", _003Curl_003E5__7);
							buffer3[1] = ("parallel", appParallel);
							instance3.Warn("无效so配置", buffer3);
							goto IL_052f;
						}
						if (_003Ccfg_003E5__3 == null || soPathConfig.UpdateTime > _003ClatestTime_003E5__5)
						{
							_003Ccfg_003E5__3 = soPathConfig;
							_003ClatestTime_003E5__5 = soPathConfig.UpdateTime;
							UKuroSPTools.SetSoVersionUpdateTime(_003ClatestTime_003E5__5);
						}
					}
					catch (Exception error)
					{
						LauncherLog instance4 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
						buffer4[0] = ("urlPrefix", _003Curl_003E5__7);
						buffer4[1] = ("parallel", appParallel);
						instance4.ErrorWithStack("解析so配置出错", error, buffer4);
					}
					_003Curl_003E5__7 = null;
					_003Chttp_003E5__8 = null;
				}
				goto IL_052f;
				IL_0541:
				if (_003Cidx_003E5__6 < _003ChttpList_003E5__2.Count)
				{
					_003Curl_003E5__7 = _003ChttpList_003E5__2[_003Cidx_003E5__6];
					_003Chttp_003E5__8 = $"{_003Curl_003E5__7}{mixRoute}/{platform}/so-version.json";
					val = UrlPrefixHttpRequest.httpRequest(_003Chttp_003E5__8).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestConfig_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0203;
				}
				HotPatchLog data2 = new HotPatchLog
				{
					s_step_id = "so_request_cfg_end",
					s_step_result = ((_003Ccfg_003E5__3 != null) ? ("app '" + appParallel + "' has get remote cfg") : ("app '" + appParallel + "' hasn't get remote cfg"))
				};
				HotPatchLogReport.Instance.Report(data2);
				if (_003Ccfg_003E5__3 != null)
				{
					soPatchStatic.Config = _003Ccfg_003E5__3;
				}
				goto end_IL_000e;
				IL_052f:
				_003Cidx_003E5__6++;
				goto IL_0541;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ChttpList_003E5__2 = null;
				_003Ccfg_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ChttpList_003E5__2 = null;
			_003Ccfg_003E5__3 = null;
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

	private UKuroVerify? Verify;

	private SoPathConfig? Config;

	private string OsVersion = "";

	private string Manufacturer = "";

	private string Model = "";

	private long DeviceValue;

	private static readonly int Interval;

	private int Current = 300000;

	private bool IsProcessing;

	private static SoPatchStatic? _instance;

	public static SoPatchStatic Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SoPatchStatic();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CRequestConfig_003Ed__9))]
	private UniTask RequestConfig(string appParallel, List<string> prefixList, string mixRoute, string platform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestConfig_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.appParallel = appParallel;
		obj.prefixList = prefixList;
		obj.mixRoute = mixRoute;
		obj.platform = platform;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestConfig_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GetDeviceAndAppInfo()
	{
		if (OsVersion != null && OsVersion.Length > 0)
		{
			return;
		}
		if (UKuroStaticLibrary.IsModuleLoaded("KuroSDK") && BaseConfigController.Instance.GetPublicValue("UseSDK") == "1")
		{
			string deviceId = UKuroSDKManager.GetBasicInfo().DeviceId;
			string text = UKuroStaticLibrary.HashStringWithSHA1(deviceId);
			if (text == null || text.Length == 0)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("DeviceId", deviceId ?? "");
				buffer[1] = ("SHA1", text ?? "");
				instance.Error("灰度检查: deviceId的SHA1值不合法", buffer);
			}
			else
			{
				DeviceValue = Convert.ToInt64(text.Substring(0, Math.Min(8, text.Length)), 16);
			}
		}
		Manufacturer = UKuroAndroidModelTools.GetManufacturer();
		Model = UKuroAndroidModelTools.GetModel();
		OsVersion = UKuroAndroidModelTools.GetAndroidVersion();
	}

	[AsyncStateMachine(typeof(_003CDownloadPatch_003Ed__11))]
	private UniTask<string> DownloadPatch(string mixRoute, string platform, int curVer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadPatch_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E4__this = this;
		obj.mixRoute = mixRoute;
		obj.platform = platform;
		obj.curVer = curVer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadPatch_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckSoHash_003Ed__12))]
	private UniTask<int> CheckSoHash(string soHash)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckSoHash_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj.soHash = soHash;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckSoHash_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFixInternal_003Ed__13))]
	private UniTask FixInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFixInternal_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFixInternal_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFix_003Ed__14))]
	public UniTask Fix()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFix_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFix_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Tick(float delta)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Current += (int)delta;
		if (Current >= Interval)
		{
			Current -= Interval;
			UniTaskExtensions.Forget(Fix());
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SoPatchStatic? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SoPatchStatic()
	{
		Interval = 300000;
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
