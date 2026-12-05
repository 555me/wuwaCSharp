using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchProcedure;

public abstract class MobileHotPatchProcedure : BaseHotPatchProcedure
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CDownloadFiles_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDownloadResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass16_0 _003C_003E4__this;

			private Awaiter<IEvaluateResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass16_0 obj = _003C_003E4__this;
				IDownloadResult result2;
				try
				{
					Awaiter<IEvaluateResult> val;
					if (num != 0)
					{
						obj._003C_003E4__this.PrefixDownloader = new UrlPrefixDownload();
						val = obj._003C_003E4__this.PrefixDownloader.StartEvaluatePrefix(obj.requestList, bNewDownloaderProxy: true, obj._003CDownloadFiles_003Eg__EvaluateCb_007C2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IEvaluateResult>, _003C_003CDownloadFiles_003Eb__3_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IEvaluateResult result = val.GetResult();
					obj.bIsCompleteEvaluate = result.Complete;
					obj.startIndex = result.FileIndex;
					obj.evaluateSkipped = result.Skipped;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("completeEvaluate", obj.bIsCompleteEvaluate);
					buffer[1] = ("startIndex", obj.startIndex);
					buffer[2] = ("fileCount", obj.requestList.Count);
					instance.Info("评估结束", buffer);
					if (obj.startIndex >= obj.requestList.Count)
					{
						obj.allDownloadSuccess = true;
						result2 = new IDownloadResult
						{
							Success = true,
							DownloadState = EDownloadState.Success,
							HttpCode = 0
						};
					}
					else
					{
						result2 = new IDownloadResult
						{
							Success = result.Complete,
							DownloadState = result.DownloadState,
							HttpCode = result.HttpCode
						};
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

		public MobileHotPatchProcedure _003C_003E4__this;

		public Dictionary<string, DownloadViewInfo> viewInfoList;

		public long totalDownloadSize;

		public long lastUpdateTime;

		public int speedUpdateInterval;

		public long startDownloadTime;

		public long downloadSpeed;

		public List<RequestFileInfo> requestList;

		public bool bIsCompleteEvaluate;

		public int startIndex;

		public bool evaluateSkipped;

		public bool allDownloadSuccess;

		public TArray<string> prefixList;

		public TArray<FKuroRequestDownloadInfo> rDownloadInfoList;

		public Action<bool> _003C_003E9__10;

		internal void _003CDownloadFiles_003Eb__1(byte networkType)
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			LauncherLog.Instance.Info("监听到切换网络", ("state", (object)(ENetworkType)networkType));
			if (!_003C_003E4__this.IsAllowCellDownload && _003C_003E4__this.LastNetworkType != ENetworkType.Cell && networkType == 3 && !_003C_003E4__this.CanceledByNetworkChange)
			{
				LauncherLog.Instance.Info("因网络切换为蜂窝数据，自动取消了下载，并弹窗提示玩家！", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.CanceledByNetworkChange = true;
				_003C_003E4__this.UserAnsweredDialog = false;
				UKuroBgPrefixDownload? bgDownloader = _003C_003E4__this.BgDownloader;
				if (bgDownloader != null)
				{
					bgDownloader.Cancel();
				}
				_003C_003E4__this.PrefixDownloader?.CancelDownload();
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E4__this.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "HotFixNetworkChange", "HotFixQuit", "HotFixUseNetworkDownload", null), (Action<bool>)((bool ret) =>
				{
					LauncherLog.Instance.Info("用户确认了网络切为蜂窝数据确认框", ("result", (object)ret));
					_003C_003E4__this.UserAnsweredDialog = true;
					_003C_003E4__this.IsAllowCellDownload |= ret;
					_003C_003E4__this.DialogCb?.Invoke(ret);
				})));
			}
		}

		internal void _003CDownloadFiles_003Eb__10(bool ret)
		{
			LauncherLog.Instance.Info("用户确认了网络切为蜂窝数据确认框", ("result", (object)ret));
			_003C_003E4__this.UserAnsweredDialog = true;
			_003C_003E4__this.IsAllowCellDownload |= ret;
			_003C_003E4__this.DialogCb?.Invoke(ret);
		}

		[AsyncStateMachine(typeof(_003C_003CDownloadFiles_003Eb__3_003Ed))]
		internal UniTask<IDownloadResult> _003CDownloadFiles_003Eb__3(bool _)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadFiles_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadFiles_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public MobileHotPatchProcedure _003C_003E4__this;

		public bool success;

		public Func<bool, UniTask<IDownloadResult>> downloadFunc;

		public bool retry;

		public Func<string, UniTask<bool>> showFailedDialog;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDownloadFiles_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MobileHotPatchProcedure _003C_003E4__this;

		public bool bUseBgDownload;

		public ResourceUpdate[] updates;

		private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

		private HotPatchLog _003Clog_end_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0758: Unknown result type (might be due to invalid IL or missing references)
			//IL_075d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0765: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_0477: Unknown result type (might be due to invalid IL or missing references)
			//IL_047b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0480: Unknown result type (might be due to invalid IL or missing references)
			//IL_0495: Unknown result type (might be due to invalid IL or missing references)
			//IL_0497: Unknown result type (might be due to invalid IL or missing references)
			//IL_0647: Unknown result type (might be due to invalid IL or missing references)
			//IL_064e: Expected Obj, but got Unknown
			//IL_071a: Unknown result type (might be due to invalid IL or missing references)
			//IL_071f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0723: Unknown result type (might be due to invalid IL or missing references)
			//IL_0728: Unknown result type (might be due to invalid IL or missing references)
			//IL_073d: Unknown result type (might be due to invalid IL or missing references)
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MobileHotPatchProcedure mobileHotPatchProcedure = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				bool result;
				HotPatchLog data4;
				HotPatchLog data5;
				HotPatchLog data6;
				ResourceUpdate[] array;
				Func<bool, UniTask<IDownloadResult>> downloadFunc;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass16_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_download_file_start"
					};
					_003Clog_end_003E5__2 = new HotPatchLog();
					_003Clog_end_003E5__2.s_step_id = "hotpatch_mobile_procedure_download_file_end";
					HotPatchLogReport.Instance.Report(data);
					if (UKuroLauncherLibrary.GetNetworkConnectionType() == 3 && mobileHotPatchProcedure.UpdateSize.GetValueOrDefault() > 10485760)
					{
						val = mobileHotPatchProcedure.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "HotFixNewPatch", "HotFixCancel", "HotFixUseNetworkDownload", null, LauncherTextLib.SpaceSizeFormat(mobileHotPatchProcedure.UpdateSize.Value)).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadFiles_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_012b;
					}
					goto IL_01ad;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023b;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04cc;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_04cc:
					result = val.GetResult();
					mobileHotPatchProcedure.PrefixDownloader = null;
					if (!result)
					{
						mobileHotPatchProcedure.NetworkListener.NetworkChangeDelegate.Remove(mobileHotPatchProcedure.OnChangeNetworkType);
						result2 = false;
					}
					else
					{
						HotPatchLog data2 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_evaluate_complete"
						};
						HotPatchLogReport.Instance.Report(data2);
						if (!_003C_003E8__1.allDownloadSuccess)
						{
							HotPatchLog data3 = new HotPatchLog
							{
								s_step_id = "hotpatch_mobile_procedure_bg_download"
							};
							HotPatchLogReport.Instance.Report(data3);
							_003C_003E8__1.prefixList = new TArray<string>();
							List<string>.Enumerator enumerator = UrlPrefixSelector.Instance.GetAllPrefixList(!_003C_003E8__1.evaluateSkipped).GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									string current = enumerator.Current;
									_003C_003E8__1.prefixList.Add(current);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							_003C_003E8__1.rDownloadInfoList = new TArray<FKuroRequestDownloadInfo>();
							int num2 = 0;
							List<RequestFileInfo>.Enumerator enumerator2 = _003C_003E8__1.requestList.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									RequestFileInfo current2 = enumerator2.Current;
									num2++;
									if (num2 <= _003C_003E8__1.startIndex)
									{
										mobileHotPatchProcedure.DownSize = mobileHotPatchProcedure.DownSize.GetValueOrDefault() + current2.Size.GetValueOrDefault();
										continue;
									}
									FKuroRequestDownloadInfo val3 = new FKuroRequestDownloadInfo();
									val3.FileName = current2.FileName;
									val3.HashString = current2.HashString;
									val3.SavePath = current2.SavePath;
									val3.Size = current2.Size.GetValueOrDefault();
									val3.Url = current2.Url;
									_003C_003E8__1.rDownloadInfoList.Add(val3);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							mobileHotPatchProcedure.BgDownloader = null;
							mobileHotPatchProcedure.DialogCb = (bool v) =>
							{
								LauncherLog.Instance.Info("原始等待(promise3)被调用！", default(ReadOnlySpan<(string, object)>));
							};
							val = mobileHotPatchProcedure.DownloadRestrictByNetwork(BgDownload, ShowBgDownloadFailedDialog).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadFiles_003Ed__16>(ref val, ref this);
								return;
							}
							break;
						}
						mobileHotPatchProcedure.NetworkListener.NetworkChangeDelegate.Remove(mobileHotPatchProcedure.OnChangeNetworkType);
						HotPatchLogReport.Instance.Report(_003Clog_end_003E5__2);
						result2 = true;
					}
					goto end_IL_000e;
					IL_019f:
					val2.GetResult();
					result2 = false;
					goto end_IL_000e;
					IL_01ad:
					data4 = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_check_use_bgdownload"
					};
					HotPatchLogReport.Instance.Report(data4);
					if (!bUseBgDownload)
					{
						val = ((BaseHotPatchProcedure)mobileHotPatchProcedure).DownloadFiles(bUseBgDownload, updates).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadFiles_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_023b;
					}
					data5 = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_use_bgdownload"
					};
					HotPatchLogReport.Instance.Report(data5);
					mobileHotPatchProcedure.PrefixDownloader = null;
					mobileHotPatchProcedure.CanceledByNetworkChange = false;
					mobileHotPatchProcedure.UserAnsweredDialog = false;
					mobileHotPatchProcedure.LastNetworkType = ENetworkType.None;
					mobileHotPatchProcedure.DialogCb = (bool v) =>
					{
						LauncherLog.Instance.Info("原始等待(promise1)被调用！", default(ReadOnlySpan<(string, object)>));
					};
					mobileHotPatchProcedure.OnChangeNetworkType = (byte networkType) =>
					{
						//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
						//IL_0106: Unknown result type (might be due to invalid IL or missing references)
						LauncherLog.Instance.Info("监听到切换网络", ("state", (object)(ENetworkType)networkType));
						if (!_003C_003E8__1._003C_003E4__this.IsAllowCellDownload && _003C_003E8__1._003C_003E4__this.LastNetworkType != ENetworkType.Cell && networkType == 3 && !_003C_003E8__1._003C_003E4__this.CanceledByNetworkChange)
						{
							LauncherLog.Instance.Info("因网络切换为蜂窝数据，自动取消了下载，并弹窗提示玩家！", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.CanceledByNetworkChange = true;
							_003C_003E8__1._003C_003E4__this.UserAnsweredDialog = false;
							UKuroBgPrefixDownload? bgDownloader = _003C_003E8__1._003C_003E4__this.BgDownloader;
							if (bgDownloader != null)
							{
								bgDownloader.Cancel();
							}
							_003C_003E8__1._003C_003E4__this.PrefixDownloader?.CancelDownload();
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E8__1._003C_003E4__this.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "HotFixNetworkChange", "HotFixQuit", "HotFixUseNetworkDownload", null), (Action<bool>)((bool ret) =>
							{
								LauncherLog.Instance.Info("用户确认了网络切为蜂窝数据确认框", ("result", (object)ret));
								_003C_003E8__1._003C_003E4__this.UserAnsweredDialog = true;
								_003C_003E8__1._003C_003E4__this.IsAllowCellDownload = _003C_003E8__1._003C_003E4__this.IsAllowCellDownload | ret;
								_003C_003E8__1._003C_003E4__this.DialogCb?.Invoke(ret);
							})));
						}
					};
					mobileHotPatchProcedure.NetworkListener.NetworkChangeDelegate.Add(mobileHotPatchProcedure.OnChangeNetworkType);
					data6 = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_evaluate"
					};
					HotPatchLogReport.Instance.Report(data6);
					_003C_003E8__1.viewInfoList = new Dictionary<string, DownloadViewInfo>();
					_003C_003E8__1.requestList = new List<RequestFileInfo>();
					array = updates;
					foreach (ResourceUpdate resourceUpdate in array)
					{
						Dictionary<string, DownloadViewInfo> viewInfoList = resourceUpdate.GetViewInfoList();
						if (viewInfoList == null)
						{
							continue;
						}
						Dictionary<string, DownloadViewInfo>.Enumerator enumerator3 = viewInfoList.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								KeyValuePair<string, DownloadViewInfo> current3 = enumerator3.Current;
								_003C_003E8__1.viewInfoList[current3.Key] = current3.Value;
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
						}
						List<RequestFileInfo> requestList = resourceUpdate.GetRequestList();
						_003C_003E8__1.requestList.AddRange(requestList);
					}
					_003C_003E8__1.startDownloadTime = Environment.TickCount64;
					_003C_003E8__1.lastUpdateTime = 0L;
					_003C_003E8__1.downloadSpeed = 0L;
					_003C_003E8__1.speedUpdateInterval = -1;
					_003C_003E8__1.totalDownloadSize = 0L;
					_003C_003E8__1.bIsCompleteEvaluate = false;
					_003C_003E8__1.allDownloadSuccess = false;
					_003C_003E8__1.startIndex = 0;
					_003C_003E8__1.evaluateSkipped = false;
					downloadFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eb__3_003Ed))] (bool _) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eb__3_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eb__3_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					mobileHotPatchProcedure.DialogCb = (bool v) =>
					{
						LauncherLog.Instance.Info("原始等待(promise2)被调用！", default(ReadOnlySpan<(string, object)>));
					};
					val = mobileHotPatchProcedure.DownloadRestrictByNetwork(downloadFunc, ShowEvaluateFailedDialog).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadFiles_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_04cc;
					IL_012b:
					if (!val.GetResult())
					{
						AppUtil.QuitGame("用户取消下载");
						UniTask val4 = mobileHotPatchProcedure.ViewMgr.WaitFrame();
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadFiles_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_019f;
					}
					goto IL_01ad;
					IL_023b:
					result2 = val.GetResult();
					goto end_IL_000e;
				}
				bool result3 = val.GetResult();
				mobileHotPatchProcedure.NetworkListener.NetworkChangeDelegate.Remove(mobileHotPatchProcedure.OnChangeNetworkType);
				HotPatchLogReport.Instance.Report(_003Clog_end_003E5__2);
				result2 = result3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Clog_end_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Clog_end_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__BgDownload_007C7_003Ed))]
			UniTask<IDownloadResult> BgDownload(bool retry)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__BgDownload_007C7_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
				obj._003C_003E4__this = this;
				obj.retry = retry;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__BgDownload_007C7_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__ShowBgDownloadFailedDialog_007C8_003Ed))]
			UniTask<bool> ShowBgDownloadFailedDialog(string text = "")
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__ShowBgDownloadFailedDialog_007C8_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				obj._003C_003E4__this = this;
				obj.text = text;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__ShowBgDownloadFailedDialog_007C8_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__ShowEvaluateFailedDialog_007C4_003Ed))]
			UniTask<bool> ShowEvaluateFailedDialog(string text = "")
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__ShowEvaluateFailedDialog_007C4_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				obj._003C_003E4__this = this;
				obj.text = text;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass16_0._003C_003CDownloadFiles_003Eg__ShowEvaluateFailedDialog_007C4_003Ed>(ref obj);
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
	private struct _003CDownloadRestrictByNetwork_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MobileHotPatchProcedure _003C_003E4__this;

		public Func<bool, UniTask<IDownloadResult>> downloadFunc;

		public Func<string, UniTask<bool>> showFailedDialog;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass17_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.downloadFunc = downloadFunc;
					_003C_003E8__1.showFailedDialog = showFailedDialog;
					_003C_003E8__1.success = false;
					_003C_003E8__1.retry = false;
					UniTask val = ProcedureUtil.whetherRepeatDoOnFailedAsync(DoDownload, FailedToRetry);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadRestrictByNetwork_003Ed__17>(ref val2, ref this);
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
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass17_0._003C_003CDownloadRestrictByNetwork_003Eg__DoDownload_007C0_003Ed))]
			UniTask<IDoResult> DoDownload()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass17_0._003C_003CDownloadRestrictByNetwork_003Eg__DoDownload_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass17_0._003C_003CDownloadRestrictByNetwork_003Eg__DoDownload_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass17_0._003C_003CDownloadRestrictByNetwork_003Eg__FailedToRetry_007C1_003Ed))]
			UniTask<IDoResult> FailedToRetry(object resultArg, Func<UniTask<IDoResult>> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass17_0._003C_003CDownloadRestrictByNetwork_003Eg__FailedToRetry_007C1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.resultArg = resultArg;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass17_0._003C_003CDownloadRestrictByNetwork_003Eg__FailedToRetry_007C1_003Ed>(ref obj);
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
	private struct _003CUpdateResource_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool bUseBgDownload;

		public MobileHotPatchProcedure _003C_003E4__this;

		public ResourceUpdate[] updates;

		private bool _003Csuccess_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private ResourceUpdate[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private ResourceUpdate _003Citem_003E5__5;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0565: Unknown result type (might be due to invalid IL or missing references)
			//IL_056a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0572: Unknown result type (might be due to invalid IL or missing references)
			//IL_0636: Unknown result type (might be due to invalid IL or missing references)
			//IL_063b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0643: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0530: Unknown result type (might be due to invalid IL or missing references)
			//IL_0535: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_054a: Unknown result type (might be due to invalid IL or missing references)
			//IL_054c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0601: Unknown result type (might be due to invalid IL or missing references)
			//IL_0606: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_061b: Unknown result type (might be due to invalid IL or missing references)
			//IL_061d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MobileHotPatchProcedure mobileHotPatchProcedure = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				HotPatchLog data5;
				HotPatchLog data7;
				HotPatchLog data8;
				HotPatchLog data11;
				bool result;
				switch (num)
				{
				default:
				{
					if (!bUseBgDownload)
					{
						val = ((BaseHotPatchProcedure)mobileHotPatchProcedure).UpdateResource(bUseBgDownload, updates).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00a3;
					}
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_update_res_start"
					};
					HotPatchLogReport.Instance.Report(data);
					mobileHotPatchProcedure.UpdateSize = 0L;
					mobileHotPatchProcedure.DownSize = 0L;
					mobileHotPatchProcedure.NeedSpace = 0L;
					_003Csuccess_003E5__2 = true;
					_003C_003E7__wrap2 = updates;
					_003C_003E7__wrap3 = 0;
					goto IL_042a;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a5;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0252;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f2;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0392;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04db;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0581;
				case 7:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0652;
					}
					IL_0581:
					result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					if (_003Csuccess_003E5__2)
					{
						HotPatchLog data2 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_check_need_restart"
						};
						HotPatchLogReport.Instance.Report(data2);
						_003C_003E7__wrap2 = updates;
						_003C_003E7__wrap3 = 0;
						goto IL_069f;
					}
					result2 = false;
					goto end_IL_000e;
					IL_0392:
					result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					if (_003Csuccess_003E5__2)
					{
						HotPatchLog data3 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_check_resource_complete"
						};
						HotPatchLogReport.Instance.Report(data3);
						mobileHotPatchProcedure.UpdateSize = mobileHotPatchProcedure.UpdateSize.GetValueOrDefault() + _003Citem_003E5__5.GetUpdateSize();
						mobileHotPatchProcedure.NeedSpace = mobileHotPatchProcedure.NeedSpace.GetValueOrDefault() + _003Citem_003E5__5.GetNeedSpace();
						_003Citem_003E5__5 = null;
						goto IL_041c;
					}
					result2 = false;
					goto end_IL_000e;
					IL_00a3:
					result2 = val.GetResult();
					goto end_IL_000e;
					IL_01a5:
					if (!val.GetResult())
					{
						HotPatchLog data4 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_check_version_continue"
						};
						HotPatchLogReport.Instance.Report(data4);
						goto IL_041c;
					}
					data5 = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_download_index"
					};
					HotPatchLogReport.Instance.Report(data5);
					val = mobileHotPatchProcedure.DownloadIndexFile(_003Citem_003E5__5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0252;
					IL_042a:
					if (_003C_003E7__wrap3 < _003C_003E7__wrap2.Length)
					{
						_003Citem_003E5__5 = _003C_003E7__wrap2[_003C_003E7__wrap3];
						HotPatchLog data6 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_check_version"
						};
						HotPatchLogReport.Instance.Report(data6);
						val = mobileHotPatchProcedure.CheckResourceVersion(_003Citem_003E5__5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_01a5;
					}
					_003C_003E7__wrap2 = null;
					if (mobileHotPatchProcedure.UpdateSize.GetValueOrDefault() <= 0)
					{
						break;
					}
					data7 = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_check_space"
					};
					HotPatchLogReport.Instance.Report(data7);
					val = mobileHotPatchProcedure.DoesSavedDirHaveEnoughSpace(mobileHotPatchProcedure.NeedSpace.GetValueOrDefault()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_04db;
					IL_069f:
					if (_003C_003E7__wrap3 < _003C_003E7__wrap2.Length)
					{
						ResourceUpdate resourceUpdate = _003C_003E7__wrap2[_003C_003E7__wrap3];
						if (resourceUpdate.GetUpdateSize() > 0)
						{
							val = mobileHotPatchProcedure.CheckNeedRestartApp(resourceUpdate).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 7);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
								return;
							}
							goto IL_0652;
						}
						goto IL_0691;
					}
					_003C_003E7__wrap2 = null;
					data8 = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_download_complete"
					};
					HotPatchLogReport.Instance.Report(data8);
					break;
					IL_02f2:
					result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					if (_003Csuccess_003E5__2)
					{
						HotPatchLog data9 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_check_resource_file"
						};
						HotPatchLogReport.Instance.Report(data9);
						val = mobileHotPatchProcedure.CheckResourceFiles(_003Citem_003E5__5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0392;
					}
					result2 = false;
					goto end_IL_000e;
					IL_041c:
					_003C_003E7__wrap3++;
					goto IL_042a;
					IL_04db:
					result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					if (_003Csuccess_003E5__2)
					{
						HotPatchLog data10 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_download_file"
						};
						HotPatchLogReport.Instance.Report(data10);
						val = mobileHotPatchProcedure.DownloadFiles(bUseBgDownload, updates).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0581;
					}
					result2 = false;
					goto end_IL_000e;
					IL_0652:
					result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					if (_003Csuccess_003E5__2)
					{
						goto IL_0691;
					}
					data11 = new HotPatchLog
					{
						s_step_id = "hotpatch_mobile_procedure_check_need_restart_false"
					};
					HotPatchLogReport.Instance.Report(data11);
					result2 = false;
					goto end_IL_000e;
					IL_0252:
					result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					if (_003Csuccess_003E5__2)
					{
						HotPatchLog data12 = new HotPatchLog
						{
							s_step_id = "hotpatch_mobile_procedure_resolve_index"
						};
						HotPatchLogReport.Instance.Report(data12);
						val = mobileHotPatchProcedure.ResolveIndexFile(_003Citem_003E5__5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_02f2;
					}
					result2 = false;
					goto end_IL_000e;
					IL_0691:
					_003C_003E7__wrap3++;
					goto IL_069f;
				}
				HotPatchLog data13 = new HotPatchLog
				{
					s_step_id = "hotpatch_mobile_procedure_update_res_end"
				};
				HotPatchLogReport.Instance.Report(data13);
				result2 = _003Csuccess_003E5__2;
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

	protected long? UpdateSize;

	private long? DownSize;

	private long? NeedSpace;

	private bool IsAllowCellDownload;

	private UrlPrefixDownload? PrefixDownloader;

	private UKuroBgPrefixDownload? BgDownloader;

	private UKuroNetworkChange? NetworkListenerInternal;

	private ENetworkType LastNetworkType = ENetworkType.None;

	private bool CanceledByNetworkChange;

	private bool UserAnsweredDialog;

	private Action<bool>? DialogCb;

	private Action<byte>? OnChangeNetworkType;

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

	public MobileHotPatchProcedure(AppPathMisc pathMisc, HotFixManager viewMgr)
		: base(pathMisc, viewMgr)
	{
		IsAllowCellDownload = false;
	}

	[AsyncStateMachine(typeof(_003CUpdateResource_003Ed__15))]
	public override UniTask<bool> UpdateResource(bool bUseBgDownload, params ResourceUpdate[] updates)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResource_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bUseBgDownload = bUseBgDownload;
		obj.updates = updates;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResource_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadFiles_003Ed__16))]
	protected override UniTask<bool> DownloadFiles(bool bUseBgDownload, params ResourceUpdate[] updates)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadFiles_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bUseBgDownload = bUseBgDownload;
		obj.updates = updates;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadFiles_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadRestrictByNetwork_003Ed__17))]
	private UniTask<bool> DownloadRestrictByNetwork(Func<bool, UniTask<IDownloadResult>> downloadFunc, Func<string, UniTask<bool>> showFailedDialog)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadRestrictByNetwork_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.downloadFunc = downloadFunc;
		obj.showFailedDialog = showFailedDialog;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadRestrictByNetwork_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask<(int state, int httpCode)> BackgroundDownload(UKuroBgPrefixDownload bgDownloader, TArray<string> prefixList, TArray<FKuroRequestDownloadInfo> requestInfos, Action<int, long> cb, bool retry = false)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource<(int, int)> tcs = new UniTaskCompletionSource<(int, int)>();
		((FMulticastScriptDelegate)bgDownloader.ProgressDelegateNew).Clear();
		((FMulticastScriptDelegate)bgDownloader.AllCompleteDelegate).Clear();
		bgDownloader.ProgressDelegateNew.Add(cb);
		bgDownloader.AllCompleteDelegate.Add((Action<int, int>)((int state, int httpCode) =>
		{
			tcs.TrySetResult((state, httpCode));
		}));
		if (!retry)
		{
			LauncherLog.Instance.Info("----->> ts start bg download.", default(ReadOnlySpan<(string, object)>));
			bgDownloader.Start(".download", ref prefixList, ref requestInfos, 3, 3f, BaseConfigController.Instance.IsUseNewHttpApi(), IsAllowCellDownload);
		}
		else
		{
			LauncherLog.Instance.Info("----->> ts continue bg download.", default(ReadOnlySpan<(string, object)>));
			bgDownloader.Continue(IsAllowCellDownload);
		}
		return tcs.Task;
	}
}
