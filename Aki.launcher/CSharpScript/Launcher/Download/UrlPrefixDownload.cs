using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Download;

public class UrlPrefixDownload
{
	private class EvaluatePrefixListPayload
	{
		public bool IsComplete;

		public int Point;

		public long DownloadSize;

		public int Speed;
	}

	private class EvaluatePrefixListPayload2
	{
		public bool IsComplete;

		public float RemainTime;

		public long DownloadSize;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDownloadFile_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IPrefixDownloadResult> _003C_003Et__builder;

		public UrlPrefixDownload _003C_003E4__this;

		public RequestFileInfo info;

		public float time;

		public string urlAddress;

		public int urlIndex;

		public bool bLimitTime;

		private Awaiter<IPrefixDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			IPrefixDownloadResult result;
			try
			{
				UrlPrefixDownload urlPrefixDownload2;
				RequestFileInfo info;
				float time;
				string urlAddress;
				int urlIndex;
				bool bLimitTime;
				UniTaskCompletionSource<IPrefixDownloadResult> tcs;
				DateTime beginTime;
				Awaiter<IPrefixDownloadResult> val;
				if (num != 0)
				{
					urlPrefixDownload2 = _003C_003E4__this;
					info = this.info;
					time = this.time;
					urlAddress = this.urlAddress;
					urlIndex = this.urlIndex;
					bLimitTime = this.bLimitTime;
					tcs = new UniTaskCompletionSource<IPrefixDownloadResult>();
					beginTime = DateTime.UtcNow;
					string text = info.SavePath.Substring(0, info.SavePath.LastIndexOf('/'));
					bool flag = UBlueprintPathsLibrary.DirectoryExists(text);
					if (!flag)
					{
						UKuroLauncherLibrary.MakeDirectory(text);
					}
					if (flag && (!info.Size.HasValue || info.Size == 0) && UBlueprintPathsLibrary.FileExists(info.SavePath + ".download"))
					{
						LauncherLog.Instance.Info("未知文件大小的，删除之前下载的临时文件", default(ReadOnlySpan<(string, object)>));
						UKuroLauncherLibrary.DeleteFile(info.SavePath + ".download");
					}
					HotPatchLog hotPatchLog = new HotPatchLog
					{
						s_url_prefix = urlAddress,
						s_step_id = "start_download_file",
						s_file_name = info.FileName
					};
					ENetworkType networkConnectionType = (ENetworkType)UKuroLauncherLibrary.GetNetworkConnectionType();
					Dictionary<string, string> value = new Dictionary<string, string> { 
					{
						"network",
						networkConnectionType.ToString()
					} };
					hotPatchLog.s_step_result = LauncherJson.Stringify(value);
					HotPatchLogReport.Instance.Report(hotPatchLog);
					string item = urlAddress + info.Url;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("url", item);
					buffer[1] = ("savePath", info.SavePath);
					instance.Info("开始下载", buffer);
					urlPrefixDownload.Proxy.SetProgressCallback(DelegateUtils.ToManualReleaseDelegate<FKuroDownloadProgress>((Delegate)new Action<long, long, long>(ProgressCbLocal)));
					urlPrefixDownload.Proxy.SetCompleteCallback(DelegateUtils.ToManualReleaseDelegate<FKuroDownloadComplete>((Delegate)new Action<byte, int>(CompleteCbLocal)));
					urlPrefixDownload.Proxy.Start(urlAddress + info.Url, info.SavePath, ".download", info.Size.GetValueOrDefault(), time, false, info.bUseDownloadCache, info.HashString, 3f, BaseConfigController.Instance.IsUseNewHttpTimer());
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPrefixDownloadResult>, _003CDownloadFile_003Ed__19>(ref val, ref this);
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
				void CompleteCbLocal(byte state, int httpState)
				{
					urlPrefixDownload2.IsComplete = true;
					DateTime utcNow = DateTime.UtcNow;
					bool flag2 = state == 7;
					if ((info.Size.HasValue && info.Size > 0) & flag2)
					{
						ProgressCbLocal(0L, 0L, info.Size.Value);
					}
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<long, long, long>(ProgressCbLocal));
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<byte, int>(CompleteCbLocal));
					urlPrefixDownload2.Proxy.UnbindCallback();
					bool flag3 = time >= 0f;
					float num2 = ((urlPrefixDownload2.Proxy.GetTotalDownloadTime() > 0f) ? urlPrefixDownload2.Proxy.GetTotalDownloadTime() : 0f);
					float remainedTime = (flag3 ? (time - num2) : (-1f));
					long downloadedSize = urlPrefixDownload2.Proxy.GetReceivedSize();
					long savedSize = urlPrefixDownload2.Proxy.GetSavedSize();
					if (state == 1 || state == 4 || state == 5)
					{
						remainedTime = time;
						downloadedSize = 0L;
					}
					if (!info.Size.HasValue || info.Size < 0)
					{
						info.Size = urlPrefixDownload2.Proxy.GetContentLength();
					}
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
					buffer2[0] = ("fileName", info.FileName);
					buffer2[1] = ("requireFileSize", info.Size);
					buffer2[2] = ("savedSize", urlPrefixDownload2.Proxy.GetSavedSize());
					buffer2[3] = ("downloadState", state);
					buffer2[4] = ("downloadStateString", ((EDownloadState)state).ToEnumString());
					buffer2[5] = ("httpState", httpState);
					instance2.Info("下载任务结束！不一定完成下载，有可能取消了", buffer2);
					long receivedSize = urlPrefixDownload2.Proxy.GetReceivedSize();
					float num3 = receivedSize / 1024;
					float num4 = (float)(utcNow - beginTime).TotalSeconds;
					HotPatchLog hotPatchLog2 = new HotPatchLog
					{
						s_url_prefix = urlAddress,
						s_file_name = info.FileName,
						s_step_id = "end_download_file",
						i_download_state = state.ToString()
					};
					ENetworkType networkConnectionType2 = (ENetworkType)UKuroLauncherLibrary.GetNetworkConnectionType();
					Dictionary<string, object> value2 = new Dictionary<string, object>
					{
						{ "urlPriority", urlIndex },
						{ "isEvalute", bLimitTime },
						{ "httpCode", httpState },
						{
							"network",
							networkConnectionType2.ToString()
						},
						{ "end", "down end." }
					};
					hotPatchLog2.s_step_result = LauncherJson.Stringify(value2);
					hotPatchLog2.s_download_speed = $"{num3 / ((num4 > 0f) ? num4 : 1f):F3}KB/s";
					HotPatchLogReport.Instance.Report(hotPatchLog2);
					HotPatchLog hotPatchLog3 = new HotPatchLog
					{
						s_step_id = "hp_download_info",
						i_download_size = ((receivedSize > 0) ? ((int)num3) : 0),
						f_download_spend = num4,
						s_url_prefix = urlAddress,
						s_file_name = info.FileName
					};
					Dictionary<string, object> value3 = new Dictionary<string, object>
					{
						{ "urlPriority", urlIndex },
						{ "isBgDownload", false },
						{ "isEvalute", bLimitTime },
						{ "httpCode", httpState },
						{
							"network",
							networkConnectionType2.ToString()
						}
					};
					hotPatchLog3.s_step_result = LauncherJson.Stringify(value3);
					HotPatchLogReport.Instance.Report(hotPatchLog3);
					tcs.TrySetResult(new IPrefixDownloadResult
					{
						Complete = flag2,
						SpendTime = num2,
						RemainedTime = remainedTime,
						DownloadedSize = downloadedSize,
						CurrentFileSavedSize = savedSize,
						DownloadState = (EDownloadState)state,
						HttpCode = httpState
					});
				}
				void ProgressCbLocal(long thisTimeReceive, long receiveSize, long savedSize)
				{
					if (urlPrefixDownload2.ProgressCb != null)
					{
						string showName = (KuroApplication.IsBuildShipping() ? info.HashString : info.FileName);
						urlPrefixDownload2.ProgressCb(info.FileName, showName, thisTimeReceive, receiveSize, savedSize);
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
	private struct _003CEvaluatePrefixList_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IEvaluateResult> _003C_003Et__builder;

		public List<UrlPrefixInfo> prefixInfoList;

		public int urlIndex;

		public List<RequestFileInfo> fileInfos;

		public int fileIndex;

		public UrlPrefixDownload _003C_003E4__this;

		private int _003CrealUrlIndex_003E5__2;

		private int _003CprefixNum_003E5__3;

		private UrlPrefixInfo _003CurlPrefix_003E5__4;

		private HotPatchLog _003Clog_003E5__5;

		private Awaiter<IPrefixDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			IEvaluateResult result;
			try
			{
				Awaiter<IPrefixDownloadResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0300;
				}
				int num2;
				long num3;
				if (prefixInfoList.Count > 1)
				{
					_003CrealUrlIndex_003E5__2 = ((urlIndex >= 0) ? urlIndex : 0);
					num2 = ((fileIndex >= 0) ? fileIndex : 0);
					num3 = 0L;
					_003CprefixNum_003E5__3 = prefixInfoList.Count;
					goto IL_0710;
				}
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("prefixCount", prefixInfoList.Count);
				buffer[1] = ("prefixIndex", urlIndex);
				buffer[2] = ("fileCount", fileInfos.Count);
				buffer[3] = ("fileIndex", fileIndex);
				instance.Info("只有一个前缀不用评估，直接使用这个唯一的前缀", buffer);
				result = new IEvaluateResult
				{
					Complete = true,
					FileIndex = fileIndex,
					CurrentFileSavedSize = 0L,
					DownloadState = EDownloadState.Success,
					HttpCode = 0
				};
				goto end_IL_000e;
				IL_06fe:
				_003CrealUrlIndex_003E5__2++;
				goto IL_0710;
				IL_0710:
				if (_003CrealUrlIndex_003E5__2 < _003CprefixNum_003E5__3)
				{
					_003CurlPrefix_003E5__4 = prefixInfoList[_003CrealUrlIndex_003E5__2];
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
					buffer2[0] = ("prefixCount", prefixInfoList.Count);
					buffer2[1] = ("prefixIndex", _003CrealUrlIndex_003E5__2);
					buffer2[2] = ("prefix", _003CurlPrefix_003E5__4.Address);
					buffer2[3] = ("fileCount", fileInfos.Count);
					buffer2[4] = ("fileIndex", num2);
					instance2.Info("开始评估前缀列表", buffer2);
					if (!_003CurlPrefix_003E5__4.IsEvaluated)
					{
						_003Clog_003E5__5 = new HotPatchLog();
						_003Clog_003E5__5.s_url_prefix = _003CurlPrefix_003E5__4.Address;
						_003Clog_003E5__5.s_step_id = "evaluate_prefix";
						val = urlPrefixDownload.UsePrefixToDownloadFiles(_003CurlPrefix_003E5__4.Address, _003CrealUrlIndex_003E5__2, fileInfos, num2, 1, _003CurlPrefix_003E5__4.RemainDownloadTime, bLimitTime: true, _003CurlPrefix_003E5__4.DownloadedSize).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPrefixDownloadResult>, _003CEvaluatePrefixList_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0300;
					}
					goto IL_06fe;
				}
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("prefixCount", prefixInfoList.Count);
				buffer3[1] = ("prefixIndex", _003CrealUrlIndex_003E5__2);
				buffer3[2] = ("fileCount", fileInfos.Count);
				buffer3[3] = ("fileIndex", num2);
				instance3.Info("评估前缀列表，使用的下标已超出前缀数组长度，评估完成", buffer3);
				result = new IEvaluateResult
				{
					Complete = true,
					FileIndex = num2,
					CurrentFileSavedSize = ((num2 < fileInfos.Count) ? num3 : 0),
					DownloadState = EDownloadState.Success,
					HttpCode = 0
				};
				goto end_IL_000e;
				IL_0300:
				IPrefixDownloadResult result2 = val.GetResult();
				num2 = result2.FileIndex.GetValueOrDefault();
				num3 = result2.CurrentFileSavedSize;
				if (result2.RemainedTime <= 0f || (result2.FileIndex.GetValueOrDefault() < fileInfos.Count && !urlPrefixDownload.DownloadCanceled))
				{
					_003CurlPrefix_003E5__4.DownloadedSize = result2.DownloadedSize;
					float num4 = ((result2.SpendTime <= 0f) ? 0f : ((float)(result2.DownloadedSize / 1024) / result2.SpendTime));
					_003CurlPrefix_003E5__4.Speed = (int)num4;
					_003CurlPrefix_003E5__4.EvalPoint = (int)UrlPrefixSelector.Instance.CalculateUrlPoint(_003CurlPrefix_003E5__4.Price, num4);
					_003CurlPrefix_003E5__4.IsEvaluated = true;
					LauncherLog instance4 = LauncherLog.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
					buffer4[0] = ("prefix", _003CurlPrefix_003E5__4.Address);
					buffer4[1] = ("point", _003CurlPrefix_003E5__4.EvalPoint);
					buffer4[2] = ("fileCount", fileInfos.Count);
					buffer4[3] = ("fileIndex", result2.FileIndex);
					buffer4[4] = ("downSize", result2.DownloadedSize);
					buffer4[5] = ("spendTime", result2.SpendTime);
					instance4.Info("评估前缀列表，当前前缀评估已完成，换下一前缀评估", buffer4);
					EvaluatePrefixListPayload value = new EvaluatePrefixListPayload
					{
						IsComplete = true,
						Point = _003CurlPrefix_003E5__4.EvalPoint,
						DownloadSize = _003CurlPrefix_003E5__4.DownloadedSize,
						Speed = _003CurlPrefix_003E5__4.Speed
					};
					_003Clog_003E5__5.s_step_result = LauncherJson.Stringify(value);
					HotPatchLogReport.Instance.Report(_003Clog_003E5__5);
					goto IL_06fe;
				}
				_003CurlPrefix_003E5__4.DownloadedSize = result2.DownloadedSize;
				_003CurlPrefix_003E5__4.RemainDownloadTime = result2.RemainedTime;
				LauncherLog instance5 = LauncherLog.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer5 = default;
				buffer5[0] = ("prefixCount", prefixInfoList.Count);
				buffer5[1] = ("prefixIndex", _003CrealUrlIndex_003E5__2);
				buffer5[2] = ("prefix", _003CurlPrefix_003E5__4.Address);
				buffer5[3] = ("remainTime", result2.RemainedTime);
				buffer5[4] = ("downloadSize", result2.DownloadedSize);
				buffer5[5] = ("fileCount", fileInfos.Count);
				buffer5[6] = ("fileIndex", result2.FileIndex);
				instance5.Info("评估前缀列表，当前前缀评估未完成", buffer5);
				EvaluatePrefixListPayload2 value2 = new EvaluatePrefixListPayload2
				{
					IsComplete = false,
					RemainTime = _003CurlPrefix_003E5__4.RemainDownloadTime,
					DownloadSize = _003CurlPrefix_003E5__4.DownloadedSize
				};
				_003Clog_003E5__5.s_step_result = LauncherJson.Stringify(value2);
				HotPatchLogReport.Instance.Report(_003Clog_003E5__5);
				result = new IEvaluateResult
				{
					Complete = false,
					FileIndex = num2,
					CurrentFileSavedSize = num3,
					DownloadState = result2.DownloadState,
					HttpCode = result2.HttpCode
				};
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
	private struct _003CRequestFiles_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IDownloadResult> _003C_003Et__builder;

		public List<RequestFileInfo> infos;

		public UrlPrefixDownload _003C_003E4__this;

		public bool bRestUrl;

		public TProgressType progress;

		public bool bNeedEvaluate;

		public int tryCount;

		private Awaiter<IEvaluateResult> _003C_003Eu__1;

		private Awaiter<IDownloadResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			IDownloadResult result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0070;
				}
				if (infos.Count > 0)
				{
					urlPrefixDownload.DownloadCanceled = false;
					if (bRestUrl)
					{
						UrlPrefixSelector.Instance.Init();
						UrlPrefixSelector.Instance.Reset();
					}
					urlPrefixDownload.ProgressCb = progress;
					goto IL_0070;
				}
				result = new IDownloadResult
				{
					Success = true,
					DownloadState = EDownloadState.Success,
					HttpCode = 0
				};
				goto end_IL_000e;
				IL_0070:
				try
				{
					Awaiter<IDownloadResult> val;
					int num2;
					bool flag;
					Awaiter<IEvaluateResult> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02a3;
						}
						num2 = 0;
						flag = false;
						if (!bNeedEvaluate)
						{
							goto IL_0172;
						}
						val2 = urlPrefixDownload.StartEvaluatePrefix(infos).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IEvaluateResult>, _003CRequestFiles_003Ed__11>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IEvaluateResult result2 = val2.GetResult();
					if (result2.Complete)
					{
						num2 = result2.FileIndex;
						flag = result2.Skipped;
						goto IL_0172;
					}
					result = ((result2.FileIndex >= infos.Count) ? new IDownloadResult
					{
						Success = true,
						DownloadState = EDownloadState.Success,
						HttpCode = 0
					} : new IDownloadResult
					{
						Success = false,
						DownloadState = result2.DownloadState,
						HttpCode = result2.HttpCode
					});
					goto end_IL_0070;
					IL_0172:
					List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList(bNeedEvaluate && !flag);
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("fileCount", infos.Count);
					buffer[1] = ("fileIndex", num2);
					buffer[2] = ("prefixCount", allPrefixList.Count);
					buffer[3] = ("tryCount", tryCount);
					instance.Info("已完成评估，开始进入正式下载文件列表", buffer);
					val = urlPrefixDownload.UsePrefixListToDownloadFiles(allPrefixList, infos, tryCount, 0, num2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003CRequestFiles_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_02a3;
					IL_02a3:
					IDownloadResult result3 = val.GetResult();
					LauncherLog.Instance.Info("下载文件列表结束", ("success", (object)result3.Success));
					result = result3;
					end_IL_0070:;
				}
				catch (Exception ex)
				{
					if (ex != null)
					{
						Exception ex2 = ex;
						LauncherLog.Instance.ErrorWithStack("请求的文件列表异常", ex2, ("error", (object)ex2.Message));
					}
					else
					{
						LauncherLog.Instance.Error("请求的文件列表异常", ("error", (object)ex));
					}
					result = new IDownloadResult
					{
						Success = false,
						DownloadState = EDownloadState.None,
						HttpCode = 0
					};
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
	private struct _003CRequestFilesWithPrefix_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<RequestFileInfo> infos;

		public UrlPrefixDownload _003C_003E4__this;

		public TProgressType progress;

		public List<string> prefixList;

		public int tryCount;

		private Awaiter<IDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0045;
				}
				if (infos.Count > 0)
				{
					urlPrefixDownload.DownloadCanceled = false;
					urlPrefixDownload.Proxy = new UDownloaderProxy();
					urlPrefixDownload.ProgressCb = progress;
					goto IL_0045;
				}
				result = true;
				goto end_IL_000e;
				IL_0045:
				try
				{
					Awaiter<IDownloadResult> val;
					if (num != 0)
					{
						int num2 = 0;
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("fileCount", infos.Count);
						buffer[1] = ("fileIndex", num2);
						buffer[2] = ("prefixCount", prefixList.Count);
						buffer[3] = ("tryCount", tryCount);
						instance.Info("开始下载文件列表", buffer);
						val = urlPrefixDownload.UsePrefixListToDownloadFiles(prefixList, infos, tryCount, 0, num2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003CRequestFilesWithPrefix_003Ed__12>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IDownloadResult result2 = val.GetResult();
					LauncherLog.Instance.Info("下载文件列表结束", ("success", (object)result2.Success));
					result = result2.Success;
				}
				catch (Exception ex)
				{
					if (ex != null)
					{
						Exception ex2 = ex;
						LauncherLog.Instance.ErrorWithStack("请求的文件列表异常", ex2, ("error", (object)ex2.Message));
					}
					else
					{
						LauncherLog.Instance.Error("请求的文件列表异常", ("error", (object)ex));
					}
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
	private struct _003CStartEvaluatePrefix_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IEvaluateResult> _003C_003Et__builder;

		public List<RequestFileInfo> infos;

		public UrlPrefixDownload _003C_003E4__this;

		public bool bNewDownloaderProxy;

		public TProgressType progress;

		private List<UrlPrefixInfo> _003CprefixList_003E5__2;

		private HotPatchLogResult _003Clog_ret_003E5__3;

		private List<Dictionary<string, object>> _003Clog_info_003E5__4;

		private Awaiter<IEvaluateResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			IEvaluateResult result;
			try
			{
				Awaiter<IEvaluateResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0419;
				}
				if (infos.Count <= 0)
				{
					result = new IEvaluateResult
					{
						Complete = false,
						FileIndex = 0,
						CurrentFileSavedSize = 0L,
						DownloadState = EDownloadState.None,
						HttpCode = 0,
						Skipped = false
					};
				}
				else
				{
					urlPrefixDownload.DownloadCanceled = false;
					if (bNewDownloaderProxy)
					{
						urlPrefixDownload.ProgressCb = progress;
					}
					if (infos.Count > 1)
					{
						infos.Sort((RequestFileInfo a, RequestFileInfo b) =>
						{
							long valueOrDefault2 = a.Size.GetValueOrDefault();
							long valueOrDefault3 = b.Size.GetValueOrDefault();
							if (valueOrDefault2 < valueOrDefault3)
							{
								return 1;
							}
							return (valueOrDefault2 > valueOrDefault3) ? (-1) : 0;
						});
					}
					float skipEvalSizeMb = UrlPrefixSelector.Instance.GetSkipEvalSizeMb();
					long? size = infos[0].Size;
					if (!(skipEvalSizeMb > 0f) || !size.HasValue || size.Value >= (long)Math.Round(skipEvalSizeMb * 1024f) * 1024)
					{
						_003CprefixList_003E5__2 = UrlPrefixSelector.Instance.GetPrimaryPrefixList();
						HotPatchLog hotPatchLog = new HotPatchLog
						{
							s_step_id = "start_prefixes_evaluate"
						};
						_003Clog_ret_003E5__3 = new HotPatchLogResult
						{
							success = true
						};
						_003Clog_info_003E5__4 = new List<Dictionary<string, object>>();
						for (int num2 = 0; num2 < _003CprefixList_003E5__2.Count; num2++)
						{
							UrlPrefixInfo urlPrefixInfo = _003CprefixList_003E5__2[num2];
							Dictionary<string, object> item = new Dictionary<string, object>
							{
								{ "Address", urlPrefixInfo.Address },
								{ "IsEvaluated", urlPrefixInfo.IsEvaluated },
								{ "EvalPoint", urlPrefixInfo.EvalPoint },
								{ "RemainTime", urlPrefixInfo.RemainDownloadTime },
								{ "DownloadSize", urlPrefixInfo.DownloadedSize },
								{ "kSpeed", urlPrefixInfo.Speed }
							};
							_003Clog_info_003E5__4.Add(item);
						}
						_003Clog_ret_003E5__3.info = _003Clog_info_003E5__4;
						hotPatchLog.s_step_result = LauncherJson.Stringify(_003Clog_ret_003E5__3);
						HotPatchLogReport.Instance.Report(hotPatchLog);
						val = urlPrefixDownload.EvaluatePrefixList(_003CprefixList_003E5__2, infos).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IEvaluateResult>, _003CStartEvaluatePrefix_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0419;
					}
					ENetworkType networkConnectionType = (ENetworkType)UKuroLauncherLibrary.GetNetworkConnectionType();
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("network", networkConnectionType.ToString());
					buffer[1] = ("skipSizeMb", skipEvalSizeMb);
					buffer[2] = ("maxFileSize", size.Value);
					buffer[3] = ("fileCount", infos.Count);
					instance.Info("最大文件小于阈值，跳过前缀测速评估", buffer);
					HotPatchLog hotPatchLog2 = new HotPatchLog
					{
						s_step_id = "skip_prefixes_evaluate"
					};
					Dictionary<string, object> value = new Dictionary<string, object>
					{
						{
							"Network",
							networkConnectionType.ToString()
						},
						{ "SkipSizeMb", skipEvalSizeMb },
						{ "MaxFileSize", size.Value },
						{ "FileCount", infos.Count }
					};
					hotPatchLog2.s_step_result = LauncherJson.Stringify(value);
					HotPatchLogReport.Instance.Report(hotPatchLog2);
					result = new IEvaluateResult
					{
						Complete = true,
						FileIndex = 0,
						CurrentFileSavedSize = 0L,
						DownloadState = EDownloadState.Success,
						HttpCode = 0,
						Skipped = true
					};
				}
				goto end_IL_000e;
				IL_0419:
				IEvaluateResult result2 = val.GetResult();
				HotPatchLog hotPatchLog3 = new HotPatchLog
				{
					s_step_id = "end_prefixes_evaluate"
				};
				_003Clog_info_003E5__4.Clear();
				for (int num3 = 0; num3 < _003CprefixList_003E5__2.Count; num3++)
				{
					UrlPrefixInfo urlPrefixInfo2 = _003CprefixList_003E5__2[num3];
					Dictionary<string, object> item2 = new Dictionary<string, object>
					{
						{ "Address", urlPrefixInfo2.Address },
						{ "IsEvaluated", urlPrefixInfo2.IsEvaluated },
						{ "EvalPoint", urlPrefixInfo2.EvalPoint },
						{ "RemainTime", urlPrefixInfo2.RemainDownloadTime },
						{ "DownloadSize", urlPrefixInfo2.DownloadedSize },
						{ "kSpeed", urlPrefixInfo2.Speed },
						{ "price", urlPrefixInfo2.Price }
					};
					_003Clog_info_003E5__4.Add(item2);
				}
				if (!result2.Complete)
				{
					if (result2.FileIndex < infos.Count)
					{
						_003Clog_ret_003E5__3.success = false;
						_003Clog_ret_003E5__3.info = new Dictionary<string, object>
						{
							{ "msg", "evaluate not complete, download neither" },
							{ "info", _003Clog_info_003E5__4 }
						};
						hotPatchLog3.s_step_result = LauncherJson.Stringify(_003Clog_ret_003E5__3);
						HotPatchLogReport.Instance.Report(hotPatchLog3);
						LauncherLog.Instance.Info("文件未下载完，评估也未完成", default(ReadOnlySpan<(string, object)>));
						result = new IEvaluateResult
						{
							Complete = false,
							FileIndex = result2.FileIndex,
							CurrentFileSavedSize = result2.CurrentFileSavedSize,
							DownloadState = result2.DownloadState,
							HttpCode = result2.HttpCode,
							Skipped = false
						};
					}
					else
					{
						_003Clog_ret_003E5__3.success = false;
						_003Clog_ret_003E5__3.info = new Dictionary<string, object>
						{
							{ "msg", "evaluate not complete, but download complete" },
							{ "info", _003Clog_info_003E5__4 }
						};
						hotPatchLog3.s_step_result = LauncherJson.Stringify(_003Clog_ret_003E5__3);
						HotPatchLogReport.Instance.Report(hotPatchLog3);
						LauncherLog.Instance.Info("完成所有文件下载，但是未能完成评估", default(ReadOnlySpan<(string, object)>));
						result = new IEvaluateResult
						{
							Complete = false,
							FileIndex = result2.FileIndex,
							CurrentFileSavedSize = result2.CurrentFileSavedSize,
							DownloadState = result2.DownloadState,
							HttpCode = result2.HttpCode,
							Skipped = false
						};
					}
				}
				else
				{
					long num4 = 0L;
					if (result2.FileIndex < infos.Count)
					{
						long valueOrDefault = infos[result2.FileIndex].Size.GetValueOrDefault();
						num4 += Math.Max(valueOrDefault - result2.CurrentFileSavedSize, 0L);
					}
					for (int num5 = result2.FileIndex + 1; num5 < infos.Count; num5++)
					{
						num4 += infos[num5].Size.GetValueOrDefault();
					}
					UrlPrefixSelector.Instance.Evaluated(num4 / 1024, infos.Count - result2.FileIndex);
					_003Clog_info_003E5__4.Clear();
					for (int num6 = 0; num6 < _003CprefixList_003E5__2.Count; num6++)
					{
						UrlPrefixInfo urlPrefixInfo3 = _003CprefixList_003E5__2[num6];
						Dictionary<string, object> dictionary = new Dictionary<string, object>
						{
							{ "Address", urlPrefixInfo3.Address },
							{ "IsEvaluated", urlPrefixInfo3.IsEvaluated },
							{ "EvalPoint", urlPrefixInfo3.EvalPoint },
							{ "RemainTime", urlPrefixInfo3.RemainDownloadTime },
							{ "DownloadSize", urlPrefixInfo3.DownloadedSize },
							{ "kSpeed", urlPrefixInfo3.Speed },
							{ "price", urlPrefixInfo3.Price }
						};
						double? lastRawValue = UrlPrefixSelector.Instance.GetLastRawValue(urlPrefixInfo3.Address);
						if (lastRawValue.HasValue)
						{
							dictionary["Raw"] = lastRawValue.Value;
						}
						_003Clog_info_003E5__4.Add(dictionary);
					}
					_003Clog_ret_003E5__3.success = true;
					_003Clog_ret_003E5__3.info = new Dictionary<string, object>
					{
						{ "msg", "evaluate complete" },
						{
							"formula",
							UrlPrefixSelector.Instance.GetLastFormulaName()
						},
						{
							"remainKb",
							num4 / 1024
						},
						{ "info", _003Clog_info_003E5__4 }
					};
					hotPatchLog3.s_step_result = LauncherJson.Stringify(_003Clog_ret_003E5__3);
					HotPatchLogReport.Instance.Report(hotPatchLog3);
					result = new IEvaluateResult
					{
						Complete = true,
						FileIndex = result2.FileIndex,
						CurrentFileSavedSize = result2.CurrentFileSavedSize,
						DownloadState = result2.DownloadState,
						HttpCode = result2.HttpCode,
						Skipped = false
					};
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CprefixList_003E5__2 = null;
				_003Clog_ret_003E5__3 = null;
				_003Clog_info_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CprefixList_003E5__2 = null;
			_003Clog_ret_003E5__3 = null;
			_003Clog_info_003E5__4 = null;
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
	private struct _003CUsePrefixListToDownloadFiles_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IDownloadResult> _003C_003Et__builder;

		public List<string> urlPrefixList;

		public int urlIndex;

		public List<RequestFileInfo> fileInfos;

		public int fileIndex;

		public int tryDownloadCount;

		public UrlPrefixDownload _003C_003E4__this;

		private int _003CrealUrlIndex_003E5__2;

		private int _003CrealFileIndex_003E5__3;

		private EDownloadState _003CdownloadState_003E5__4;

		private int _003ChttpCode_003E5__5;

		private int _003CurlNum_003E5__6;

		private int _003CfileNum_003E5__7;

		private int _003CfIdx_003E5__8;

		private RequestFileInfo _003CfileInfo_003E5__9;

		private bool _003CfileSuccess_003E5__10;

		private int _003CuIdx_003E5__11;

		private string _003CurlPrefix_003E5__12;

		private Awaiter<IPrefixDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_044e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			IDownloadResult result;
			try
			{
				Awaiter<IPrefixDownloadResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0465;
				}
				if (urlPrefixList.Count <= 0)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer = default;
					buffer[0] = ("prefixCount", urlPrefixList.Count);
					buffer[1] = ("prefixIndex", urlIndex);
					buffer[2] = ("fileCount", fileInfos.Count);
					buffer[3] = ("fileIndex", fileIndex);
					buffer[4] = ("tryCount", tryDownloadCount);
					instance.Error("使用前缀列表下载文件列表出错，传入的前缀数组为空", buffer);
					result = new IDownloadResult
					{
						Success = false,
						DownloadState = EDownloadState.None,
						HttpCode = 0
					};
				}
				else
				{
					_003CrealUrlIndex_003E5__2 = ((urlIndex >= 0) ? urlIndex : 0);
					_003CrealFileIndex_003E5__3 = ((fileIndex >= 0) ? fileIndex : 0);
					if (_003CrealUrlIndex_003E5__2 < urlPrefixList.Count)
					{
						_003CdownloadState_003E5__4 = EDownloadState.None;
						_003ChttpCode_003E5__5 = 0;
						_003CurlNum_003E5__6 = urlPrefixList.Count;
						_003CfileNum_003E5__7 = fileInfos.Count;
						_003CfIdx_003E5__8 = _003CrealFileIndex_003E5__3;
						goto IL_0761;
					}
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
					buffer2[0] = ("prefixCount", urlPrefixList.Count);
					buffer2[1] = ("prefixIndex", _003CrealUrlIndex_003E5__2);
					buffer2[2] = ("fileCount", fileInfos.Count);
					buffer2[3] = ("fileIndex", _003CrealFileIndex_003E5__3);
					buffer2[4] = ("tryCount", tryDownloadCount);
					instance2.Info("使用前缀列表下载文件列表失败，前缀轮询已超出数组长度", buffer2);
					result = new IDownloadResult
					{
						Success = false,
						DownloadState = EDownloadState.None,
						HttpCode = 0
					};
				}
				goto end_IL_000e;
				IL_068c:
				if (_003CfileSuccess_003E5__10)
				{
					_003CfileInfo_003E5__9 = null;
					_003CfIdx_003E5__8++;
					goto IL_0761;
				}
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("fileIndex", _003CfIdx_003E5__8);
				buffer3[1] = ("fileName", _003CfileInfo_003E5__9.FileName);
				buffer3[2] = ("prefixCount", urlPrefixList.Count);
				instance3.Error("所有前缀均无法下载该文件", buffer3);
				result = new IDownloadResult
				{
					Success = false,
					DownloadState = _003CdownloadState_003E5__4,
					HttpCode = _003ChttpCode_003E5__5
				};
				goto end_IL_000e;
				IL_0465:
				IPrefixDownloadResult result2 = val.GetResult();
				if (result2.Complete)
				{
					LauncherLog instance4 = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
					buffer4[0] = ("prefixIndex", _003CuIdx_003E5__11);
					buffer4[1] = ("prefix", _003CurlPrefix_003E5__12);
					buffer4[2] = ("fileIndex", result2.FileIndex);
					buffer4[3] = ("fileName", _003CfileInfo_003E5__9.FileName);
					instance4.Info("使用前缀下载单个文件成功", buffer4);
					_003CfileSuccess_003E5__10 = true;
					goto IL_068c;
				}
				_003CdownloadState_003E5__4 = result2.DownloadState;
				_003ChttpCode_003E5__5 = result2.HttpCode;
				if (result2.DownloadState != EDownloadState.DownloadCanceled)
				{
					LauncherLog instance5 = LauncherLog.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
					buffer5[0] = ("prefixIndex", _003CuIdx_003E5__11 + 1);
					buffer5[1] = ("prefix", (_003CuIdx_003E5__11 + 1 >= _003CurlNum_003E5__6) ? "" : urlPrefixList[_003CuIdx_003E5__11 + 1]);
					buffer5[2] = ("fileIndex", result2.FileIndex);
					buffer5[3] = ("fileName", _003CfileInfo_003E5__9.FileName);
					buffer5[4] = ("tryCount", tryDownloadCount);
					instance5.Info("使用前缀下载单个文件失败，尝试下一个前缀", buffer5);
					_003CurlPrefix_003E5__12 = null;
					_003CuIdx_003E5__11++;
					goto IL_067b;
				}
				result = new IDownloadResult
				{
					Success = false,
					DownloadState = _003CdownloadState_003E5__4,
					HttpCode = _003ChttpCode_003E5__5
				};
				goto end_IL_000e;
				IL_067b:
				if (_003CuIdx_003E5__11 < _003CurlNum_003E5__6)
				{
					_003CurlPrefix_003E5__12 = urlPrefixList[_003CuIdx_003E5__11];
					LauncherLog instance6 = LauncherLog.Instance;
					_003C_003Ey__InlineArray7<(string, object)> buffer6 = default;
					buffer6[0] = ("prefixCount", urlPrefixList.Count);
					buffer6[1] = ("prefixIndex", _003CuIdx_003E5__11);
					buffer6[2] = ("prefix", _003CurlPrefix_003E5__12);
					buffer6[3] = ("fileCount", fileInfos.Count);
					buffer6[4] = ("fileIndex", _003CrealFileIndex_003E5__3);
					buffer6[5] = ("fileName", _003CfileInfo_003E5__9.FileName);
					buffer6[6] = ("tryCount", tryDownloadCount);
					instance6.Info("开始使用前缀下载单个文件", buffer6);
					val = urlPrefixDownload.UsePrefixToDownloadFile(_003CurlPrefix_003E5__12, _003CuIdx_003E5__11, _003CfileInfo_003E5__9, tryDownloadCount, -1f, bLimitTime: false, 0L).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPrefixDownloadResult>, _003CUsePrefixListToDownloadFiles_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0465;
				}
				goto IL_068c;
				IL_0761:
				if (_003CfIdx_003E5__8 < _003CfileNum_003E5__7)
				{
					_003CfileInfo_003E5__9 = fileInfos[_003CfIdx_003E5__8];
					_003CfileSuccess_003E5__10 = false;
					_003CuIdx_003E5__11 = _003CrealUrlIndex_003E5__2;
					goto IL_067b;
				}
				result = new IDownloadResult
				{
					Success = true,
					DownloadState = EDownloadState.Success,
					HttpCode = 0
				};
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
	private struct _003CUsePrefixToDownloadFile_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IPrefixDownloadResult> _003C_003Et__builder;

		public UrlPrefixDownload _003C_003E4__this;

		public string urlPrefix;

		public RequestFileInfo fileInfo;

		public int tryDownloadCount;

		public long downloadedSize;

		public float tryDownloadTime;

		public bool bLimitTime;

		public int urlIndex;

		private float _003CdownloadTime_003E5__2;

		private float _003CspendTime_003E5__3;

		private long _003Csize_003E5__4;

		private long _003CcurrentFileSavedSize_003E5__5;

		private EDownloadState _003CdownloadState_003E5__6;

		private int _003ChttpCode_003E5__7;

		private int _003Ci_003E5__8;

		private HotPatchLog _003CendLog_003E5__9;

		private HotPatchLogResult _003Clog_ret_003E5__10;

		private Awaiter<IPrefixDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_051d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Expected Obj, but got Unknown
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0502: Unknown result type (might be due to invalid IL or missing references)
			//IL_0504: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			IPrefixDownloadResult result;
			try
			{
				if (num == 0)
				{
					goto IL_049c;
				}
				if (!urlPrefixDownload.DownloadCanceled)
				{
					_003CdownloadTime_003E5__2 = tryDownloadTime;
					_003CspendTime_003E5__3 = 0f;
					_003Csize_003E5__4 = downloadedSize;
					_003CcurrentFileSavedSize_003E5__5 = 0L;
					_003CdownloadState_003E5__6 = EDownloadState.None;
					_003ChttpCode_003E5__7 = 0;
					_003Ci_003E5__8 = 0;
					goto IL_0a06;
				}
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("urlPrefix", urlPrefix);
				buffer[1] = ("file", fileInfo.FileName);
				buffer[2] = ("tryCount", tryDownloadCount);
				buffer[3] = ("downloadedSize", downloadedSize);
				instance.Info("使用前缀下载文件，下载被取消", buffer);
				result = new IPrefixDownloadResult
				{
					Complete = false,
					SpendTime = 0f,
					RemainedTime = tryDownloadTime,
					DownloadedSize = downloadedSize,
					CurrentFileSavedSize = 0L,
					DownloadState = EDownloadState.DownloadCanceled,
					HttpCode = 0
				};
				goto end_IL_000e;
				IL_0a06:
				if (_003Ci_003E5__8 < tryDownloadCount)
				{
					if (urlPrefixDownload.DownloadCanceled)
					{
						LauncherLog instance2 = LauncherLog.Instance;
						_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
						buffer2[0] = ("urlPrefix", urlPrefix);
						buffer2[1] = ("file", fileInfo.FileName);
						buffer2[2] = ("tryCount", tryDownloadCount);
						buffer2[3] = ("i", _003Ci_003E5__8);
						buffer2[4] = ("downloadedSize", _003Csize_003E5__4);
						instance2.Info("使用前缀下载文件，下载被取消(for-trycount)", buffer2);
						result = new IPrefixDownloadResult
						{
							Complete = false,
							SpendTime = _003CspendTime_003E5__3,
							RemainedTime = _003CdownloadTime_003E5__2,
							DownloadedSize = _003Csize_003E5__4,
							CurrentFileSavedSize = _003CcurrentFileSavedSize_003E5__5,
							DownloadState = EDownloadState.DownloadCanceled,
							HttpCode = 0
						};
					}
					else
					{
						if (!bLimitTime || !(_003CdownloadTime_003E5__2 <= 0f))
						{
							LauncherLog instance3 = LauncherLog.Instance;
							_003C_003Ey__InlineArray7<(string, object)> buffer3 = default;
							buffer3[0] = ("urlPrefix", urlPrefix);
							buffer3[1] = ("file", fileInfo.FileName);
							buffer3[2] = ("fileSize", fileInfo.Size);
							buffer3[3] = ("tryCount", _003Ci_003E5__8);
							buffer3[4] = ("tryDownloadTime", _003CdownloadTime_003E5__2);
							buffer3[5] = ("bLimitTime", bLimitTime);
							buffer3[6] = ("downloadedSize", _003Csize_003E5__4);
							instance3.Info("开始使用前缀下载文件", buffer3);
							HotPatchLog data = new HotPatchLog
							{
								s_url_prefix = urlPrefix,
								i_try_count = _003Ci_003E5__8.ToString(),
								s_step_id = "prefix_download_file_start",
								s_file_name = fileInfo.FileName
							};
							HotPatchLogReport.Instance.Report(data);
							_003CendLog_003E5__9 = new HotPatchLog();
							_003CendLog_003E5__9.s_url_prefix = urlPrefix;
							_003CendLog_003E5__9.i_try_count = _003Ci_003E5__8.ToString();
							_003CendLog_003E5__9.s_step_id = "prefix_download_file_end";
							_003CendLog_003E5__9.s_file_name = fileInfo.FileName;
							_003Clog_ret_003E5__10 = new HotPatchLogResult
							{
								success = true
							};
							goto IL_049c;
						}
						result = new IPrefixDownloadResult
						{
							Complete = false,
							SpendTime = _003CspendTime_003E5__3,
							RemainedTime = 0f,
							DownloadedSize = _003Csize_003E5__4,
							CurrentFileSavedSize = _003CcurrentFileSavedSize_003E5__5,
							DownloadState = EDownloadState.DownloadCanceled,
							HttpCode = 0
						};
					}
				}
				else
				{
					result = new IPrefixDownloadResult
					{
						Complete = false,
						SpendTime = _003CspendTime_003E5__3,
						RemainedTime = _003CdownloadTime_003E5__2,
						DownloadedSize = _003Csize_003E5__4,
						CurrentFileSavedSize = _003CcurrentFileSavedSize_003E5__5,
						DownloadState = _003CdownloadState_003E5__6,
						HttpCode = _003ChttpCode_003E5__7
					};
				}
				goto end_IL_000e;
				IL_049c:
				try
				{
					Awaiter<IPrefixDownloadResult> val;
					if (num != 0)
					{
						urlPrefixDownload.Proxy = new UDownloaderProxy();
						urlPrefixDownload.IsComplete = false;
						val = urlPrefixDownload.DownloadFile(urlPrefix, urlIndex, bLimitTime, fileInfo, bLimitTime ? _003CdownloadTime_003E5__2 : (-1f)).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPrefixDownloadResult>, _003CUsePrefixToDownloadFile_003Ed__18>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IPrefixDownloadResult result2 = val.GetResult();
					_003Csize_003E5__4 += result2.DownloadedSize;
					_003CcurrentFileSavedSize_003E5__5 = result2.CurrentFileSavedSize;
					_003CspendTime_003E5__3 += result2.SpendTime;
					_003CdownloadTime_003E5__2 = result2.RemainedTime;
					if (!result2.Complete)
					{
						_003CdownloadState_003E5__6 = result2.DownloadState;
						_003ChttpCode_003E5__7 = result2.HttpCode;
						LauncherLog instance4 = LauncherLog.Instance;
						_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
						buffer4[0] = ("urlPrefix", urlPrefix);
						buffer4[1] = ("file", fileInfo.FileName);
						buffer4[2] = ("fileSize", fileInfo.Size);
						buffer4[3] = ("RemainedTime", _003CdownloadTime_003E5__2);
						buffer4[4] = ("bLimitTime", bLimitTime);
						buffer4[5] = ("downloadedSize", _003Csize_003E5__4);
						instance4.Info("使用前缀下载文件失败", buffer4);
						_003Clog_ret_003E5__10.info = new Dictionary<string, object>
						{
							{ "msg", "not complete" },
							{ "info", result2 }
						};
						_003Clog_ret_003E5__10.success = false;
						_003CendLog_003E5__9.s_step_result = LauncherJson.Stringify(_003Clog_ret_003E5__10);
						HotPatchLogReport.Instance.Report(_003CendLog_003E5__9);
						goto end_IL_049c;
					}
					LauncherLog instance5 = LauncherLog.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer5 = default;
					buffer5[0] = ("urlPrefix", urlPrefix);
					buffer5[1] = ("file", fileInfo.FileName);
					buffer5[2] = ("fileSize", fileInfo.Size);
					buffer5[3] = ("RemainedTime", _003CdownloadTime_003E5__2);
					buffer5[4] = ("bLimitTime", bLimitTime);
					buffer5[5] = ("downloadedSize", _003Csize_003E5__4);
					instance5.Info("使用前缀下载文件完成", buffer5);
					_003CendLog_003E5__9.s_step_result = LauncherJson.Stringify(_003Clog_ret_003E5__10);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__9);
					result = new IPrefixDownloadResult
					{
						Complete = true,
						SpendTime = _003CspendTime_003E5__3,
						RemainedTime = _003CdownloadTime_003E5__2,
						DownloadedSize = _003Csize_003E5__4,
						CurrentFileSavedSize = _003CcurrentFileSavedSize_003E5__5,
						DownloadState = result2.DownloadState,
						HttpCode = result2.HttpCode
					};
					goto end_IL_000e;
					end_IL_049c:;
				}
				catch (Exception ex)
				{
					LauncherLog instance6 = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer6 = default;
					buffer6[0] = ("urlPrefix", urlPrefix);
					buffer6[1] = ("file", fileInfo.FileName);
					buffer6[2] = ("fileSize", fileInfo.Size);
					buffer6[3] = ("error", ex.Message);
					instance6.ErrorWithStack("使用前缀下载文件出现异常导致下载失败", ex, buffer6);
					_003Clog_ret_003E5__10.info = new Dictionary<string, object>
					{
						{ "msg", "download_exception" },
						{
							"info",
							ex.ToString()
						}
					};
					_003Clog_ret_003E5__10.success = false;
					_003CendLog_003E5__9.s_step_result = LauncherJson.Stringify(_003Clog_ret_003E5__10);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__9);
					HotPatchLog data2 = new HotPatchLog
					{
						s_url_prefix = urlPrefix,
						i_try_count = _003Ci_003E5__8.ToString(),
						s_step_id = "download_exception",
						s_file_name = fileInfo.FileName,
						s_step_result = $"{ex}"
					};
					HotPatchLogReport.Instance.Report(data2);
				}
				_003CendLog_003E5__9 = null;
				_003Clog_ret_003E5__10 = null;
				_003Ci_003E5__8++;
				goto IL_0a06;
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
	private struct _003CUsePrefixToDownloadFiles_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IPrefixDownloadResult> _003C_003Et__builder;

		public List<RequestFileInfo> fileInfos;

		public string urlPrefix;

		public long downloadedSize;

		public float tryDownloadTime;

		public int fileIndex;

		public int tryDownloadCount;

		public bool bLimitTime;

		public UrlPrefixDownload _003C_003E4__this;

		public int urlIndex;

		private float _003CtempSpendTime_003E5__2;

		private long _003CtempDownloadSize_003E5__3;

		private int _003Cindex_003E5__4;

		private int _003CfileNum_003E5__5;

		private Awaiter<IPrefixDownloadResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UrlPrefixDownload urlPrefixDownload = _003C_003E4__this;
			IPrefixDownloadResult result;
			try
			{
				Awaiter<IPrefixDownloadResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02de;
				}
				float remainedTime;
				if (fileInfos.Count > 0)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray7<(string, object)> buffer = default;
					buffer[0] = ("urlPrefix", urlPrefix);
					buffer[1] = ("fileCount", fileInfos.Count);
					buffer[2] = ("fileIndex", fileIndex);
					buffer[3] = ("tryCount", tryDownloadCount);
					buffer[4] = ("tryTime", tryDownloadTime);
					buffer[5] = ("bLimitTime", bLimitTime);
					buffer[6] = ("downloadedSize", downloadedSize);
					instance.Info("开始使用前缀下载文件列表", buffer);
					_003CtempSpendTime_003E5__2 = 0f;
					_003CtempDownloadSize_003E5__3 = downloadedSize;
					remainedTime = tryDownloadTime;
					_003Cindex_003E5__4 = fileIndex;
					_003CfileNum_003E5__5 = fileInfos.Count;
					goto IL_044b;
				}
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("urlPrefix", urlPrefix);
				buffer2[1] = ("fileCount", fileInfos.Count);
				buffer2[2] = ("downloadedSize", downloadedSize);
				instance2.Info("使用前缀下载文件列表时，该文件列表为空", buffer2);
				result = new IPrefixDownloadResult
				{
					Complete = true,
					SpendTime = 0f,
					RemainedTime = tryDownloadTime,
					DownloadedSize = downloadedSize,
					CurrentFileSavedSize = 0L,
					FileIndex = fileIndex,
					DownloadState = EDownloadState.Success,
					HttpCode = 0
				};
				goto end_IL_000e;
				IL_044b:
				if (_003Cindex_003E5__4 < _003CfileNum_003E5__5)
				{
					RequestFileInfo fileInfo = fileInfos[_003Cindex_003E5__4];
					val = urlPrefixDownload.UsePrefixToDownloadFile(urlPrefix, urlIndex, fileInfo, tryDownloadCount, remainedTime, bLimitTime, 0L).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPrefixDownloadResult>, _003CUsePrefixToDownloadFiles_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_02de;
				}
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("urlPrefix", urlPrefix);
				buffer3[1] = ("fileCount", fileInfos.Count);
				buffer3[2] = ("fileIndex", _003Cindex_003E5__4);
				buffer3[3] = ("downloadedSize", _003CtempDownloadSize_003E5__3);
				instance3.Info("使用前缀下载文件列表时，该文件列表已全部下载完成", buffer3);
				result = new IPrefixDownloadResult
				{
					Complete = true,
					SpendTime = _003CtempSpendTime_003E5__2,
					RemainedTime = remainedTime,
					DownloadedSize = _003CtempDownloadSize_003E5__3,
					CurrentFileSavedSize = 0L,
					FileIndex = _003Cindex_003E5__4,
					DownloadState = EDownloadState.Success,
					HttpCode = 0
				};
				goto end_IL_000e;
				IL_02de:
				IPrefixDownloadResult result2 = val.GetResult();
				_003CtempDownloadSize_003E5__3 += result2.DownloadedSize;
				remainedTime = result2.RemainedTime;
				_003CtempSpendTime_003E5__2 += result2.SpendTime;
				if (result2.Complete)
				{
					_003Cindex_003E5__4++;
					goto IL_044b;
				}
				LauncherLog instance4 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
				buffer4[0] = ("urlPrefix", urlPrefix);
				buffer4[1] = ("fileCount", fileInfos.Count);
				buffer4[2] = ("fileIndex", _003Cindex_003E5__4);
				buffer4[3] = ("downloadedSize", _003CtempDownloadSize_003E5__3);
				instance4.Info("使用前缀下载文件列表失败，", buffer4);
				result = new IPrefixDownloadResult
				{
					Complete = false,
					SpendTime = _003CtempSpendTime_003E5__2,
					RemainedTime = result2.RemainedTime,
					DownloadedSize = _003CtempDownloadSize_003E5__3,
					CurrentFileSavedSize = result2.CurrentFileSavedSize,
					FileIndex = _003Cindex_003E5__4,
					DownloadState = result2.DownloadState,
					HttpCode = result2.HttpCode
				};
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

	public const string DOWNLOAD_SUFFIX = ".download";

	private const float TIME_OUT = 3f;

	private const long BigIntZero = 0L;

	private const long BigIntKb = 1024L;

	private const long KB_PER_MB = 1024L;

	private UDownloaderProxy? Proxy;

	private bool DownloadCanceled;

	private bool IsComplete;

	private TProgressType? ProgressCb;

	public void CancelDownload()
	{
		if (!IsComplete)
		{
			if (Proxy != null)
			{
				Proxy.Cancel();
			}
			DownloadCanceled = true;
		}
	}

	[AsyncStateMachine(typeof(_003CStartEvaluatePrefix_003Ed__10))]
	public UniTask<IEvaluateResult> StartEvaluatePrefix(List<RequestFileInfo> infos, bool bNewDownloaderProxy = false, TProgressType? progress = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartEvaluatePrefix_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IEvaluateResult>.Create();
		obj._003C_003E4__this = this;
		obj.infos = infos;
		obj.bNewDownloaderProxy = bNewDownloaderProxy;
		obj.progress = progress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartEvaluatePrefix_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestFiles_003Ed__11))]
	public UniTask<IDownloadResult> RequestFiles(List<RequestFileInfo> infos, bool bRestUrl, int tryCount, TProgressType? progress = null, bool bNeedEvaluate = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFiles_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
		obj._003C_003E4__this = this;
		obj.infos = infos;
		obj.bRestUrl = bRestUrl;
		obj.tryCount = tryCount;
		obj.progress = progress;
		obj.bNeedEvaluate = bNeedEvaluate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFiles_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestFilesWithPrefix_003Ed__12))]
	public UniTask<bool> RequestFilesWithPrefix(List<RequestFileInfo> infos, List<string> prefixList, int tryCount, TProgressType? progress = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFilesWithPrefix_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.infos = infos;
		obj.prefixList = prefixList;
		obj.tryCount = tryCount;
		obj.progress = progress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFilesWithPrefix_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEvaluatePrefixList_003Ed__15))]
	private UniTask<IEvaluateResult> EvaluatePrefixList(List<UrlPrefixInfo> prefixInfoList, List<RequestFileInfo> fileInfos, int urlIndex = 0, int fileIndex = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CEvaluatePrefixList_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IEvaluateResult>.Create();
		obj._003C_003E4__this = this;
		obj.prefixInfoList = prefixInfoList;
		obj.fileInfos = fileInfos;
		obj.urlIndex = urlIndex;
		obj.fileIndex = fileIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEvaluatePrefixList_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUsePrefixListToDownloadFiles_003Ed__16))]
	private UniTask<IDownloadResult> UsePrefixListToDownloadFiles(List<string> urlPrefixList, List<RequestFileInfo> fileInfos, int tryDownloadCount, int urlIndex = 0, int fileIndex = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CUsePrefixListToDownloadFiles_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
		obj._003C_003E4__this = this;
		obj.urlPrefixList = urlPrefixList;
		obj.fileInfos = fileInfos;
		obj.tryDownloadCount = tryDownloadCount;
		obj.urlIndex = urlIndex;
		obj.fileIndex = fileIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUsePrefixListToDownloadFiles_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUsePrefixToDownloadFiles_003Ed__17))]
	private UniTask<IPrefixDownloadResult> UsePrefixToDownloadFiles(string urlPrefix, int urlIndex, List<RequestFileInfo> fileInfos, int fileIndex, int tryDownloadCount, float tryDownloadTime = -1f, bool bLimitTime = false, long downloadedSize = 0L)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		_003CUsePrefixToDownloadFiles_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IPrefixDownloadResult>.Create();
		obj._003C_003E4__this = this;
		obj.urlPrefix = urlPrefix;
		obj.urlIndex = urlIndex;
		obj.fileInfos = fileInfos;
		obj.fileIndex = fileIndex;
		obj.tryDownloadCount = tryDownloadCount;
		obj.tryDownloadTime = tryDownloadTime;
		obj.bLimitTime = bLimitTime;
		obj.downloadedSize = downloadedSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUsePrefixToDownloadFiles_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUsePrefixToDownloadFile_003Ed__18))]
	private UniTask<IPrefixDownloadResult> UsePrefixToDownloadFile(string urlPrefix, int urlIndex, RequestFileInfo fileInfo, int tryDownloadCount, float tryDownloadTime, bool bLimitTime, long downloadedSize = 0L)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CUsePrefixToDownloadFile_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IPrefixDownloadResult>.Create();
		obj._003C_003E4__this = this;
		obj.urlPrefix = urlPrefix;
		obj.urlIndex = urlIndex;
		obj.fileInfo = fileInfo;
		obj.tryDownloadCount = tryDownloadCount;
		obj.tryDownloadTime = tryDownloadTime;
		obj.bLimitTime = bLimitTime;
		obj.downloadedSize = downloadedSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUsePrefixToDownloadFile_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadFile_003Ed__19))]
	private UniTask<IPrefixDownloadResult> DownloadFile(string urlAddress, int urlIndex, bool bLimitTime, RequestFileInfo info, float time)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadFile_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IPrefixDownloadResult>.Create();
		obj._003C_003E4__this = this;
		obj.urlAddress = urlAddress;
		obj.urlIndex = urlIndex;
		obj.bLimitTime = bLimitTime;
		obj.info = info;
		obj.time = time;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadFile_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
