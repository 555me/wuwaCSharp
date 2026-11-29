using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;

public class CompositeResourceDiffUpdater : ResourceDiffUpdater
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnalysisManifests_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnalysisManifests_003Ed__6>(ref val, ref this);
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
	private struct _003CInit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CompositeResourceDiffUpdater _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CompositeResourceDiffUpdater compositeResourceDiffUpdater = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					compositeResourceDiffUpdater.SyncFromChildren();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__5>(ref val, ref this);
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
	private struct _003CUpdateResourceProcedure_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CompositeResourceDiffUpdater _003C_003E4__this;

		private Awaiter<Exception[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CompositeResourceDiffUpdater compositeResourceDiffUpdater = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					LauncherLog.Instance.Info("CompositeResourceDiffUpdater UpdateResourceProcedure", ("Updater", (object)compositeResourceDiffUpdater.Name));
					compositeResourceDiffUpdater.UpdateStatus = EResDownloadStatus.Downloading;
				}
				try
				{
					Awaiter<Exception[]> val;
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>();
						List<ResourceDiffUpdater>.Enumerator enumerator = compositeResourceDiffUpdater.Children.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								ResourceDiffUpdater current = enumerator.Current;
								list.Add(current.UpdateResourceProcedure());
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask<Exception>[] array = new UniTask<Exception>[list.Count];
						for (int i = 0; i < list.Count; i++)
						{
							array[i] = WrapTask(list[i]);
						}
						val = UniTask.WhenAll<Exception>(array).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Exception[]>, _003CUpdateResourceProcedure_003Ed__8>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					Exception[] result = val.GetResult();
					compositeResourceDiffUpdater.SyncFromChildren();
					Exception[] array2 = result;
					foreach (Exception ex in array2)
					{
						if (ex != null)
						{
							throw ex;
						}
					}
				}
				catch (Exception error)
				{
					if (compositeResourceDiffUpdater.UpdateStatus == EResDownloadStatus.Downloading)
					{
						compositeResourceDiffUpdater.UpdateStatus = EResDownloadStatus.Failed;
					}
					LauncherLog.Instance.ErrorWithStack("composite update resource exception.", error, ("Updater", (object)compositeResourceDiffUpdater.Name));
					throw;
				}
				finally
				{
					if (num < 0)
					{
						compositeResourceDiffUpdater.SyncFromChildren();
						compositeResourceDiffUpdater.InvokeDownloadFinishCallback();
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
	private struct _003CWrapTask_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Exception> _003C_003Et__builder;

		public UniTask task;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Exception result;
			try
			{
				try
				{
					Awaiter val;
					if (num != 0)
					{
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWrapTask_003Ed__9>(ref val, ref this);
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
					result = null;
				}
				catch (Exception ex)
				{
					result = ex;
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

	private readonly List<ResourceDiffUpdater> Children = new List<ResourceDiffUpdater>();

	public new double SpendTime
	{
		get
		{
			if (Children.Count == 0)
			{
				return 0.0;
			}
			double num = 0.0;
			foreach (ResourceDiffUpdater child in Children)
			{
				if (child.SpendTime > num)
				{
					num = child.SpendTime;
				}
			}
			return num;
		}
	}

	public override ResourceUpdateViewAgent? ViewInfo
	{
		get
		{
			SyncFromChildren();
			return ViewInfoInternal;
		}
	}

	public CompositeResourceDiffUpdater(string name, int priority)
		: base(name, priority, new List<ResPackageInfo>())
	{
		ViewInfoInternal = new ResourceUpdateViewAgent();
	}

	public void AddChild(ResourceDiffUpdater child)
	{
		Children.Add(child);
	}

	public IReadOnlyList<ResourceDiffUpdater> GetChildren()
	{
		return Children;
	}

	public List<VideoResourceDiffUpdater> GetVideoUpdaters()
	{
		List<VideoResourceDiffUpdater> list = new List<VideoResourceDiffUpdater>();
		foreach (ResourceDiffUpdater child in Children)
		{
			if (child is VideoResourceDiffUpdater item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__5))]
	public new UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAnalysisManifests_003Ed__6))]
	protected override UniTask AnalysisManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CAnalysisManifests_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnalysisManifests_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void CalculateSizeInfo()
	{
		foreach (ResourceDiffUpdater child in Children)
		{
			child.CalculateSizeInfo();
		}
		SyncFromChildren();
	}

	[AsyncStateMachine(typeof(_003CUpdateResourceProcedure_003Ed__8))]
	public override UniTask UpdateResourceProcedure()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResourceProcedure_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResourceProcedure_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWrapTask_003Ed__9))]
	private static UniTask<Exception?> WrapTask(UniTask task)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWrapTask_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Exception>.Create();
		obj.task = task;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWrapTask_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Stop()
	{
		LauncherLog.Instance.Info("CompositeResourceDiffUpdater Stop", ("Updater", (object)Name));
		foreach (ResourceDiffUpdater child in Children)
		{
			child.Stop();
		}
		UpdateStatus = EResDownloadStatus.Stop;
	}

	public override void Clear()
	{
		UpdateStatus = EResDownloadStatus.Cancel;
		foreach (ResourceDiffUpdater child in Children)
		{
			child.Clear();
		}
	}

	public override bool IsCompleteDownloaded()
	{
		foreach (ResourceDiffUpdater child in Children)
		{
			if (!child.IsCompleteDownloaded())
			{
				return false;
			}
		}
		return true;
	}

	private void SyncFromChildren()
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		long num6 = 0L;
		bool flag = false;
		string text = "";
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = true;
		foreach (ResourceDiffUpdater child in Children)
		{
			ResourceUpdateViewAgent viewInfo = child.ViewInfo;
			if (viewInfo != null)
			{
				num += viewInfo.ReceiveSize;
				num2 += viewInfo.CurProgress;
				num3 += viewInfo.TotalProgress;
				num4 += viewInfo.TotalSize;
				num5 += viewInfo.DownloadSpeed;
				if (viewInfo.DownloadSpeedMax > num6)
				{
					num6 = viewInfo.DownloadSpeedMax;
				}
				flag = flag || viewInfo.NotEnoughSpace;
				if (viewInfo.DownloadSpeed > 0 && text == "")
				{
					text = viewInfo.FileName;
				}
				if (child.UpdateStatus == EResDownloadStatus.Failed)
				{
					flag2 = true;
				}
				if (child.UpdateStatus == EResDownloadStatus.NoSpace)
				{
					flag3 = true;
				}
				if (child.UpdateStatus != EResDownloadStatus.Down)
				{
					flag4 = false;
				}
			}
		}
		ViewInfoInternal.ReceiveSize = num;
		ViewInfoInternal.CurProgress = num2;
		ViewInfoInternal.TotalProgress = num3;
		ViewInfoInternal.TotalSize = num4;
		ViewInfoInternal.DownloadSpeed = num5;
		ViewInfoInternal.DownloadSpeedMax = num6;
		ViewInfoInternal.NotEnoughSpace = flag;
		ViewInfoInternal.FileName = text;
		if (UpdateStatus != EResDownloadStatus.Stop && UpdateStatus != EResDownloadStatus.Cancel)
		{
			if (flag2)
			{
				UpdateStatus = EResDownloadStatus.Failed;
			}
			else if (flag3)
			{
				UpdateStatus = EResDownloadStatus.NoSpace;
			}
			else if (flag4 && Children.Count > 0)
			{
				UpdateStatus = EResDownloadStatus.Down;
			}
		}
	}
}
