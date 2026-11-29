using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Update;

public class VideoResUpdate : Singleton
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass64_0
	{
		public VideoResUpdate _003C_003E4__this;

		public bool success;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnalyzeVideoManifests_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(List<LocalFileInfo>, List<RequireFileInfo>, long)> _003C_003Et__builder;

		public VideoResUpdate _003C_003E4__this;

		private List<LocalFileInfo> _003CextraFileSpace_003E5__2;

		private List<RequireFileInfo> _003CextraRequireFileInfo_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResUpdate videoResUpdate = _003C_003E4__this;
			(List<LocalFileInfo>, List<RequireFileInfo>, long) result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					videoResUpdate.ManifestInited = true;
					videoResUpdate.VideoDownloadState = EVideoResSizeType.StartMinNeed;
					_003CextraFileSpace_003E5__2 = new List<LocalFileInfo>();
					_003CextraRequireFileInfo_003E5__3 = new List<RequireFileInfo>();
					val = videoResUpdate.UpdateVideoSource().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAnalyzeVideoManifests_003Ed__78>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					(List<LocalFileInfo>, List<RequireFileInfo>, List<LocalFileInfo>, List<RequireFileInfo>, List<LocalFileInfo>, List<RequireFileInfo>, long, long) requireFiles = videoResUpdate.GetRequireFiles();
					List<LocalFileInfo> item = requireFiles.Item1;
					List<RequireFileInfo> item2 = requireFiles.Item2;
					long item3 = requireFiles.Item7;
					long item4 = requireFiles.Item8;
					_003CextraFileSpace_003E5__2 = item;
					_003CextraRequireFileInfo_003E5__3 = item2;
					if (item4 == item3)
					{
						LauncherLog.Instance.Info("VideoResUpdate all video resources are downloaded.", default(ReadOnlySpan<(string, object)>));
						videoResUpdate.VideoDownloadState = EVideoResSizeType.StartMaxNeed;
					}
					result = (_003CextraFileSpace_003E5__2, _003CextraRequireFileInfo_003E5__3, item3 - item4);
				}
				else
				{
					result = (_003CextraFileSpace_003E5__2, _003CextraRequireFileInfo_003E5__3, 0L);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CextraFileSpace_003E5__2 = null;
				_003CextraRequireFileInfo_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CextraFileSpace_003E5__2 = null;
			_003CextraRequireFileInfo_003E5__3 = null;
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
	private struct _003CDownloadVideoCfgManifestForConfig_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VideoResUpdate _003C_003E4__this;

		public string appVersion;

		public ETier? tier;

		public RemoteVideoConfigUpdateTime videoConfig;

		public string mixUri;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResUpdate videoResUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014c;
				}
				string videoManifestSavePath = videoResUpdate.GetVideoManifestSavePath(appVersion, tier);
				if (!UBlueprintPathsLibrary.FileExists(videoManifestSavePath))
				{
					goto IL_0073;
				}
				if (!UKuroLauncherLibrary.CheckFileSha1(videoManifestSavePath, videoConfig.IndexSha1))
				{
					UKuroLauncherLibrary.DeleteFile(videoManifestSavePath);
					goto IL_0073;
				}
				LauncherLog.Instance.Info("已下载过清单文件", ("manifest", (object)videoManifestSavePath));
				result = true;
				goto end_IL_000e;
				IL_014c:
				result = val.GetResult();
				goto end_IL_000e;
				IL_0073:
				List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
				string videoManifestDownloadPath = videoResUpdate.GetVideoManifestDownloadPath(mixUri, appVersion, tier);
				UrlPrefixDownload urlPrefixDownload = new UrlPrefixDownload();
				RequestFileInfo item = new RequestFileInfo
				{
					HashString = videoConfig.IndexSha1,
					Size = 0L,
					bUseDownloadCache = false,
					Url = videoManifestDownloadPath,
					SavePath = videoManifestSavePath
				};
				val = urlPrefixDownload.RequestFilesWithPrefix(new List<RequestFileInfo> { item }, allPrefixList, 3).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadVideoCfgManifestForConfig_003Ed__70>(ref val, ref this);
					return;
				}
				goto IL_014c;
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
	private struct _003CRequestVideoCfg_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoResUpdate _003C_003E4__this;

		public ETier tier;

		private ETier _003Ckey_003E5__2;

		private Awaiter<RemoteVideoConfigUpdateTime?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResUpdate videoResUpdate = _003C_003E4__this;
			try
			{
				Awaiter<RemoteVideoConfigUpdateTime> val;
				if (num != 0)
				{
					_003Ckey_003E5__2 = videoResUpdate.ResolveTierKey(tier);
					val = videoResUpdate.RequestVideoCfgForPath(BaseConfigController.Instance.GetMixUri() + "/" + videoResUpdate.PathMisc.GetPlatform(), tier).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteVideoConfigUpdateTime>, _003CRequestVideoCfg_003Ed__66>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RemoteVideoConfigUpdateTime result = val.GetResult();
				if (result != null)
				{
					videoResUpdate.TierConfigUpdateInfos[_003Ckey_003E5__2] = result;
				}
				else
				{
					videoResUpdate.TierConfigUpdateInfos.Remove(_003Ckey_003E5__2);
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
	private struct _003CRequestVideoCfgForPath_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RemoteVideoConfigUpdateTime> _003C_003Et__builder;

		public string mixPath;

		public VideoResUpdate _003C_003E4__this;

		public ETier? tier;

		private string _003CvideoConfig_003E5__2;

		private RemoteVideoConfigUpdateTime _003CconfigUpdateInfo_003E5__3;

		private List<string>.Enumerator _003C_003E7__wrap3;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResUpdate videoResUpdate = _003C_003E4__this;
			RemoteVideoConfigUpdateTime result2;
			try
			{
				if (num != 0)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("path", mixPath);
					buffer[1] = ("tier", LauncherDeviceTierLib.TierToLabel(videoResUpdate.ResolveTierKey(tier)));
					instance.Info("get VideoCfg for path", buffer);
					_003CvideoConfig_003E5__2 = mixPath + "/VideoConfig" + videoResUpdate.GetTierSuffix(tier) + ".json";
					_003CconfigUpdateInfo_003E5__3 = null;
					List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
					_003C_003E7__wrap3 = allPrefixList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0275;
					}
					Awaiter<IResponse> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0162;
					IL_0162:
					IResponse result = val.GetResult();
					if (result.Code != 200)
					{
						LauncherLog.Instance.Warn("request VideoCfg failed.", ("code", (object)result.Code));
					}
					else if (result.Result == null || result.Result.Trim().Length == 0)
					{
						LauncherLog.Instance.Warn("VideoCfg content is empty.", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						string text = result.Result.Trim();
						string text2 = "";
						if (UKuroLauncherLibrary.Decrypt(text, ref text2))
						{
							RemoteVideoConfigUpdateTime remoteVideoConfigUpdateTime = LauncherJson.Parse<RemoteVideoConfigUpdateTime>(text2);
							_ = remoteVideoConfigUpdateTime.UpdateTime;
							if (remoteVideoConfigUpdateTime.UpdateTime.GetType() != typeof(int))
							{
								LauncherLog.Instance.Error("time of VideoCfg is invalid.", default(ReadOnlySpan<(string, object)>));
							}
							else if (_003CconfigUpdateInfo_003E5__3 == null || remoteVideoConfigUpdateTime.UpdateTime > _003CconfigUpdateInfo_003E5__3.UpdateTime)
							{
								_003CconfigUpdateInfo_003E5__3 = remoteVideoConfigUpdateTime;
							}
						}
					}
					goto IL_0275;
					IL_0275:
					if (_003C_003E7__wrap3.MoveNext())
					{
						string text3 = _003C_003E7__wrap3.Current + _003CvideoConfig_003E5__2;
						LauncherLog.Instance.Info("VideoCfg url", ("url", (object)text3));
						val = UrlPrefixHttpRequest.httpRequest(text3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestVideoCfgForPath_003Ed__69>(ref val, ref this);
							return;
						}
						goto IL_0162;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap3 = default;
				if (_003CconfigUpdateInfo_003E5__3 == null)
				{
					LauncherLog.Instance.Error("VideoCfg is not exist.", default(ReadOnlySpan<(string, object)>));
					result2 = null;
				}
				else
				{
					result2 = _003CconfigUpdateInfo_003E5__3;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CvideoConfig_003E5__2 = null;
				_003CconfigUpdateInfo_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CvideoConfig_003E5__2 = null;
			_003CconfigUpdateInfo_003E5__3 = null;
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
	private struct _003CRequestVideoCfgManifest_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VideoResUpdate _003C_003E4__this;

		public ETier tier;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResUpdate videoResUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				}
				RemoteVideoConfigUpdateTime valueOrDefault = videoResUpdate.TierConfigUpdateInfos.GetValueOrDefault(videoResUpdate.ResolveTierKey(tier));
				if (valueOrDefault != null)
				{
					val = videoResUpdate.DownloadVideoCfgManifestForConfig(valueOrDefault, BaseConfigController.Instance.GetMixUri(), UKuroLauncherLibrary.GetAppVersion(), tier).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestVideoCfgManifest_003Ed__67>(ref val, ref this);
						return;
					}
					goto IL_00ab;
				}
				result = false;
				goto end_IL_000e;
				IL_00ab:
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
	private struct _003CUpdateVideoSource_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VideoResUpdate _003C_003E4__this;

		private _003C_003Ec__DisplayClass64_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResUpdate videoResUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass64_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.success = true;
					UniTask val = ProcedureUtil.whetherRepeatDoOnFailedAsync(doUpdate, onFailed, videoResUpdate.ViewMgr == null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateVideoSource_003Ed__64>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				result = _003C_003E8__1.success;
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
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass64_0._003C_003CUpdateVideoSource_003Eg__doUpdate_007C0_003Ed))]
			UniTask<IDoResult> doUpdate()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass64_0._003C_003CUpdateVideoSource_003Eg__doUpdate_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass64_0._003C_003CUpdateVideoSource_003Eg__doUpdate_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass64_0._003C_003CUpdateVideoSource_003Eg__onFailed_007C1_003Ed))]
			UniTask<IDoResult> onFailed(object? _result, Func<UniTask<IDoResult>> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass64_0._003C_003CUpdateVideoSource_003Eg__onFailed_007C1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass64_0._003C_003CUpdateVideoSource_003Eg__onFailed_007C1_003Ed>(ref obj);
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

	private const int DOWNLOAD_TRY_COUNT = 3;

	private const string CLEAR_VIDEO_RES_GRAY_BOX = "ClearVideoResGrayBox";

	private readonly Dictionary<ETier, RemoteVideoConfigUpdateTime> TierConfigUpdateInfos = new Dictionary<ETier, RemoteVideoConfigUpdateTime>();

	private readonly Dictionary<ETier, Dictionary<string, VideoResourceInfo>> TierVideos = new Dictionary<ETier, Dictionary<string, VideoResourceInfo>>();

	private readonly Dictionary<ETier, Dictionary<int, string>> TierVideoIdToPackNames = new Dictionary<ETier, Dictionary<int, string>>();

	private readonly Dictionary<string, VideoResourceInfo> PreDownloadVideo = new Dictionary<string, VideoResourceInfo>();

	private readonly Dictionary<EVideoResSizeType, long> VideoResSizeMap = new Dictionary<EVideoResSizeType, long>();

	private readonly Dictionary<EVideoResSizeType, long> VideoResSavedSizeMap = new Dictionary<EVideoResSizeType, long>();

	private readonly Dictionary<EVideoResSizeType, List<string>> VideoResPakMap = new Dictionary<EVideoResSizeType, List<string>>();

	private readonly Dictionary<EVideoResSizeType, bool> VideoResPakMapDownLoadState = new Dictionary<EVideoResSizeType, bool>();

	private readonly Dictionary<EVideoResSizeType, List<string>> AllSpVideoResPakMap = new Dictionary<EVideoResSizeType, List<string>>();

	private AppPathMisc? PathMisc;

	private bool IsSeparateVideoInternal;

	private bool IsNewUser;

	private bool IsAllowCellDownload;

	private Action<byte>? CallbackOnNetworkTypeChange;

	private UKuroNetworkChange? NetworkListenerInternal;

	public bool ManifestInited;

	private HotFixManager? ViewMgr;

	public EVideoResSizeType VideoDownloadState = EVideoResSizeType.StartMinNeed;

	private static VideoResUpdate? _instance;

	protected UKuroNetworkChange NetworkListener
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (NetworkListenerInternal == null)
			{
				NetworkListenerInternal = new UKuroNetworkChange();
			}
			return NetworkListenerInternal;
		}
	}

	public Dictionary<string, VideoResourceInfo> VideoMap => GetVideoMap();

	private Dictionary<string, VideoResourceInfo> Video => GetVideoMap();

	public static VideoResUpdate Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new VideoResUpdate();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private ETier ResolveTierKey(ETier? tier = null)
	{
		if (!RemoteInfo.Instance.IsResourceQualityTierEnabled())
		{
			return ETier.None;
		}
		ETier eTier = tier ?? RemoteInfo.Instance.ActiveTier;
		if (eTier != ETier.None)
		{
			return eTier;
		}
		return LauncherDeviceTierLib.GetHighestSupportTier();
	}

	public Dictionary<string, VideoResourceInfo> GetVideoMap(ETier? tier = null)
	{
		ETier key = ResolveTierKey(tier);
		if (!TierVideos.TryGetValue(key, out Dictionary<string, VideoResourceInfo> value))
		{
			value = new Dictionary<string, VideoResourceInfo>();
			TierVideos[key] = value;
		}
		return value;
	}

	private Dictionary<int, string> GetVideoIdToPackNameMap(ETier? tier = null)
	{
		ETier key = ResolveTierKey(tier);
		if (!TierVideoIdToPackNames.TryGetValue(key, out Dictionary<int, string> value))
		{
			value = new Dictionary<int, string>();
			TierVideoIdToPackNames[key] = value;
		}
		return value;
	}

	public void SetViewMgr(HotFixManager? viewMgr)
	{
		ViewMgr = viewMgr;
	}

	public void ResetNetworkTypeRecord()
	{
		IsAllowCellDownload = false;
		((FMulticastScriptDelegate)NetworkListener.NetworkChangeDelegate).Clear();
		CallbackOnNetworkTypeChange = null;
	}

	public bool GetIsCellNetworkType()
	{
		return NetworkListener.GetNetworkType() == 3;
	}

	public bool GetIsAllowCellDownload()
	{
		return IsAllowCellDownload;
	}

	public void SetCallbackOnNetworkTypeChange(Action<byte> callback)
	{
		((FMulticastScriptDelegate)NetworkListener.NetworkChangeDelegate).Clear();
		CallbackOnNetworkTypeChange = callback;
		NetworkListener.NetworkChangeDelegate.Add(CallbackOnNetworkTypeChange);
	}

	public void SetIsAllowCellDownload(bool isAllowCellDownload)
	{
		IsAllowCellDownload = isAllowCellDownload;
	}

	public bool GetIsSeparateVideo()
	{
		return IsSeparateVideoInternal;
	}

	public bool IsVideoClearGrayBoxHit()
	{
		if (!IsSeparateVideoInternal)
		{
			return false;
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			LauncherLog.Instance.Info("云游戏不开启Mp4分包", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			LauncherLog.Instance.Info("分包开启, 忽略mp4灰度, 直接命中", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		if (UKuroStaticLibrary.IsModuleLoaded("KuroSDK") && BaseConfigController.Instance.GetPublicValue("UseSDK") == "1")
		{
			return BaseConfigController.Instance.CheckGrayBoxHitByDeviceId("ClearVideoResGrayBox", UKuroSDKManager.GetBasicInfo().DeviceId);
		}
		LauncherLog.Instance.Info("VideoResUpdate ClearVideoResGrayBox 灰度检查: SDK未启用，灰度命中", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	public void Init(AppPathMisc appPathMisc, bool isSeparateVideo, bool isNewUser)
	{
		PathMisc = appPathMisc;
		IsSeparateVideoInternal = isSeparateVideo;
		int deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.IsNewUserSelected, 0);
		if (isNewUser)
		{
			if (deviceSaved == 0)
			{
				LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.IsNewUserSelected, 1);
			}
			IsNewUser = isNewUser;
		}
		else if (deviceSaved == 1)
		{
			IsNewUser = true;
		}
		else
		{
			IsNewUser = false;
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("isSeparateVideo", isSeparateVideo);
		buffer[1] = ("IsNewUser", IsNewUser);
		buffer[2] = ("isNewUserSaved", deviceSaved);
		instance.Info("VideoResInit", buffer);
	}

	public void SetVideoResSize(EVideoResSizeType sizeType, long size)
	{
		VideoResSizeMap[sizeType] = size;
	}

	public bool GetIsNewUser()
	{
		return IsNewUser;
	}

	public bool GetIsEnableVideoUpdateEntry()
	{
		if (IsSeparateVideoInternal)
		{
			return GetIsGrayBoxHit();
		}
		return false;
	}

	public bool GetIsGrayBoxHit()
	{
		return false;
	}

	public long GetVideoResSize(EVideoResSizeType sizeType)
	{
		if (VideoResSizeMap.ContainsKey(sizeType))
		{
			return VideoResSizeMap[sizeType];
		}
		return 0L;
	}

	public void SetVideoResSavedSize(EVideoResSizeType sizeType, long size)
	{
		VideoResSavedSizeMap[sizeType] = size;
	}

	public long GetVideoResSavedSize(EVideoResSizeType sizeType)
	{
		if (VideoResSavedSizeMap.ContainsKey(sizeType))
		{
			return VideoResSavedSizeMap[sizeType];
		}
		return 0L;
	}

	public void SetVideoResPak(EVideoResSizeType sizeType, List<string> paks)
	{
		VideoResPakMap[sizeType] = paks;
	}

	public IReadOnlyList<string> GetVideoResPak(EVideoResSizeType sizeType)
	{
		if (VideoResPakMap.TryGetValue(sizeType, out List<string> value))
		{
			return value;
		}
		return Array.Empty<string>();
	}

	public void SetAllSpecialVideoResPak(EVideoResSizeType sizeType, List<string> paks)
	{
		AllSpVideoResPakMap[sizeType] = paks;
	}

	public IReadOnlyList<string> GetAllSpecialVideoResPak(EVideoResSizeType sizeType)
	{
		if (AllSpVideoResPakMap.TryGetValue(sizeType, out List<string> value))
		{
			return value;
		}
		return Array.Empty<string>();
	}

	public bool GetIsResPakDownloading(EVideoResSizeType sizeType)
	{
		if (VideoResPakMap.TryGetValue(sizeType, out List<string> value))
		{
			if (VideoResPakMapDownLoadState.TryGetValue(sizeType, out var value2))
			{
				return value2;
			}
			List<string> list = new List<string>();
			foreach (string item3 in value)
			{
				if (!item3.EndsWith("2"))
				{
					list.Add(item3);
				}
			}
			bool flag = false;
			(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple = AnalyzeRequireFilesByNames(list);
			long item = tuple.Item2;
			long item2 = tuple.Item3;
			if (item != item2 && item2 > 0)
			{
				flag = true;
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ResType", sizeType);
			buffer[1] = ("isDownloading", flag);
			instance.Info("VideoDown Is VideoRes Downloading?", buffer);
			VideoResPakMapDownLoadState[sizeType] = flag;
			return flag;
		}
		return false;
	}

	public void ResetResPakDownloadingState(EVideoResSizeType sizeType)
	{
		if (VideoResPakMapDownLoadState.ContainsKey(sizeType))
		{
			VideoResPakMapDownLoadState.Remove(sizeType);
		}
	}

	public (List<LocalFileInfo>, List<RequireFileInfo>) AnalyzeRequireFiles()
	{
		List<LocalFileInfo> list = new List<LocalFileInfo>();
		List<RequireFileInfo> list2 = new List<RequireFileInfo>();
		foreach (KeyValuePair<string, VideoResourceInfo> item in Video)
		{
			var (collection, collection2, _, _) = AnalyzeSingle(item.Value);
			list.AddRange(collection);
			list2.AddRange(collection2);
		}
		return (list, list2);
	}

	public (List<LocalFileInfo>, List<RequireFileInfo>, List<LocalFileInfo>, List<RequireFileInfo>, List<LocalFileInfo>, List<RequireFileInfo>, long, long) GetRequireFiles()
	{
		List<LocalFileInfo> list = new List<LocalFileInfo>();
		List<RequireFileInfo> list2 = new List<RequireFileInfo>();
		List<LocalFileInfo> list3 = new List<LocalFileInfo>();
		List<RequireFileInfo> list4 = new List<RequireFileInfo>();
		List<LocalFileInfo> list5 = new List<LocalFileInfo>();
		List<RequireFileInfo> list6 = new List<RequireFileInfo>();
		long num = 0L;
		long num2 = 0L;
		foreach (KeyValuePair<string, VideoResourceInfo> item in Video)
		{
			var (collection, collection2, num3, num4) = AnalyzeSingle(item.Value);
			list.AddRange(collection);
			list2.AddRange(collection2);
			num += num3;
			num2 += num4;
			if (item.Key.EndsWith("0"))
			{
				list3.AddRange(collection);
				list4.AddRange(collection2);
			}
			else if (item.Key.EndsWith("1"))
			{
				list5.AddRange(collection);
				list6.AddRange(collection2);
			}
			else if (item.Key.EndsWith("2"))
			{
				list3.AddRange(collection);
				list4.AddRange(collection2);
				list5.AddRange(collection);
				list6.AddRange(collection2);
			}
		}
		return (list, list2, list3, list4, list5, list6, num, num2);
	}

	public void CheckVideoManifestsData()
	{
		if (UKuroLauncherLibrary.NeedHotPatch() && Video.Count == 0)
		{
			ResolveVideoManifests(ResolveTierKey());
		}
	}

	public (List<LocalFileInfo>, List<RequireFileInfo>) GetPreDownloadRequireFiles()
	{
		List<LocalFileInfo> list = new List<LocalFileInfo>();
		List<RequireFileInfo> list2 = new List<RequireFileInfo>();
		foreach (KeyValuePair<string, VideoResourceInfo> item in PreDownloadVideo)
		{
			var (collection, collection2, _, _) = AnalyzeSingle(item.Value);
			list.AddRange(collection);
			list2.AddRange(collection2);
		}
		return (list, list2);
	}

	public (List<LocalFileInfo>, List<RequireFileInfo>, long, long) AnalyzeSingle(VideoResourceInfo singleInfo)
	{
		List<LocalFileInfo> list = new List<LocalFileInfo>();
		List<RequireFileInfo> list2 = new List<RequireFileInfo>();
		long num = 0L;
		long num2 = 0L;
		string text = singleInfo.LocalPath + "/" + singleInfo.PakFileName;
		string remoteRoute = singleInfo.RemoteRoute + "/" + singleInfo.PakFileName;
		DestFileInfo destFileInfo = new DestFileInfo(singleInfo.PakFileName, text, singleInfo.PakSize, remoteRoute, singleInfo.PakHash);
		num += destFileInfo.ExpectSize;
		num2 += destFileInfo.GetLocalSize();
		if (!destFileInfo.IsCompleteFile())
		{
			LauncherLog.Instance.Info("VideoRes new download file", ("res", (object)text));
			list.Add(destFileInfo);
			list2.Add(destFileInfo.GetRequireInfo());
		}
		string text2 = singleInfo.LocalPath + "/" + singleInfo.SigFileName;
		string remoteRoute2 = singleInfo.RemoteRoute + "/" + singleInfo.SigFileName;
		DestFileInfo destFileInfo2 = new DestFileInfo(singleInfo.SigFileName, text2, singleInfo.SigSize, remoteRoute2, singleInfo.SigHash);
		num += destFileInfo2.ExpectSize;
		num2 += destFileInfo2.GetLocalSize();
		if (!destFileInfo2.IsCompleteFile())
		{
			LauncherLog.Instance.Info("VideoRes new download file", ("res", (object)text2));
			list.Add(destFileInfo2);
			list2.Add(destFileInfo2.GetRequireInfo());
		}
		return (list, list2, num, num2);
	}

	public void DeleteSingle(VideoResourceInfo singleInfo)
	{
		UKuroPakMountStatic.UnmountPak(singleInfo.LocalPath + "/" + singleInfo.PakFileName);
		LauncherLog.Instance.Info("delete video res dir", ("dir", (object)singleInfo.LocalPath));
		if (UBlueprintPathsLibrary.DirectoryExists(singleInfo.LocalPath))
		{
			if (UKuroLauncherLibrary.DeleteDirectory(singleInfo.LocalPath))
			{
				LauncherLog.Instance.Info("delete video res dir success", ("dir", (object)singleInfo.LocalPath));
			}
			else
			{
				LauncherLog.Instance.Warn("VideoRes delete file fail", ("dir", (object)singleInfo.LocalPath));
			}
		}
		else
		{
			LauncherLog.Instance.Warn("VideoRes delete file but dir not exist", ("dir", (object)singleInfo.LocalPath));
		}
	}

	public (List<RequireFileInfo>, long, long, List<LocalFileInfo>) AnalyzeRequireFilesByNames(IReadOnlyList<string> videoNames)
	{
		List<LocalFileInfo> list = new List<LocalFileInfo>();
		List<RequireFileInfo> list2 = new List<RequireFileInfo>();
		long num = 0L;
		long num2 = 0L;
		foreach (string videoName in videoNames)
		{
			if (!Video.TryGetValue(videoName, out VideoResourceInfo value))
			{
				LauncherLog.Instance.Warn("VideoRes not find remote video info ", ("res", (object)videoName));
				continue;
			}
			(List<LocalFileInfo>, List<RequireFileInfo>, long, long) tuple = AnalyzeSingle(value);
			List<LocalFileInfo> item = tuple.Item1;
			List<RequireFileInfo> item2 = tuple.Item2;
			long item3 = tuple.Item3;
			long item4 = tuple.Item4;
			num += item3;
			num2 += item4;
			list.AddRange(item);
			list2.AddRange(item2);
		}
		return (list2, num, num2, list);
	}

	public long GetFreeSpace()
	{
		return ResPackageInfo.GetTotalAndFreeSpace(ResPackageInfo.GetResSaveDir()).Item2;
	}

	public bool IsVideoDirExists()
	{
		return UBlueprintPathsLibrary.DirectoryExists(ResPackageInfo.GetResSaveDir() + "Video/" + GetTierSubDir() + "Paks");
	}

	public void DeleteLegacyVideoDir()
	{
		string text = ResPackageInfo.GetResSaveDir() + "Video/Paks";
		LauncherLog.Instance.Info("删除旧视频目录", ("dir", (object)text));
		if (UBlueprintPathsLibrary.DirectoryExists(text) && !UKuroLauncherLibrary.DeleteDirectory(text))
		{
			LauncherLog.Instance.Warn("删除旧视频目录失败", ("dir", (object)text));
		}
	}

	public string DeleteTierVideoDir(ETier tier)
	{
		string text = LauncherDeviceTierLib.TierToLabel(ResolveTierKey(tier));
		string text2 = ResPackageInfo.GetResSaveDir() + "Video/" + ((text != "") ? text.ToLower() : "Paks");
		foreach (VideoResourceInfo value in GetVideoMap(tier).Values)
		{
			UKuroPakMountStatic.UnmountPak(value.LocalPath + "/" + value.PakFileName);
		}
		LauncherLog.Instance.Info("删除档位视频目录", ("dir", (object)text2));
		if (UBlueprintPathsLibrary.DirectoryExists(text2))
		{
			UKuroLauncherLibrary.DeleteDirectory(text2);
		}
		return text2;
	}

	public void MountPaks()
	{
		foreach (KeyValuePair<string, VideoResourceInfo> item in Video)
		{
			string text = item.Value.LocalPath + "/" + item.Value.PakFileName;
			if (UKuroLauncherLibrary.GetFileSize(text) == item.Value.PakSize)
			{
				UKuroPakMountStatic.MountPak(text, 4);
				LauncherLog.Instance.Info("VideoRes mount pak", ("res", (object)item.Value.PakSize));
			}
		}
	}

	public void MountPaksByName(List<string> videoNames)
	{
		foreach (string videoName in videoNames)
		{
			if (!Video.TryGetValue(videoName, out VideoResourceInfo value))
			{
				LauncherLog.Instance.Warn("VideoRes not find remote video info ", ("res", (object)videoName));
				continue;
			}
			string text = value.LocalPath + "/" + value.PakFileName;
			if (UKuroLauncherLibrary.GetFileSize(text) == value.PakSize)
			{
				UKuroPakMountStatic.MountPak(text, 4);
				LauncherLog.Instance.Info("VideoRes mount pak", ("res", (object)value.PakSize));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateVideoSource_003Ed__64))]
	public UniTask<bool> UpdateVideoSource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateVideoSource_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateVideoSource_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<ETier> GetManifestTiers()
	{
		if (!RemoteInfo.Instance.IsResourceQualityTierEnabled())
		{
			int num = 1;
			List<ETier> list = new List<ETier>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<ETier> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = ETier.None;
			return list;
		}
		List<ETier> list2 = new List<ETier>(RemoteInfo.Instance.NewTierConfig.Keys);
		if (list2.Count <= 0)
		{
			int index = 1;
			List<ETier> list3 = new List<ETier>(index);
			CollectionsMarshal.SetCount(list3, index);
			Span<ETier> span = CollectionsMarshal.AsSpan(list3);
			int num = 0;
			span[num] = RemoteInfo.Instance.ActiveTier;
			return list3;
		}
		return list2;
	}

	[AsyncStateMachine(typeof(_003CRequestVideoCfg_003Ed__66))]
	private UniTask RequestVideoCfg(ETier tier)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestVideoCfg_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tier = tier;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestVideoCfg_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestVideoCfgManifest_003Ed__67))]
	private UniTask<bool> RequestVideoCfgManifest(ETier tier)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestVideoCfgManifest_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.tier = tier;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestVideoCfgManifest_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool ResolveVideoManifests(ETier tier)
	{
		Dictionary<string, VideoResourceInfo> videoMap = GetVideoMap(tier);
		bool result = ResolveVideoManifestsFromPath(videoMap, BaseConfigController.Instance.GetMixUri(), BaseConfigController.Instance.GetResUri(), UKuroLauncherLibrary.GetAppVersion(), tier);
		Dictionary<int, string> videoIdToPackNameMap = GetVideoIdToPackNameMap(tier);
		foreach (KeyValuePair<string, VideoResourceInfo> item in videoMap)
		{
			string key = item.Key;
			if (!int.TryParse(key.Split('_')[0], out var result2))
			{
				LauncherLog.Instance.Warn("VideoRes invalid video id", ("res", (object)key));
			}
			else
			{
				videoIdToPackNameMap[result2] = key;
			}
		}
		return result;
	}

	[AsyncStateMachine(typeof(_003CRequestVideoCfgForPath_003Ed__69))]
	public UniTask<RemoteVideoConfigUpdateTime?> RequestVideoCfgForPath(string mixPath, ETier? tier = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestVideoCfgForPath_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RemoteVideoConfigUpdateTime>.Create();
		obj._003C_003E4__this = this;
		obj.mixPath = mixPath;
		obj.tier = tier;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestVideoCfgForPath_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadVideoCfgManifestForConfig_003Ed__70))]
	public UniTask<bool> DownloadVideoCfgManifestForConfig(RemoteVideoConfigUpdateTime videoConfig, string mixUri, string appVersion, ETier? tier = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadVideoCfgManifestForConfig_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.videoConfig = videoConfig;
		obj.mixUri = mixUri;
		obj.appVersion = appVersion;
		obj.tier = tier;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadVideoCfgManifestForConfig_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string GetTierSuffix(ETier? tier = null)
	{
		string text = LauncherDeviceTierLib.TierToLabel(ResolveTierKey(tier));
		if (!(text != ""))
		{
			return "";
		}
		return "_" + text.ToLower();
	}

	private string GetTierSubDir(ETier? tier = null)
	{
		string text = LauncherDeviceTierLib.TierToLabel(ResolveTierKey(tier));
		if (!(text != ""))
		{
			return "";
		}
		return text.ToLower() + "/";
	}

	private string GetVideoManifestSavePath(string appVersion, ETier? tier = null)
	{
		return $"{ResPackageInfo.GetResSaveDir()}Video/{GetTierSubDir(tier)}{appVersion}/VideoManifest.json";
	}

	private string GetVideoManifestDownloadPath(string mixPath, string appVersion, ETier? tier = null)
	{
		return $"{mixPath}/{PathMisc.GetPlatform()}/{appVersion}/Video/VideoManifest{GetTierSuffix(tier)}.json";
	}

	public string GetVideoLocalSavePath(ETier? tier = null)
	{
		return ResPackageInfo.GetResSaveDir() + "Video/" + GetTierSubDir(tier) + "Paks";
	}

	private string GetVideoRemoteRoute(string resUri, string appVersion)
	{
		return $"{resUri}/{PathMisc.GetPlatform()}/{appVersion}/Video";
	}

	public bool ResolveVideoManifestsFromPath(Dictionary<string, VideoResourceInfo> outVideo, string mixUri, string resUri, string appVersion, ETier? tier = null)
	{
		string videoManifestSavePath = GetVideoManifestSavePath(appVersion, tier);
		string text = "";
		if (!UKuroStaticLibrary.LoadFileToString(ref text, videoManifestSavePath))
		{
			return false;
		}
		string text2 = "";
		if (!UKuroLauncherLibrary.Decrypt(text, ref text2))
		{
			return false;
		}
		RemoteVideoConfig remoteVideoConfig = LauncherJson.Parse<RemoteVideoConfig>(text2);
		if (remoteVideoConfig == null)
		{
			LauncherLog.Instance.Error("VideoCfg is not exist.", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		string videoRemoteRoute = GetVideoRemoteRoute(resUri, appVersion);
		string videoLocalSavePath = GetVideoLocalSavePath(tier);
		foreach (KeyValuePair<string, VideoItem> item in remoteVideoConfig.VideoInfos.PakMap)
		{
			string key = item.Key;
			VideoItem value = item.Value;
			if (!(key == "__kr_map__"))
			{
				VideoResourceInfo value2 = new VideoResourceInfo(videoRemoteRoute, videoLocalSavePath + "/" + key, value.PakName, value.PakSize, value.PakHash, value.SigName, value.SigSize, value.SigHash);
				outVideo[key] = value2;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CAnalyzeVideoManifests_003Ed__78))]
	public UniTask<(List<LocalFileInfo>, List<RequireFileInfo>, long)> AnalyzeVideoManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAnalyzeVideoManifests_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(List<LocalFileInfo>, List<RequireFileInfo>, long)>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnalyzeVideoManifests_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public List<string> GetVideoResPakByVideoIds(IReadOnlyList<int> videoIds, ETier? tier = null)
	{
		Dictionary<int, string> videoIdToPackNameMap = GetVideoIdToPackNameMap(tier);
		List<string> list = new List<string>();
		foreach (int videoId in videoIds)
		{
			if (videoIdToPackNameMap.TryGetValue(videoId, out var value) && !list.Contains(value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		VideoResUpdate? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static VideoResUpdate()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
