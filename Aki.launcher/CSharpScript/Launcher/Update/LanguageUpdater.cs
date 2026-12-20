using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class LanguageUpdater
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewDiffUpdate_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LanguageUpdater _003C_003E4__this;

		public IResourceUpdateView updateViewImplement;

		private bool _003Csuccess_003E5__2;

		private long _003CneedSize_003E5__3;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> _003C_003Eu__3;

		private Awaiter<(bool, List<RequireFileInfo>, long)> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_0423: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0568: Unknown result type (might be due to invalid IL or missing references)
			//IL_056d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0533: Unknown result type (might be due to invalid IL or missing references)
			//IL_0538: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_054d: Unknown result type (might be due to invalid IL or missing references)
			//IL_054f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LanguageUpdater languageUpdater = _003C_003E4__this;
			try
			{
				if ((uint)num > 8u)
				{
					languageUpdater.UpdateView.SetImplement(updateViewImplement);
					languageUpdater.IsDownloading = true;
					languageUpdater.DiffResInfo?.ResourceVersionInfo.RecordUse(bUse: true);
					_003Csuccess_003E5__2 = true;
				}
				try
				{
					Awaiter<List<RequestFileInfo>> val4;
					Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> val3;
					Awaiter<(bool, List<RequireFileInfo>, long)> val2;
					Awaiter<bool> val;
					List<RequestFileInfo> result2;
					bool flag;
					List<RequireFileInfo> requireFiles;
					bool flag2;
					List<RequireFileInfo> requireFiles2;
					long needSpace;
					bool result;
					switch (num)
					{
					default:
						val4 = languageUpdater.DiffUpdater.HasContentOnRemote().GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CNewDiffUpdate_003Ed__16>(ref val4, ref this);
							return;
						}
						goto IL_00d4;
					case 0:
						val4 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d4;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013d;
					case 2:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d4;
					case 3:
						val3 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_026e;
					case 4:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0306;
					case 5:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03a8;
					case 6:
						val2 = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_043f;
					case 7:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04ed;
					case 8:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_04ed:
						result = val.GetResult();
						_003Csuccess_003E5__2 = result;
						if (_003Csuccess_003E5__2)
						{
							val = languageUpdater.DiffUpdater.MoveSameFiles().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 8);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewDiffUpdate_003Ed__16>(ref val, ref this);
								return;
							}
							break;
						}
						LauncherLog.Instance.Error("下载缺失的语言资源失败！", default(ReadOnlySpan<(string, object)>));
						goto end_IL_004a;
						IL_00d4:
						result2 = val4.GetResult();
						val = languageUpdater.DiffUpdater.DownloadManifests(result2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewDiffUpdate_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_013d;
						IL_0306:
						val.GetResult();
						LauncherLog.Instance.Error("分析语言资源失败！空间不足", ("needSize", (object)_003CneedSize_003E5__3));
						goto end_IL_004a;
						IL_013d:
						result = val.GetResult();
						_003Csuccess_003E5__2 = result;
						if (_003Csuccess_003E5__2)
						{
							val = languageUpdater.DiffUpdater.ResolveManifests().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewDiffUpdate_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_01d4;
						}
						LauncherLog.Instance.Error("下载语言资源清单失败！", default(ReadOnlySpan<(string, object)>));
						goto end_IL_004a;
						IL_03a8:
						result = val.GetResult();
						_003Csuccess_003E5__2 = result;
						if (_003Csuccess_003E5__2)
						{
							val2 = languageUpdater.DiffUpdater.ExecutePatch().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__4 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long)>, _003CNewDiffUpdate_003Ed__16>(ref val2, ref this);
								return;
							}
							goto IL_043f;
						}
						LauncherLog.Instance.Error("下载语言资源失败！", default(ReadOnlySpan<(string, object)>));
						goto end_IL_004a;
						IL_026e:
						(flag, requireFiles, _003CneedSize_003E5__3, _, _, _) = val3.GetResult();
						if (!flag)
						{
							_003Csuccess_003E5__2 = false;
							val = updateViewImplement.ShowNotEnoughSpaceConfirmation(_003CneedSize_003E5__3).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewDiffUpdate_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_0306;
						}
						val = languageUpdater.DiffUpdater.DownloadFiles(requireFiles, _003CneedSize_003E5__3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewDiffUpdate_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_03a8;
						IL_043f:
						(flag2, requireFiles2, needSpace) = val2.GetResult();
						if (flag2)
						{
							val = languageUpdater.DiffUpdater.DownloadMissFiles(requireFiles2, needSpace, flag2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 7);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewDiffUpdate_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_04ed;
						}
						_003Csuccess_003E5__2 = false;
						LauncherLog.Instance.Error("合并语言资源失败！", default(ReadOnlySpan<(string, object)>));
						goto end_IL_004a;
						IL_01d4:
						result = val.GetResult();
						_003Csuccess_003E5__2 = result;
						if (_003Csuccess_003E5__2)
						{
							val3 = languageUpdater.DiffUpdater.AnalyzeRequireFiles().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__3 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)>, _003CNewDiffUpdate_003Ed__16>(ref val3, ref this);
								return;
							}
							goto IL_026e;
						}
						LauncherLog.Instance.Error("解析语言资源清单失败！", default(ReadOnlySpan<(string, object)>));
						goto end_IL_004a;
					}
					result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					if (!_003Csuccess_003E5__2)
					{
						LauncherLog.Instance.Error("移动语言资源失败！", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						_003Csuccess_003E5__2 = languageUpdater.DiffUpdater.ProcessRecord();
						if (!_003Csuccess_003E5__2)
						{
							LauncherLog.Instance.Error("保存语言资源版本记录失败！", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							languageUpdater.DiffUpdater.MountFiles();
							languageUpdater.CalculateDownloadStatus("LanguageUpdater Update");
							if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
							{
								UKuroPakMountStatic.StartSha1Check();
							}
						}
					}
					end_IL_004a:;
				}
				catch (Exception error)
				{
					LauncherLog.Instance.ErrorWithStack("下载语音资源出异常", error, default(ReadOnlySpan<(string, object)>));
				}
				finally
				{
					if (num < 0 && !_003Csuccess_003E5__2)
					{
						languageUpdater.IsDownloading = false;
						languageUpdater.CalculateDownloadStatus("NewDiffUpdate failed");
						throw new Exception("热更语音包资源失败");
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
	private struct _003COldUpdate_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LanguageUpdater _003C_003E4__this;

		public IResourceUpdateView updateViewImplement;

		public UObject worldContext;

		private long _003CneedSpace_003E5__2;

		private bool _003CbIsEnough_003E5__3;

		private Awaiter<IDownloadResult> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LanguageUpdater languageUpdater = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter<IDownloadResult> val2;
				IDownloadResult result;
				bool flag;
				switch (num)
				{
				default:
					languageUpdater.UpdateView.SetImplement(updateViewImplement);
					languageUpdater.IsDownloading = true;
					languageUpdater.Updater.ResetWorldContext(worldContext);
					if (languageUpdater.Updater.CheckResourceVersion())
					{
						val2 = languageUpdater.Updater.DownloadIndexFile().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003COldUpdate_003Ed__15>(ref val2, ref this);
							return;
						}
						goto IL_00c1;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				case 1:
					try
					{
						if (num != 1)
						{
							val = languageUpdater.Updater.CheckResourceFiles().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COldUpdate_003Ed__15>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
						}
						flag = val.GetResult();
					}
					catch (Exception error)
					{
						LauncherLog.Instance.ErrorWithStack("校验资源文件出异常", error, default(ReadOnlySpan<(string, object)>));
						flag = false;
					}
					if (flag && languageUpdater.Updater.GetUpdateSize() > 0)
					{
						_003CneedSpace_003E5__2 = languageUpdater.Updater.GetNeedSpace();
						_003CbIsEnough_003E5__3 = false;
						goto IL_01c6;
					}
					goto end_IL_000e;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024a;
				case 3:
					break;
					IL_01c6:
					_003CbIsEnough_003E5__3 = UKuroLauncherLibrary.DoesDiskHaveEnoughSpace(UKuroLauncherLibrary.GameSavedDir(), _003CneedSpace_003E5__2);
					if (!_003CbIsEnough_003E5__3)
					{
						val = languageUpdater.UpdateView.ShowNotEnoughSpaceConfirmation(_003CneedSpace_003E5__2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COldUpdate_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_024a;
					}
					goto IL_025f;
					IL_024a:
					if (val.GetResult())
					{
						goto IL_025f;
					}
					AppUtil.QuitGame("NotEnoughSpace");
					goto IL_026a;
					IL_00c1:
					result = val2.GetResult();
					if (result == null || !result.Success || !result.Success)
					{
						throw new Exception("下载Index文件失败！");
					}
					if (languageUpdater.Updater.ResolveIndexFile())
					{
						goto case 1;
					}
					goto end_IL_000e;
					IL_026a:
					if (!_003CbIsEnough_003E5__3)
					{
						throw new Exception("磁盘空间不足");
					}
					break;
					IL_025f:
					if (!_003CbIsEnough_003E5__3)
					{
						goto IL_01c6;
					}
					goto IL_026a;
				}
				try
				{
					if (num != 3)
					{
						val2 = languageUpdater.Updater.DownloadResourceFiles(null, languageUpdater._003COldUpdate_003Eg__ProgressCb_007C15_0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003COldUpdate_003Ed__15>(ref val2, ref this);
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
				catch (Exception error2)
				{
					LauncherLog.Instance.ErrorWithStack("下载语音资源出异常", error2, default(ReadOnlySpan<(string, object)>));
					result = null;
				}
				if (result == null || !result.Success || !result.Success)
				{
					throw new Exception("下载语音包资源失败");
				}
				flag = languageUpdater.Updater.CheckNeedRestartApp();
				if (!flag)
				{
					throw new Exception("检测使用语音包是否需要重启app失败");
				}
				languageUpdater.IsDownloading = false;
				bool needRemount = languageUpdater.Updater.GetNeedRemount();
				List<PatchFileInfo> pakList = languageUpdater.Updater.GetPakList();
				if (needRemount && pakList != null)
				{
					List<PatchFileInfo>.Enumerator enumerator = pakList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PatchFileInfo current = enumerator.Current;
							string text = current.SavePath + EResFile.PAK.ToEnumString();
							UKuroPakMountStatic.MountPak(text, current.MountOrder);
							if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
							{
								UKuroPakMountStatic.AddSha1Check(text, current.PakSha1);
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
					languageUpdater.CalculateDownloadStatus("LanguageUpdater Update");
					if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
					{
						UKuroPakMountStatic.StartSha1Check();
					}
				}
				if (!flag)
				{
					throw new Exception("热更语音包资源失败");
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdate_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LanguageUpdater _003C_003E4__this;

		public IResourceUpdateView updateViewImplement;

		public UObject worldContext;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LanguageUpdater languageUpdater = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0075;
				}
				if (num != 1)
				{
					UniTask val2 = languageUpdater.NewDiffUpdate(updateViewImplement, worldContext);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdate_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0075;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				val.GetResult();
				goto end_IL_000e;
				IL_0075:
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

	public ELanguageDownloadStatus Status;

	public bool IsDownloading;

	public long LocalDiskSize;

	public long TotalDiskSize;

	public string LanguageCode = "";

	public UrlPrefixDownload? Downloader;

	public ResourceUpdate? Updater;

	public DiffUpdate? DiffUpdater;

	public LanguageVersionMisc? VersionMisc;

	public ResPackageInfo? DiffResInfo;

	public List<ResPackageInfo> RoleVoiceResInfos = new List<ResPackageInfo>();

	public LanguageUpdateViewAgent? UpdateView;

	public void Init(UObject worldContext, LanguageUpdateUiEvent? uiEvent)
	{
		VersionMisc.Init(worldContext);
		UpdateView = new LanguageUpdateViewAgent();
		uiEvent?.InitEvent(UpdateView);
		CalculateDownloadStatus("LanguageUpdater Init");
	}

	public void Delete(UObject worldContext)
	{
		if (ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceClearEnable())
		{
			SafeDeleteFile(VersionMisc.GetMountFilePath());
			List<PatchFileInfo> list = VersionMisc.ReadPatchFileInfoList();
			ResourceDiffUpdaterManager.Instance.VoiceModule.DeleteByAudioCode(LanguageCode);
			CalculateDownloadStatus("LanguageUpdater Delete");
			Status = ELanguageDownloadStatus.None;
		}
	}

	[AsyncStateMachine(typeof(_003CUpdate_003Ed__14))]
	public UniTask Update(IResourceUpdateView updateViewImplement, UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdate_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.updateViewImplement = updateViewImplement;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdate_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COldUpdate_003Ed__15))]
	private UniTask OldUpdate(IResourceUpdateView updateViewImplement, UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COldUpdate_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.updateViewImplement = updateViewImplement;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COldUpdate_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewDiffUpdate_003Ed__16))]
	private UniTask NewDiffUpdate(IResourceUpdateView updateViewImplement, UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDiffUpdate_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.updateViewImplement = updateViewImplement;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDiffUpdate_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Pause()
	{
		LauncherLog.Instance.Info("Pause Language Downloading.", default(ReadOnlySpan<(string, object)>));
		Downloader.CancelDownload();
		IsDownloading = false;
		CalculateDownloadStatus("LanguageUpdater Pause");
	}

	public void CalculateDownloadStatus(string? reason = null)
	{
		if (!UKuroLauncherLibrary.NeedHotPatch())
		{
			Status = ELanguageDownloadStatus.Done;
			IsDownloading = false;
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("NeedHotPatch", UKuroLauncherLibrary.NeedHotPatch());
			buffer[1] = ("Status", Status);
			buffer[2] = ("reason", reason);
			instance.Info("CalculateDownloadStatus", buffer);
			return;
		}
		if (DiffResInfo == null)
		{
			LauncherLog.Instance.Error("language res info is undefined", ("reason", (object)reason));
			return;
		}
		(long, long) tuple = DiffResInfo.CalculateSavedSizeAndTotalSize();
		long num = tuple.Item1;
		long num2 = tuple.Item2;
		bool flag = DiffResInfo.IsCompleteUpdate();
		foreach (ResPackageInfo roleVoiceResInfo in RoleVoiceResInfos)
		{
			(long, long) tuple2 = roleVoiceResInfo.CalculateSavedSizeAndTotalSize();
			long item = tuple2.Item1;
			long item2 = tuple2.Item2;
			num += item;
			num2 += item2;
			if (!roleVoiceResInfo.IsCompleteUpdate())
			{
				flag = false;
			}
		}
		LocalDiskSize = num;
		TotalDiskSize = num2;
		if (((num == num2) & flag) || !UKuroLauncherLibrary.NeedHotPatch() || CSharpScript.Launcher.Platform.Platform.Instance.IsHomeConsolePlatform() || CSharpScript.Launcher.Platform.Platform.Instance.IsMacPlatform())
		{
			Status = ELanguageDownloadStatus.Done;
			IsDownloading = false;
		}
		else if (num > 0 && num != num2)
		{
			Status = ELanguageDownloadStatus.Half;
		}
		else if (num == 0L)
		{
			Status = ELanguageDownloadStatus.None;
		}
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("LocalDiskSize", num);
		buffer2[1] = ("TotalDiskSize", num2);
		buffer2[2] = ("IsCompleteUpdate", flag);
		buffer2[3] = ("NeedHotPatch", UKuroLauncherLibrary.NeedHotPatch());
		buffer2[4] = ("Status", Status);
		buffer2[5] = ("reason", reason);
		instance2.Info("CalculateDownloadStatus", buffer2);
	}

	private static void SafeDeleteFile(string filePath)
	{
		LauncherLog.Instance.Info("SafeDeleteFile", ("path", (object)filePath));
		if (UBlueprintPathsLibrary.FileExists(filePath))
		{
			bool flag = UKuroLauncherLibrary.DeleteFile(filePath);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("path", filePath);
			buffer[1] = ("result", flag);
			instance.Info("SafeDeleteFile", buffer);
		}
	}
}
