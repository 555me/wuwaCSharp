using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class ResourceUpdate
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public ResourceUpdate _003C_003E4__this;

		public Func<float, UniTask> progressCb;

		internal void _003CCheckResourceFiles_003Eb__1(int curProgress, int totalCount)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (progressCb != null)
			{
				float arg = (float)curProgress * 1f / (float)totalCount;
				UniTaskExtensions.Forget(progressCb(arg));
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckResourceFiles_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ResourceUpdate _003C_003E4__this;

		public Func<float, UniTask> progressCb;

		private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

		private Dictionary<string, PatchFileInfo> _003CmountInfoMap_003E5__2;

		private bool _003CneedSaveMountFile_003E5__3;

		private int _003Ccount_003E5__4;

		private int _003Ci_003E5__5;

		private UKuroCheckFiles _003CkuroCheckFiles_003E5__6;

		private int _003Cidx_003E5__7;

		private PatchFileInfo _003Cinfo_003E5__8;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0714: Unknown result type (might be due to invalid IL or missing references)
			//IL_0719: Unknown result type (might be due to invalid IL or missing references)
			//IL_0721: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06db: Unknown result type (might be due to invalid IL or missing references)
			//IL_06df: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Expected Obj, but got Unknown
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceUpdate resourceUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				UniTask val3;
				int num2;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass26_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.progressCb = progressCb;
					if (!resourceUpdate.UpdateIndexOnly)
					{
						_003CmountInfoMap_003E5__2 = resourceUpdate.ReadMountFileInfo();
						bool flag = resourceUpdate.PakList.Count == _003CmountInfoMap_003E5__2.Count;
						_003CneedSaveMountFile_003E5__3 = !flag;
						resourceUpdate.RequestList = new List<RequestFileInfo>();
						resourceUpdate.ViewInfoList = new Dictionary<string, DownloadViewInfo>();
						resourceUpdate.UpdateSize = 0L;
						_003Ccount_003E5__4 = ((resourceUpdate.PakList != null) ? resourceUpdate.PakList.Count : 0);
						_003Ci_003E5__5 = 0;
						resourceUpdate.NeedSpace = 0L;
						_003CkuroCheckFiles_003E5__6 = null;
						if (BaseConfigController.Instance.IsUseThreadCheck())
						{
							_003CkuroCheckFiles_003E5__6 = new UKuroCheckFiles();
							_003CkuroCheckFiles_003E5__6.TmpSuffix = ".download";
						}
						_003Cidx_003E5__7 = 0;
						goto IL_039e;
					}
					result = true;
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02c9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0499;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0730;
					}
					IL_0730:
					val.GetResult();
					break;
					IL_039e:
					if (_003Cidx_003E5__7 < resourceUpdate.PakList.Count)
					{
						_003Cinfo_003E5__8 = resourceUpdate.PakList[_003Cidx_003E5__7];
						if (BaseConfigController.Instance.IsUseThreadCheck() && _003CkuroCheckFiles_003E5__6 != null)
						{
							FKuroCheckInfoEntry val2 = GetCheckFileInfo(_003Cinfo_003E5__8, EResFile.PAK);
							if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
							{
								_003CkuroCheckFiles_003E5__6.CheckList.Add(val2);
							}
							val2 = GetCheckFileInfo(_003Cinfo_003E5__8, EResFile.SIG);
							if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
							{
								_003CkuroCheckFiles_003E5__6.CheckList.Add(val2);
							}
							val2 = GetCheckFileInfo(_003Cinfo_003E5__8, EResFile.UCAS);
							if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
							{
								_003CkuroCheckFiles_003E5__6.CheckList.Add(val2);
							}
							val2 = GetCheckFileInfo(_003Cinfo_003E5__8, EResFile.UTOC);
							if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
							{
								_003CkuroCheckFiles_003E5__6.CheckList.Add(val2);
							}
						}
						else
						{
							resourceUpdate.UpdateSize += resourceUpdate.CheckFilesNeedUpdate(_003Cinfo_003E5__8, resourceUpdate.RequestList, resourceUpdate.ViewInfoList);
							float arg = (float)_003Ci_003E5__5 * 1f / (float)_003Ccount_003E5__4;
							_003Ci_003E5__5++;
							if (_003C_003E8__1.progressCb != null)
							{
								val3 = _003C_003E8__1.progressCb(arg);
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckResourceFiles_003Ed__26>(ref val, ref this);
									return;
								}
								goto IL_02c9;
							}
						}
						goto IL_02d0;
					}
					if (BaseConfigController.Instance.IsUseThreadCheck() && _003CkuroCheckFiles_003E5__6 != null)
					{
						_003C_003Ec__DisplayClass26_0 obj = _003C_003E8__1;
						UniTaskCompletionSource tcs = new UniTaskCompletionSource();
						_003CkuroCheckFiles_003E5__6.ProgressDelegate.Add((Action<int, int>)((int curProgress, int totalCount) =>
						{
							//IL_001b: Unknown result type (might be due to invalid IL or missing references)
							if (obj.progressCb != null)
							{
								float arg2 = (float)curProgress * 1f / (float)totalCount;
								UniTaskExtensions.Forget(obj.progressCb(arg2));
							}
						}));
						_003CkuroCheckFiles_003E5__6.CompleteDelegate.Add((Action)(() =>
						{
							//IL_001d: Unknown result type (might be due to invalid IL or missing references)
							if (obj.progressCb != null)
							{
								UniTaskExtensions.Forget(obj.progressCb(1f));
							}
							tcs.TrySetResult();
						}));
						_003CkuroCheckFiles_003E5__6.Check();
						val3 = tcs.Task;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckResourceFiles_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_0499;
					}
					if (_003C_003E8__1.progressCb == null)
					{
						break;
					}
					val3 = _003C_003E8__1.progressCb(1f);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckResourceFiles_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0730;
					IL_038c:
					_003Cidx_003E5__7++;
					goto IL_039e;
					IL_02c9:
					val.GetResult();
					goto IL_02d0;
					IL_02d0:
					if (!_003CneedSaveMountFile_003E5__3)
					{
						if (!_003CmountInfoMap_003E5__2.TryGetValue(_003Cinfo_003E5__8.Name, out PatchFileInfo value))
						{
							_003CneedSaveMountFile_003E5__3 = true;
							goto IL_038c;
						}
						_003CneedSaveMountFile_003E5__3 = value.PakSha1 != _003Cinfo_003E5__8.PakSha1 || value.SigSha1 != _003Cinfo_003E5__8.SigSha1 || value.UtocSha1 != _003Cinfo_003E5__8.UtocSha1 || value.UcasSha1 != _003Cinfo_003E5__8.UcasSha1 || value.MountOrder != _003Cinfo_003E5__8.MountOrder;
					}
					_003Cinfo_003E5__8 = null;
					goto IL_038c;
					IL_0499:
					val.GetResult();
					num2 = _003CkuroCheckFiles_003E5__6.CheckList.Num();
					for (int num3 = 0; num3 < num2; num3++)
					{
						FKuroCheckInfoEntry val4 = _003CkuroCheckFiles_003E5__6.CheckList.Get(num3);
						if (val4.Result == -1)
						{
							LauncherLog instance = LauncherLog.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("file", val4.FilePath);
							buffer[1] = ("hash", val4.Hash);
							buffer[2] = ("size", val4.Size);
							instance.Error("检测文件哈希值出错，结果未知", buffer);
							throw new Exception("检测文件哈希值出错");
						}
						if (val4.Result != 0 && val4.Result != 2)
						{
							long num4 = 0L;
							if (val4.Result == 1)
							{
								num4 = UKuroLauncherLibrary.GetFileSize(val4.FilePath + ".download");
								num4 = ((num4 >= 0) ? num4 : 0);
							}
							resourceUpdate.NeedSpace += val4.Size - num4;
							resourceUpdate.UpdateSize += val4.Size;
							if (!resourceUpdate.ShouldRestart)
							{
								resourceUpdate.ShouldRestart = val4.NeedRestart;
							}
							RequestFileInfo requestFileInfo = new RequestFileInfo
							{
								FileName = val4.FileName,
								Url = val4.Url,
								SavePath = val4.FilePath,
								HashString = val4.Hash,
								Size = val4.Size,
								bUseDownloadCache = true
							};
							resourceUpdate.RequestList.Add(requestFileInfo);
							DownloadViewInfo downloadViewInfo = new DownloadViewInfo
							{
								Name = requestFileInfo.FileName,
								Size = requestFileInfo.Size,
								SavedSize = 0L
							};
							resourceUpdate.ViewInfoList[downloadViewInfo.Name] = downloadViewInfo;
						}
					}
					_003CkuroCheckFiles_003E5__6.Clear();
					break;
				}
				if (_003CneedSaveMountFile_003E5__3)
				{
					resourceUpdate.NeedReMount = true;
					resourceUpdate.SaveMountFile();
					if (!resourceUpdate.VersionMisc.IsFirstUpdateResources())
					{
						UKuroLauncherLibrary.SetRestartApp((byte)2);
					}
				}
				LauncherLog.Instance.Info("需要更新文件大小", ("size", (object)resourceUpdate.UpdateSize));
				HotPatchLog hotPatchLog = new HotPatchLog
				{
					s_step_id = "check_resource_files",
					s_update_type = resourceUpdate.ResType
				};
				Dictionary<string, object> value2 = new Dictionary<string, object>
				{
					["NeedDownloadSize"] = resourceUpdate.UpdateSize.ToString(),
					["NeedFilesCount"] = resourceUpdate.RequestList?.Count
				};
				hotPatchLog.s_step_result = LauncherJson.Stringify(value2);
				HotPatchLogReport.Instance.Report(hotPatchLog);
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CmountInfoMap_003E5__2 = null;
				_003CkuroCheckFiles_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CmountInfoMap_003E5__2 = null;
			_003CkuroCheckFiles_003E5__6 = null;
			_003C_003Et__builder.SetResult(result);
			FKuroCheckInfoEntry? GetCheckFileInfo(PatchFileInfo info, EResFile fileType)
			{
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Expected Obj, but got Unknown
				var (num5, hash) = ((_003C_003Ec__DisplayClass26_0)(object)this)._003C_003E4__this.GetPatchFileInfo(info, fileType);
				if (num5 > 0)
				{
					return new FKuroCheckInfoEntry
					{
						FileName = info.Name + fileType.ToEnumString(),
						FilePath = info.SavePath + fileType.ToEnumString(),
						Url = info.FileUrl + fileType.ToEnumString(),
						Hash = hash,
						Size = num5,
						Result = -1
					};
				}
				return null;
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
	private struct _003CDownloadIndexFile_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IDownloadResult> _003C_003Et__builder;

		public ResourceUpdate _003C_003E4__this;

		private List<string> _003Clog_infos_003E5__2;

		private Awaiter<IDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceUpdate resourceUpdate = _003C_003E4__this;
			IDownloadResult result;
			try
			{
				Awaiter<IDownloadResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0287;
				}
				List<string> indexSha1s = resourceUpdate.VersionMisc.GetIndexSha1s();
				List<string> indexSavePaths = resourceUpdate.VersionMisc.GetIndexSavePaths(resourceUpdate.PathMisc);
				List<string> indexFileNames = resourceUpdate.VersionMisc.GetIndexFileNames();
				bool flag = false;
				_003Clog_infos_003E5__2 = new List<string>();
				List<RequestFileInfo> list = new List<RequestFileInfo>();
				for (int i = 0; i < indexSavePaths.Count; i++)
				{
					string text = indexSavePaths[i];
					string text2 = indexSha1s[i];
					string text3 = indexFileNames[i];
					if (UKuroLauncherLibrary.CheckFileSha1(text, text2))
					{
						LauncherLog.Instance.Info("已下载过index文件", ("file", (object)text));
						continue;
					}
					flag = true;
					if (UBlueprintPathsLibrary.FileExists(text))
					{
						UKuroLauncherLibrary.DeleteFile(text);
					}
					LauncherLog.Instance.Info("开始下载index文件", ("file", (object)text));
					string resUri = BaseConfigController.Instance.GetResUri();
					string url = $"{resUri}/{resourceUpdate.PathMisc.GetPlatform()}/{text3}";
					list.Add(new RequestFileInfo
					{
						HashString = text2,
						Size = 0L,
						bUseDownloadCache = false,
						Url = url,
						SavePath = text
					});
					_003Clog_infos_003E5__2.Add(text3);
				}
				if (flag)
				{
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "start_download_index",
						s_update_type = resourceUpdate.ResType,
						s_step_result = LauncherJson.Stringify(_003Clog_infos_003E5__2)
					};
					HotPatchLogReport.Instance.Report(data);
					val = resourceUpdate.DownloadProxy.RequestFiles(list, bRestUrl: true, 3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003CDownloadIndexFile_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0287;
				}
				LauncherLog.Instance.Info("已下载过所有indexes文件", default(ReadOnlySpan<(string, object)>));
				result = new IDownloadResult
				{
					Success = true,
					DownloadState = EDownloadState.Success,
					HttpCode = 0
				};
				goto end_IL_000e;
				IL_0287:
				IDownloadResult result2 = val.GetResult();
				HotPatchLog hotPatchLog = new HotPatchLog
				{
					s_step_id = "end_download_index",
					s_update_type = resourceUpdate.ResType
				};
				if (result2.Success)
				{
					LauncherLog.Instance.Info("下载indexes文件成功", default(ReadOnlySpan<(string, object)>));
					resourceUpdate.VersionMisc.UpdateVersion(resourceUpdate.WorldContext);
				}
				else
				{
					LauncherLog.Instance.Error("下载index文件失败!", ("resType", (object)resourceUpdate.ResType));
				}
				HotPatchLogResult value = new HotPatchLogResult
				{
					success = result2.Success,
					info = _003Clog_infos_003E5__2
				};
				hotPatchLog.s_step_result = LauncherJson.Stringify(value);
				HotPatchLogReport.Instance.Report(hotPatchLog);
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Clog_infos_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Clog_infos_003E5__2 = null;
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
	private struct _003CDownloadResourceFiles_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IDownloadResult> _003C_003Et__builder;

		public ResourceUpdate _003C_003E4__this;

		public Action<long, long, long, long> viewCb;

		public Action<string, long, long, long> progressCb;

		private Awaiter<IDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceUpdate resourceUpdate = _003C_003E4__this;
			IDownloadResult result2;
			try
			{
				ResourceUpdate resourceUpdate2;
				Action<long, long, long, long> viewCb;
				Action<string, long, long, long> progressCb;
				long startDownloadTime;
				long lastUpdateTime;
				long downloadSpeed;
				int speedUpdateInterval;
				long totalDownloadSize;
				Awaiter<IDownloadResult> val;
				if (num != 0)
				{
					resourceUpdate2 = _003C_003E4__this;
					viewCb = this.viewCb;
					progressCb = this.progressCb;
					startDownloadTime = 0L;
					lastUpdateTime = 0L;
					downloadSpeed = 0L;
					speedUpdateInterval = -1;
					totalDownloadSize = 0L;
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "start_download_paks",
						s_update_type = resourceUpdate.ResType
					};
					HotPatchLogReport.Instance.Report(data);
					LauncherLog.Instance.Info("开始下载补丁文件", default(ReadOnlySpan<(string, object)>));
					long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					startDownloadTime = num2;
					lastUpdateTime = startDownloadTime;
					val = resourceUpdate.DownloadProxy.RequestFiles(resourceUpdate.RequestList, bRestUrl: false, 3, Cb, bNeedEvaluate: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003CDownloadResourceFiles_003Ed__27>(ref val, ref this);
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
				HotPatchLog hotPatchLog = new HotPatchLog
				{
					s_step_id = "end_download_paks",
					s_update_type = resourceUpdate.ResType
				};
				if (!result.Success)
				{
					LauncherLog.Instance.Error("下载补丁失败!", ("resType", (object)resourceUpdate.ResType));
					hotPatchLog.s_step_result = "failed";
					HotPatchLogReport.Instance.Report(hotPatchLog);
					result2 = result;
				}
				else
				{
					LauncherLog.Instance.Info("补丁下载完成，并校验成功", default(ReadOnlySpan<(string, object)>));
					hotPatchLog.s_step_result = "success";
					HotPatchLogReport.Instance.Report(hotPatchLog);
					result2 = result;
				}
				void Cb(string fileName, string showName, long thisTimeReceive, long receiveSize, long savedSize)
				{
					if (resourceUpdate2.ViewInfoList.TryGetValue(fileName, out DownloadViewInfo value))
					{
						value.SavedSize = savedSize;
					}
					long num3 = 0L;
					foreach (DownloadViewInfo value2 in resourceUpdate2.ViewInfoList.Values)
					{
						num3 += value2.SavedSize.GetValueOrDefault();
					}
					totalDownloadSize += thisTimeReceive;
					long num4 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					long num5 = num4 - lastUpdateTime;
					speedUpdateInterval -= (int)num5;
					if (speedUpdateInterval < 0 && num4 != startDownloadTime)
					{
						speedUpdateInterval = 500;
						downloadSpeed = totalDownloadSize * 1000 / (num4 - startDownloadTime);
						totalDownloadSize = 0L;
						startDownloadTime = num4;
					}
					lastUpdateTime = num4;
					if (viewCb != null)
					{
						viewCb(thisTimeReceive, num3, resourceUpdate2.UpdateSize, downloadSpeed);
					}
					if (progressCb != null)
					{
						progressCb(showName, downloadSpeed, num3, resourceUpdate2.UpdateSize);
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

	private const float HUNDRED_PERCENT = 1f;

	private readonly UrlPrefixDownload DownloadProxy;

	private readonly string ResType = "";

	private readonly AppVersionMisc VersionMisc;

	private readonly AppPathMisc PathMisc;

	private bool ShouldRestart;

	private List<PatchFileInfo>? PakList;

	private UObject WorldContext;

	private bool NeedReMount;

	private ERestartType? RestartType;

	private readonly bool UpdateIndexOnly;

	private List<RequestFileInfo>? RequestList;

	private Dictionary<string, DownloadViewInfo>? ViewInfoList;

	private long UpdateSize;

	private long NeedSpace;

	public ResourceUpdate(UObject? worldContext = null, UrlPrefixDownload? downloader = null, AppVersionMisc? versionMisc = null, AppPathMisc? pathMisc = null, bool updateIndexOnly = false)
	{
		WorldContext = worldContext;
		DownloadProxy = downloader;
		VersionMisc = versionMisc;
		PathMisc = pathMisc;
		UpdateIndexOnly = updateIndexOnly;
		ResType = VersionMisc.GetResType();
	}

	public void ResetWorldContext(UObject worldContext)
	{
		WorldContext = worldContext;
	}

	public static (bool, List<PatchFileInfo>) ReadPatchInfoList(List<string> indexPaths, List<string> versions, AppVersionMisc versionMisc, AppPathMisc pathMisc)
	{
		List<PatchFileInfo> list = new List<PatchFileInfo>();
		if (indexPaths == null || versions == null || indexPaths.Count != versions.Count)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("indexPathsLength", indexPaths?.Count);
			buffer[1] = ("versionsLength", versions?.Count);
			instance.Warn("index列表参数，或versions列表参数不匹配", buffer);
			return (false, list);
		}
		for (int i = 0; i < indexPaths.Count; i++)
		{
			string text = indexPaths[i];
			string text2 = versions[i];
			string text3 = null;
			if (!UKuroStaticLibrary.LoadFileToString(ref text3, text))
			{
				LauncherLog.Instance.Warn("index文件不存在", ("file", (object)text));
				return (false, list);
			}
			string text4 = null;
			if (!UKuroLauncherLibrary.Decrypt(text3, ref text4))
			{
				LauncherLog.Instance.Warn("index文件内容无法解析", ("file", (object)text));
				return (false, list);
			}
			string text5 = (text4 ?? "").Trim();
			if (string.IsNullOrEmpty(text5))
			{
				continue;
			}
			JsonDocument jsonDocument;
			try
			{
				jsonDocument = JsonDocument.Parse(text5);
			}
			catch
			{
				continue;
			}
			using (jsonDocument)
			{
				if (!jsonDocument.RootElement.TryGetProperty(text2, out var value))
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("file", text);
					buffer2[1] = ("version", text2);
					instance2.Warn("index文件内容取不到版本信息", buffer2);
					return (false, list);
				}
				foreach (JsonElement item in value.EnumerateArray())
				{
					string text6 = item.GetString() ?? "";
					if (!string.IsNullOrEmpty(text6))
					{
						string[] array = text6.Split(',');
						if (array.Length >= 12)
						{
							PatchFileInfo patchFileInfo = new PatchFileInfo();
							patchFileInfo.Name = ((array[0].Length >= 4) ? array[0].Substring(0, array[0].Length - 4) : array[0]);
							patchFileInfo.NeedRestart = array[1] == "1";
							patchFileInfo.MountType = int.Parse(array[2]);
							string packageVersion = versionMisc.GetPackageVersion();
							string resUri = BaseConfigController.Instance.GetResUri();
							patchFileInfo.FileUrl = $"{resUri}/{pathMisc.GetPlatform()}/{patchFileInfo.Name}";
							patchFileInfo.SavePath = $"{pathMisc.GetPatchSaveDir()}{packageVersion}/{versionMisc.GetResType()}/{patchFileInfo.Name}";
							patchFileInfo.PakSize = long.Parse(array[4]);
							patchFileInfo.PakSha1 = array[5];
							patchFileInfo.MountOrder = int.Parse(array[3]);
							patchFileInfo.UtocSize = long.Parse(array[6]);
							patchFileInfo.UtocSha1 = array[7];
							patchFileInfo.UcasSize = long.Parse(array[8]);
							patchFileInfo.UcasSha1 = array[9];
							patchFileInfo.SigSize = long.Parse(array[10]);
							patchFileInfo.SigSha1 = array[11];
							list.Add(patchFileInfo);
						}
					}
				}
			}
		}
		return (true, list);
	}

	private Dictionary<string, PatchFileInfo> ReadMountFileInfo()
	{
		Dictionary<string, PatchFileInfo> dictionary = new Dictionary<string, PatchFileInfo>();
		string mountFilePath = VersionMisc.GetMountFilePath();
		if (!UBlueprintPathsLibrary.FileExists(mountFilePath))
		{
			return dictionary;
		}
		TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(mountFilePath);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			string[] array = val.Get(i).Split(',');
			if (array.Length >= 9)
			{
				PatchFileInfo patchFileInfo = new PatchFileInfo();
				patchFileInfo.Name = ((array[1] == VersionMisc.GetResType()) ? array[0] : (array[0] + "_" + array[1]));
				patchFileInfo.PakSha1 = array[4];
				patchFileInfo.SigSha1 = array[5];
				patchFileInfo.UtocSha1 = array[6];
				patchFileInfo.UcasSha1 = array[7];
				patchFileInfo.MountOrder = int.Parse(array[8]);
				dictionary[patchFileInfo.Name] = patchFileInfo;
			}
		}
		return dictionary;
	}

	private void SaveMountFile()
	{
		string text = "";
		for (int i = 0; i < PakList.Count; i++)
		{
			PatchFileInfo patchFileInfo = PakList[i];
			text += $"{patchFileInfo.Name},{VersionMisc.GetResType()},{(patchFileInfo.NeedRestart ? "1" : "0")},{patchFileInfo.MountType},{patchFileInfo.PakSha1},{patchFileInfo.SigSha1},{patchFileInfo.UtocSha1},{patchFileInfo.UcasSha1},{patchFileInfo.MountOrder}\n";
		}
		UKuroStaticLibrary.SaveStringToFile(text, VersionMisc.GetMountFilePath(), false);
	}

	private (long, string) GetPatchFileInfo(PatchFileInfo info, EResFile fileType)
	{
		return fileType switch
		{
			EResFile.PAK => (info.PakSize.GetValueOrDefault(), info.PakSha1), 
			EResFile.UTOC => (info.UtocSize.GetValueOrDefault(), info.UtocSha1), 
			EResFile.UCAS => (info.UcasSize.GetValueOrDefault(), info.UcasSha1), 
			EResFile.SIG => (info.SigSize.GetValueOrDefault(), info.SigSha1), 
			_ => (0L, ""), 
		};
	}

	private long CheckFileNeedUpdate(PatchFileInfo info, List<RequestFileInfo> requestList, Dictionary<string, DownloadViewInfo> viewInfoList, EResFile fileType)
	{
		var (num, text) = GetPatchFileInfo(info, fileType);
		if (num <= 0)
		{
			return 0L;
		}
		long num2 = 0L;
		string text2 = fileType.ToEnumString();
		string text3 = info.SavePath + text2;
		string text4 = info.SavePath + text2 + ".download";
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "HotPatchCheckResHash";
		HotPatchCheckResHashLogInfo hotPatchCheckResHashLogInfo = new HotPatchCheckResHashLogInfo
		{
			FileName = text3
		};
		HotPatchLogResult value = new HotPatchLogResult
		{
			success = false,
			info = hotPatchCheckResHashLogInfo
		};
		bool flag = true;
		bool flag2 = true;
		if (UKuroLauncherLibrary.GetFileSize(text3) == num)
		{
			if (flag || UKuroLauncherLibrary.CheckFileSha1(text3, text))
			{
				flag2 = false;
			}
			else
			{
				hotPatchCheckResHashLogInfo.Infos.Add("file size equal and sha1 different.");
			}
		}
		long num3 = UKuroLauncherLibrary.GetFileSize(text4);
		if (flag2)
		{
			if (UBlueprintPathsLibrary.FileExists(text3))
			{
				UKuroLauncherLibrary.DeleteFile(text3);
			}
			if (num3 > num)
			{
				UKuroLauncherLibrary.DeleteFile(text4);
				num3 = 0L;
			}
			else if (num3 == num)
			{
				if (UKuroLauncherLibrary.CheckFileSha1(text4, text))
				{
					if (UKuroLauncherLibrary.MoveFile(text3, text4))
					{
						flag2 = false;
					}
				}
				else
				{
					UKuroLauncherLibrary.DeleteFile(text4);
					num3 = 0L;
				}
			}
		}
		if (flag2)
		{
			num3 = ((num3 >= 0) ? num3 : 0);
			NeedSpace += num - num3;
			RequestFileInfo requestFileInfo = new RequestFileInfo();
			requestFileInfo.FileName = info.Name + text2;
			requestFileInfo.Url = info.FileUrl + text2;
			requestFileInfo.SavePath = text3;
			requestFileInfo.HashString = text;
			requestFileInfo.Size = num;
			requestFileInfo.bUseDownloadCache = true;
			num2 += num;
			requestList.Add(requestFileInfo);
			DownloadViewInfo downloadViewInfo = new DownloadViewInfo();
			downloadViewInfo.Name = requestFileInfo.FileName;
			downloadViewInfo.Size = requestFileInfo.Size;
			downloadViewInfo.SavedSize = 0L;
			viewInfoList[downloadViewInfo.Name] = downloadViewInfo;
		}
		if (hotPatchCheckResHashLogInfo.Infos.Count > 0)
		{
			hotPatchLog.s_step_result = LauncherJson.Stringify(value);
			HotPatchLogReport.Instance.Report(hotPatchLog);
		}
		return num2;
	}

	private long CheckFilesNeedUpdate(PatchFileInfo info, List<RequestFileInfo> requestList, Dictionary<string, DownloadViewInfo> viewInfoList)
	{
		long num = 0L;
		num += CheckFileNeedUpdate(info, requestList, viewInfoList, EResFile.PAK);
		num += CheckFileNeedUpdate(info, requestList, viewInfoList, EResFile.UTOC);
		num += CheckFileNeedUpdate(info, requestList, viewInfoList, EResFile.UCAS);
		num += CheckFileNeedUpdate(info, requestList, viewInfoList, EResFile.SIG);
		if (!ShouldRestart && num > 0)
		{
			ShouldRestart = info.NeedRestart;
		}
		return num;
	}

	public bool CheckResourceVersion()
	{
		bool flag = VersionMisc.HasNewResourceVersionBaseOnPackage();
		bool flag2 = VersionMisc.IsBasePackageSplited();
		HotPatchLog hotPatchLog = new HotPatchLog
		{
			s_step_id = "check_resource_version",
			s_update_type = ResType
		};
		if (!flag && !flag2)
		{
			if (!VersionMisc.HasUpdated())
			{
				VersionMisc.UpdateVersion(WorldContext);
			}
			if (VersionMisc.IsFirstUpdateResources())
			{
				VersionMisc.UpdateSavedVersion(WorldContext);
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Type", ResType);
			buffer[1] = ("PackageVersion", VersionMisc.GetPackageVersion());
			buffer[2] = ("LatestVersion", VersionMisc.GetLatestVersion());
			instance.Info("原始包版本，直接可进入游戏", buffer);
			Dictionary<string, object> value = new Dictionary<string, object>
			{
				{
					"PackageVersion",
					VersionMisc.GetPackageVersion()
				},
				{
					"LatestVersion",
					VersionMisc.GetLatestVersion()
				},
				{ "NeedUpdate", false },
				{ "BasePackageSplited", flag2 }
			};
			hotPatchLog.s_step_result = LauncherJson.Stringify(value);
			HotPatchLogReport.Instance.Report(hotPatchLog);
		}
		Dictionary<string, object> value2 = new Dictionary<string, object>
		{
			{
				"PackageVersion",
				VersionMisc.GetPackageVersion()
			},
			{
				"LatestVersion",
				VersionMisc.GetLatestVersion()
			},
			{ "NeedUpdate", true },
			{ "BasePackageSplited", flag2 }
		};
		hotPatchLog.s_step_result = LauncherJson.Stringify(value2);
		HotPatchLogReport.Instance.Report(hotPatchLog);
		return flag | flag2;
	}

	[AsyncStateMachine(typeof(_003CDownloadIndexFile_003Ed__24))]
	public UniTask<IDownloadResult> DownloadIndexFile()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadIndexFile_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadIndexFile_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool ResolveIndexFile()
	{
		if (UpdateIndexOnly)
		{
			return true;
		}
		List<string> indexSavePaths = VersionMisc.GetIndexSavePaths(PathMisc);
		List<string> updatePreVersions = VersionMisc.GetUpdatePreVersions();
		bool flag = false;
		(bool, List<PatchFileInfo>) tuple = ReadPatchInfoList(indexSavePaths, updatePreVersions, VersionMisc, PathMisc);
		flag = tuple.Item1;
		PakList = tuple.Item2;
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "resolve_index";
		hotPatchLog.s_update_type = ResType;
		hotPatchLog.s_step_result = (flag ? "success" : "failed");
		HotPatchLogReport.Instance.Report(hotPatchLog);
		return flag;
	}

	[AsyncStateMachine(typeof(_003CCheckResourceFiles_003Ed__26))]
	public UniTask<bool> CheckResourceFiles(Func<float, UniTask>? progressCb = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckResourceFiles_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.progressCb = progressCb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckResourceFiles_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadResourceFiles_003Ed__27))]
	public UniTask<IDownloadResult> DownloadResourceFiles(Action<string, long, long, long>? progressCb = null, Action<long, long, long, long>? viewCb = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadResourceFiles_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
		obj._003C_003E4__this = this;
		obj.progressCb = progressCb;
		obj.viewCb = viewCb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadResourceFiles_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckNeedRestartApp()
	{
		NeedReMount = RequestList.Count > 0;
		RestartType = ERestartType.None;
		if (VersionMisc.IsFirstUpdateResources())
		{
			VersionMisc.UpdateSavedVersion(WorldContext);
			RestartType = ERestartType.HotFixComplete;
		}
		else
		{
			RestartType = ERestartType.RepairComplete;
		}
		LauncherLog.Instance.Info("检测是否需要重启", default(ReadOnlySpan<(string, object)>));
		bool num = UKuroLauncherLibrary.NeedRestartApp() > 0 || ShouldRestart || !UKuroLauncherLibrary.IsFirstIntoLauncher();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("LastSetNeedRestart", UKuroLauncherLibrary.NeedRestartApp());
		buffer[1] = ("bNeedRestart", ShouldRestart);
		buffer[2] = ("firstIntoLauncher", UKuroLauncherLibrary.IsFirstIntoLauncher());
		instance.Info("开始检测下载的pak是否需要重启", buffer);
		if (num)
		{
			LauncherLog.Instance.Info("检测到下载的资源需要重启！", default(ReadOnlySpan<(string, object)>));
			UKuroLauncherLibrary.SetRestartApp((byte)RestartType.Value);
		}
		LauncherLog.Instance.Info("完成检测是否需要重启", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	public IRevertVersionInfo GetRevertInfo()
	{
		bool flag = VersionMisc.NeedRevert();
		HashSet<string> revertVersions = VersionMisc.GetRevertVersions();
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		IRevertVersionInfo result = new RevertVersionInfo
		{
			NeedRevert = flag,
			Paks = hashSet,
			Files = hashSet2
		};
		if (!flag)
		{
			return result;
		}
		string text = $"{PathMisc.GetPatchSaveDir()}{VersionMisc.GetPackageVersion()}/{VersionMisc.GetResType()}/";
		TArray<string> files = UKuroStaticLibrary.GetFiles(text, "*");
		int num = files.Num();
		for (int i = 0; i < num; i++)
		{
			string text2 = files.Get(i);
			string text3 = text2.ToLowerInvariant();
			string text4 = (text3.EndsWith(".download") ? text3.Substring(0, text3.LastIndexOf('.')) : text3);
			if (text4.EndsWith(".txt"))
			{
				int num2 = text4.LastIndexOf('.');
				int num3 = text4.LastIndexOf('_');
				string item = text4.Substring(num3 + 1, num2 - num3 - 1);
				if (revertVersions.Contains(item))
				{
					hashSet2.Add(text + text2);
				}
			}
			else
			{
				if (!text4.EndsWith(EResFile.PAK.ToEnumString()) && !text4.EndsWith(EResFile.SIG.ToEnumString()) && !text4.EndsWith(EResFile.UTOC.ToEnumString()) && !text4.EndsWith(EResFile.UCAS.ToEnumString()))
				{
					continue;
				}
				int num4 = text4.LastIndexOf('-');
				int num5 = text4.LastIndexOf('-', num4 - 1);
				string item2 = text4.Substring(num5 + 1, num4 - num5 - 1);
				if (revertVersions.Contains(item2))
				{
					string item3 = text + text2;
					hashSet2.Add(item3);
					if (text4.EndsWith(EResFile.PAK.ToEnumString()))
					{
						hashSet.Add(item3);
					}
				}
			}
		}
		return result;
	}

	public long GetUpdateSize()
	{
		return UpdateSize;
	}

	public List<PatchFileInfo>? GetPakList()
	{
		return PakList;
	}

	public Dictionary<string, DownloadViewInfo>? GetViewInfoList()
	{
		return ViewInfoList;
	}

	public List<RequestFileInfo>? GetRequestList()
	{
		return RequestList;
	}

	public bool GetNeedRemount()
	{
		return NeedReMount;
	}

	public bool GetNeedRestart()
	{
		return UKuroLauncherLibrary.NeedRestartApp() > 0;
	}

	public string GetResType()
	{
		return ResType;
	}

	public long GetNeedSpace()
	{
		return NeedSpace;
	}
}
