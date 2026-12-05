using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class VideoUpdater
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdate_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VideoUpdater _003C_003E4__this;

		public IResourceUpdateView updateViewImplement;

		public EVideoResSizeType videoResSizeType;

		private bool _003Csuccess_003E5__2;

		private DateTime _003CbeginTime_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoUpdater videoUpdater = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_008e;
				}
				videoUpdater.UpdateView.SetImplement(updateViewImplement);
				if (videoResSizeType != EVideoResSizeType.Custom)
				{
					videoUpdater.ToDoList = new List<string>(VideoResUpdate.Instance.GetVideoResPak(videoResSizeType));
				}
				if (videoUpdater.ToDoList.Count != 0)
				{
					videoUpdater.TodoResSizeType = videoResSizeType;
					_003Csuccess_003E5__2 = true;
					goto IL_008e;
				}
				LauncherLog.Instance.Error("下载视频列表为空！", default(ReadOnlySpan<(string, object)>));
				videoUpdater.Status = EVideoDownloadStatus.Done;
				result = false;
				goto end_IL_000e;
				IL_008e:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple = VideoResUpdate.Instance.AnalyzeRequireFilesByNames(videoUpdater.ToDoList);
						List<RequireFileInfo> item = tuple.Item1;
						long item2 = tuple.Item2;
						long item3 = tuple.Item3;
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("ResType", videoResSizeType);
						buffer[1] = ("needSize", item2);
						buffer[2] = ("savedSize", item3);
						buffer[3] = ("resFiles", item);
						instance.Info("VideoDown Update Start", buffer);
						videoUpdater.AllSize = VideoResUpdate.Instance.GetVideoResSize(videoResSizeType);
						if (item3 == item2)
						{
							videoUpdater.UpdateView.CurProgress = 0L;
							videoUpdater.UpdateView.TotalProgress = 0L;
						}
						videoUpdater.UpdateView.DownloadSpeedMax = 0L;
						videoUpdater.UpdateView.HasShowNotEnoughSpace = false;
						videoUpdater.DownloadSizeMB = (double)(item2 - item3) / 1048576.0;
						_003CbeginTime_003E5__3 = DateTime.UtcNow;
						videoUpdater.Status = EVideoDownloadStatus.Downloading;
						if (videoUpdater.OnUpdateStateChange != null)
						{
							videoUpdater.OnUpdateStateChange(videoUpdater.Status);
						}
						val = videoUpdater.DiffUpdater.DownloadFiles(item, item2 - item3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdate_003Ed__14>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					DateTime utcNow = DateTime.UtcNow;
					videoUpdater.SpendTime = (utcNow - _003CbeginTime_003E5__3).TotalSeconds;
					(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple2 = VideoResUpdate.Instance.AnalyzeRequireFilesByNames(videoUpdater.ToDoList);
					long item4 = tuple2.Item2;
					long item5 = tuple2.Item3;
					if (item4 == item5)
					{
						videoUpdater.Status = EVideoDownloadStatus.Done;
					}
					else if (item4 > 0 && item4 != item5)
					{
						videoUpdater.Status = EVideoDownloadStatus.Pause;
						if (VideoResUpdate.Instance.GetFreeSpace() + 10485760 < item4 - item5)
						{
							LauncherLog.Instance.Warn("下载空间不足", default(ReadOnlySpan<(string, object)>));
							videoUpdater.Status = EVideoDownloadStatus.NoSpace;
							if (videoUpdater.OnDownloadFailed != null)
							{
								videoUpdater.OnDownloadFailed(obj: true);
							}
						}
					}
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("ResType", videoResSizeType);
					buffer2[1] = ("Status", videoUpdater.Status);
					buffer2[2] = ("success", _003Csuccess_003E5__2);
					instance2.Info("VideoDown Update End", buffer2);
					VideoResUpdate.Instance.ResetResPakDownloadingState(videoResSizeType);
					if (videoUpdater.OnUpdateStateChange != null)
					{
						videoUpdater.OnUpdateStateChange(videoUpdater.Status);
					}
					if (videoUpdater.Status == EVideoDownloadStatus.Done)
					{
						videoUpdater.ResetDownLoadProgress();
						videoUpdater.UpdateDeviceSave(videoResSizeType);
						if (videoUpdater.OnDownloadFinish != null)
						{
							videoUpdater.OnDownloadFinish(videoResSizeType);
						}
						VideoResUpdate.Instance.MountPaksByName(videoUpdater.ToDoList);
					}
					else
					{
						LauncherLog.Instance.Error("下载视频资源出异常,可能是本地Size不足", default(ReadOnlySpan<(string, object)>));
					}
					result = _003Csuccess_003E5__2;
				}
				catch (Exception error)
				{
					LauncherLog.Instance.ErrorWithStack("下载视频资源出异常", error, default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				finally
				{
					if (num < 0 && !_003Csuccess_003E5__2)
					{
						throw new Exception("热更视频资源包资源失败");
					}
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

	private EVideoDownloadStatus Status;

	private Action<EVideoDownloadStatus>? OnUpdateStateChange;

	private Action<bool>? OnDownloadFailed;

	private Action<EVideoResSizeType>? OnDownloadFinish;

	public UrlPrefixDownload? Downloader;

	public DiffUpdate? DiffUpdater;

	public ResPackageInfo? DiffResInfo;

	public ResourceUpdateViewAgent? UpdateView;

	public List<string> ToDoList = new List<string>();

	public EVideoResSizeType TodoResSizeType;

	private long AllSize;

	private double DownloadSizeMB;

	private double SpendTime;

	public void Init(VideoUpdateUiEvent? uiEvent)
	{
		UpdateView = new ResourceUpdateViewAgent();
		uiEvent?.InitEvent(UpdateView);
	}

	[AsyncStateMachine(typeof(_003CUpdate_003Ed__14))]
	public UniTask<bool> Update(EVideoResSizeType videoResSizeType, IResourceUpdateView updateViewImplement)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdate_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.videoResSizeType = videoResSizeType;
		obj.updateViewImplement = updateViewImplement;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdate_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCustomDownloadList(List<string> toDoList)
	{
		LauncherLog.Instance.Info("设置自定义视频资源下载列表", ("toDoList", (object)toDoList));
		ToDoList = toDoList;
	}

	public (bool, long) DoesSavedDirHaveEnoughSpace()
	{
		(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple = VideoResUpdate.Instance.AnalyzeRequireFilesByNames(ToDoList);
		long item = tuple.Item2;
		long item2 = tuple.Item3;
		if (VideoResUpdate.Instance.GetFreeSpace() + 10485760 < item - item2)
		{
			LauncherLog.Instance.Warn("下载空间不足", default(ReadOnlySpan<(string, object)>));
			return (false, item - item2);
		}
		return (true, 0L);
	}

	public EVideoDownloadStatus GetDownLoadState()
	{
		return Status;
	}

	public void SetDownLoadStateChangeCallBack(Action<EVideoDownloadStatus>? callback)
	{
		OnUpdateStateChange = callback;
	}

	public void SetDownLoadFailedCallBack(Action<bool>? callback)
	{
		OnDownloadFailed = callback;
	}

	public void SetDownloadFinishCallBack(Action<EVideoResSizeType>? callback)
	{
		OnDownloadFinish = callback;
	}

	public (long, long, long, long) GetDownLoadProgress()
	{
		return (UpdateView.ReceiveSize + AllSize, UpdateView.CurProgress + AllSize - UpdateView.TotalProgress, AllSize, UpdateView.DownloadSpeed);
	}

	public (double, double, double, bool) GetReportLogData()
	{
		return ((double)UpdateView.DownloadSpeedMax / 1048576.0, DownloadSizeMB, SpendTime, UpdateView.HasShowNotEnoughSpace);
	}

	public void ResetDownLoadProgress()
	{
		AllSize = 0L;
		UpdateView.ReceiveSize = 0L;
		UpdateView.CurProgress = 0L;
		UpdateView.TotalProgress = 0L;
		UpdateView.DownloadSpeed = 0L;
	}

	public void SetDownLoadProgress(long curProgress, long totalProgress)
	{
		UpdateView.CurProgress = curProgress;
		UpdateView.TotalProgress = totalProgress;
		AllSize = totalProgress;
	}

	public void ResetDownLoadState()
	{
		Status = EVideoDownloadStatus.None;
		ResetDownLoadProgress();
	}

	public void Pause()
	{
		LauncherLog.Instance.Info("VideoDown Pause", default(ReadOnlySpan<(string, object)>));
		DiffUpdater?.Stop();
		Status = EVideoDownloadStatus.Pause;
		if (OnUpdateStateChange != null)
		{
			OnUpdateStateChange(Status);
		}
	}

	public void CancelDownload()
	{
		LauncherLog.Instance.Info("Cancel Video Downloading.", default(ReadOnlySpan<(string, object)>));
		DiffUpdater?.Stop();
		IReadOnlyList<string> readOnlyList = ((TodoResSizeType != EVideoResSizeType.Custom) ? VideoResUpdate.Instance.GetAllSpecialVideoResPak(TodoResSizeType) : ToDoList);
		string text = VideoResUpdate.Instance.GetVideoLocalSavePath() + "/";
		foreach (string item in readOnlyList)
		{
			string text2 = text + item;
			if (UBlueprintPathsLibrary.DirectoryExists(text2))
			{
				UKuroLauncherLibrary.DeleteDirectory(text2);
			}
		}
		ResetDownLoadProgress();
		TodoResSizeType = EVideoResSizeType.NoSize;
		Status = EVideoDownloadStatus.None;
		if (OnUpdateStateChange != null)
		{
			OnUpdateStateChange(Status);
		}
	}

	public void UpdateDeviceSave(EVideoResSizeType videoResSizeType)
	{
		if (Status == EVideoDownloadStatus.Done)
		{
			int deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.UserSelectedVideoUpdate, 0);
			EVideoResSizeType eVideoResSizeType = (EVideoResSizeType)deviceSaved;
			if (deviceSaved == 2 && videoResSizeType == EVideoResSizeType.FemalePrepare)
			{
				eVideoResSizeType = EVideoResSizeType.FemalePrepare;
			}
			else if (deviceSaved == 2 && videoResSizeType == EVideoResSizeType.MalePrepare)
			{
				eVideoResSizeType = EVideoResSizeType.MalePrepare;
			}
			else if (deviceSaved == 4 && videoResSizeType == EVideoResSizeType.FemalePrepare)
			{
				eVideoResSizeType = EVideoResSizeType.StartMaxNeed;
			}
			else if (deviceSaved == 3 && videoResSizeType == EVideoResSizeType.MalePrepare)
			{
				eVideoResSizeType = EVideoResSizeType.StartMaxNeed;
			}
			else
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("userSelectedDownload", deviceSaved);
				buffer[1] = ("videoResSizeType", videoResSizeType);
				instance.Info("视频下载类型和设备存储类型没有变化", buffer);
			}
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("userSelectedDownload", deviceSaved);
			buffer2[1] = ("newUserSelectedDownload", eVideoResSizeType);
			instance2.Info("保存新下载类型", buffer2);
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.UserSelectedVideoUpdate, (int)eVideoResSizeType);
		}
	}
}
