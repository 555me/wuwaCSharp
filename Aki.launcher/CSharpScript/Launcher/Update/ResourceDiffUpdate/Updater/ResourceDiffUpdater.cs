using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;

public class ResourceDiffUpdater
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnalysisManifests_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResourceDiffUpdater _003C_003E4__this;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdater resourceDiffUpdater = _003C_003E4__this;
			try
			{
				_ = 2;
				try
				{
					Awaiter<List<RequestFileInfo>> val2;
					Awaiter<bool> val;
					List<RequestFileInfo> result;
					switch (num)
					{
					default:
						val2 = resourceDiffUpdater.DiffUpdater.HasContentOnRemote().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CAnalysisManifests_003Ed__11>(ref val2, ref this);
							return;
						}
						goto IL_0085;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0085;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f0;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00f0:
						if (val.GetResult())
						{
							val = resourceDiffUpdater.DiffUpdater.ResolveManifests().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAnalysisManifests_003Ed__11>(ref val, ref this);
								return;
							}
							break;
						}
						LauncherLog.Instance.Info("ResourceDiffUpdater DownloadManifests failed", ("Updater", (object)resourceDiffUpdater.Name));
						resourceDiffUpdater.UpdateStatus = EResDownloadStatus.Failed;
						goto end_IL_0013;
						IL_0085:
						result = val2.GetResult();
						val = resourceDiffUpdater.DiffUpdater.DownloadManifests(result).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAnalysisManifests_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00f0;
					}
					if (!val.GetResult())
					{
						LauncherLog.Instance.Info("ResourceDiffUpdater ResolveManifests failed", ("Updater", (object)resourceDiffUpdater.Name));
						resourceDiffUpdater.UpdateStatus = EResDownloadStatus.Failed;
					}
					else
					{
						resourceDiffUpdater.CalculateSizeInfo();
					}
					end_IL_0013:;
				}
				catch (Exception error)
				{
					LauncherLog.Instance.ErrorWithStack("analysis manifests exception.", error, ("Updater", (object)resourceDiffUpdater.Name));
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
	private struct _003CInit_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResourceDiffUpdater _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdater resourceDiffUpdater = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					resourceDiffUpdater.CreateDiffUpdater();
					UniTask val = resourceDiffUpdater.AnalysisManifests();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__9>(ref val2, ref this);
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
	private struct _003CUpdateResourceProcedure_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResourceDiffUpdater _003C_003E4__this;

		private bool _003Csuccess_003E5__2;

		private DateTime _003CbeginTime_003E5__3;

		private Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter<(bool, List<RequireFileInfo>, long)> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdater resourceDiffUpdater = _003C_003E4__this;
			try
			{
				if ((uint)num > 4u)
				{
					LauncherLog.Instance.Info("ResourceDiffUpdater UpdateResourceProcedure", ("Updater", (object)resourceDiffUpdater.Name));
					resourceDiffUpdater.UpdateStatus = EResDownloadStatus.Downloading;
					_003Csuccess_003E5__2 = true;
					_003CbeginTime_003E5__3 = DateTime.UtcNow;
				}
				try
				{
					Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> val3;
					Awaiter<(bool, List<RequireFileInfo>, long)> val2;
					Awaiter<bool> val;
					(bool, List<RequireFileInfo>, long) result;
					bool item;
					List<RequireFileInfo> item2;
					long item3;
					bool flag;
					List<RequireFileInfo> requireFiles;
					long needSpace;
					bool result2;
					switch (num)
					{
					default:
						val3 = resourceDiffUpdater.DiffUpdater.AnalyzeRequireFiles().GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)>, _003CUpdateResourceProcedure_003Ed__14>(ref val3, ref this);
							return;
						}
						goto IL_00d0;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d0;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0196;
					case 2:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023c;
					case 3:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02c1;
					case 4:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_023c:
						result = val2.GetResult();
						item = result.Item1;
						item2 = result.Item2;
						item3 = result.Item3;
						val = resourceDiffUpdater.DiffUpdater.DownloadMissFiles(item2, item3, item).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResourceProcedure_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_02c1;
						IL_00d0:
						(flag, requireFiles, needSpace, _, _, _) = val3.GetResult();
						if (flag)
						{
							val = resourceDiffUpdater.DiffUpdater.DownloadFiles(requireFiles, needSpace).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResourceProcedure_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_0196;
						}
						resourceDiffUpdater.UpdateStatus = EResDownloadStatus.NoSpace;
						resourceDiffUpdater.ViewInfoInternal.NotEnoughSpace = true;
						LauncherLog.Instance.Info("ResourceDiffUpdater AnalyzeRequireFiles failed no space", ("Updater", (object)resourceDiffUpdater.Name));
						goto end_IL_0053;
						IL_0196:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						if (_003Csuccess_003E5__2)
						{
							val2 = resourceDiffUpdater.DiffUpdater.ExecutePatch().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long)>, _003CUpdateResourceProcedure_003Ed__14>(ref val2, ref this);
								return;
							}
							goto IL_023c;
						}
						LauncherLog.Instance.Info("ResourceDiffUpdater DownloadFiles failed", ("Updater", (object)resourceDiffUpdater.Name));
						goto end_IL_0053;
						IL_02c1:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						if (_003Csuccess_003E5__2)
						{
							val = resourceDiffUpdater.DiffUpdater.MoveSameFiles().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResourceProcedure_003Ed__14>(ref val, ref this);
								return;
							}
							break;
						}
						LauncherLog.Instance.Info("ResourceDiffUpdater DownloadMissFiles failed", ("Updater", (object)resourceDiffUpdater.Name));
						goto end_IL_0053;
					}
					result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					if (!_003Csuccess_003E5__2)
					{
						LauncherLog.Instance.Info("ResourceDiffUpdater MoveSameFiles failed", ("Updater", (object)resourceDiffUpdater.Name));
					}
					else
					{
						_003Csuccess_003E5__2 = resourceDiffUpdater.DiffUpdater.ProcessRecord();
						if (!_003Csuccess_003E5__2)
						{
							LauncherLog.Instance.Info("ResourceDiffUpdater ProcessRecord failed", ("Updater", (object)resourceDiffUpdater.Name));
						}
						else
						{
							resourceDiffUpdater.DiffUpdater.MountFiles();
						}
					}
					end_IL_0053:;
				}
				catch (Exception error)
				{
					LauncherLog.Instance.ErrorWithStack("update resource exception.", error, ("Updater", (object)resourceDiffUpdater.Name));
					resourceDiffUpdater.UpdateStatus = EResDownloadStatus.Failed;
				}
				finally
				{
					if (num < 0)
					{
						if (resourceDiffUpdater.UpdateStatus == EResDownloadStatus.Downloading)
						{
							(long, long, long, long, long) tuple2 = resourceDiffUpdater.DiffUpdater.CalcNeedSizeInfo(RemoteInfo.Instance.ActiveTier);
							long item4 = tuple2.Item3;
							long item5 = tuple2.Item4;
							if (item4 == item5)
							{
								resourceDiffUpdater.UpdateStatus = EResDownloadStatus.Down;
							}
							else
							{
								if (resourceDiffUpdater.ViewInfoInternal.NotEnoughSpace)
								{
									resourceDiffUpdater.UpdateStatus = EResDownloadStatus.NoSpace;
								}
								resourceDiffUpdater.UpdateStatus = EResDownloadStatus.Failed;
							}
						}
						DateTime utcNow = DateTime.UtcNow;
						resourceDiffUpdater.SpendTimeInternal += (utcNow - _003CbeginTime_003E5__3).TotalSeconds;
						resourceDiffUpdater.InvokeDownloadFinishCallback();
						if (!_003Csuccess_003E5__2)
						{
							throw new Exception("update resource failed. " + resourceDiffUpdater.Name);
						}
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

	public string Name = "";

	public int Priority;

	public EResDownloadStatus UpdateStatus;

	protected double SpendTimeInternal;

	protected List<ResPackageInfo> ResPackageInfos = new List<ResPackageInfo>();

	protected DiffUpdate? DiffUpdater;

	protected ResourceUpdateViewAgent? ViewInfoInternal;

	protected List<Action<EResDownloadStatus>> OnDownloadFinish = new List<Action<EResDownloadStatus>>();

	public double SpendTime => SpendTimeInternal;

	public virtual ResourceUpdateViewAgent? ViewInfo => ViewInfoInternal;

	public ResourceDiffUpdater(string name, int priority, List<ResPackageInfo> resPackageInfos)
	{
		Name = name;
		Priority = priority;
		ResPackageInfos = resPackageInfos;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__9))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void CreateDiffUpdater()
	{
		UrlPrefixDownload downloader = new UrlPrefixDownload();
		ViewInfoInternal = new ResourceUpdateViewAgent();
		ResourceDiffUpdateUiEvent resourceDiffUpdateUiEvent = new ResourceDiffUpdateUiEvent();
		resourceDiffUpdateUiEvent.InitEvent(ViewInfoInternal);
		UpdateReportEvent reportEvent = new UpdateReportEvent(Name);
		DiffUpdater = new DiffUpdate(ResPackageInfos, downloader, resourceDiffUpdateUiEvent, reportEvent, forceUpdate: true, EUpdateType.IndependentLang);
	}

	[AsyncStateMachine(typeof(_003CAnalysisManifests_003Ed__11))]
	protected virtual UniTask AnalysisManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAnalysisManifests_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnalysisManifests_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual List<ResPackageInfo> EnumeratePacksWithActiveTierChild()
	{
		return ResPackageInfo.EnumerateWithTierChild(ResPackageInfos, RemoteInfo.Instance.ActiveTier);
	}

	public virtual void CalculateSizeInfo()
	{
		if (UpdateStatus == EResDownloadStatus.Downloading)
		{
			return;
		}
		(long, long, long, long, long) tuple = DiffUpdater.CalcNeedSizeInfo(RemoteInfo.Instance.ActiveTier);
		long item = tuple.Item1;
		long item2 = tuple.Item2;
		long item3 = tuple.Item3;
		long item4 = tuple.Item4;
		long num = 0L;
		foreach (ResPackageInfo item5 in EnumeratePacksWithActiveTierChild())
		{
			num += item5.CalculateSavedSizeAndTotalSize().Item2;
		}
		if (item3 == item4)
		{
			UpdateStatus = EResDownloadStatus.Down;
		}
		else if (item2 < item)
		{
			ViewInfoInternal.NotEnoughSpace = true;
			UpdateStatus = EResDownloadStatus.NoSpace;
		}
		else
		{
			ViewInfoInternal.NotEnoughSpace = false;
			UpdateStatus = EResDownloadStatus.None;
		}
		ViewInfoInternal.UpdatePatchProgress(0L, item3, item4, 0L);
		ViewInfoInternal.TotalSize = num;
	}

	[AsyncStateMachine(typeof(_003CUpdateResourceProcedure_003Ed__14))]
	public virtual UniTask UpdateResourceProcedure()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResourceProcedure_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResourceProcedure_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void Stop()
	{
		LauncherLog.Instance.Info("ResourceDiffUpdater Stop", ("Updater", (object)Name));
		UpdateStatus = EResDownloadStatus.Stop;
		if (DiffUpdater != null)
		{
			DiffUpdater.Stop();
		}
	}

	public virtual bool IsCompleteDownloaded()
	{
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild())
		{
			if (!item.IsCompleteDownload())
			{
				return false;
			}
		}
		return true;
	}

	public virtual void Clear()
	{
		UpdateStatus = EResDownloadStatus.Cancel;
		Stop();
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild())
		{
			item.DeleteLocalFiles();
		}
	}

	public void AddOnDownloadFinish(Action<EResDownloadStatus> callback)
	{
		OnDownloadFinish.Add(callback);
	}

	public void RemoveOnDownload(Action<EResDownloadStatus> callback)
	{
		int num = OnDownloadFinish.IndexOf(callback);
		if (num != -1)
		{
			OnDownloadFinish.RemoveAt(num);
		}
	}

	protected void InvokeDownloadFinishCallback()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Updater", Name);
		buffer[1] = ("Status", UpdateStatus);
		instance.Info("ResourceDiffUpdater InvokeDownloadFinishCallback", buffer);
		foreach (Action<EResDownloadStatus> item in OnDownloadFinish)
		{
			item(UpdateStatus);
		}
	}
}
