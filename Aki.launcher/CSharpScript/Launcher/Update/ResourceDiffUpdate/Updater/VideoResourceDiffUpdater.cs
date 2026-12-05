using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;

public class VideoResourceDiffUpdater : ResourceDiffUpdater
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnalysisManifests_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoResourceDiffUpdater _003C_003E4__this;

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
			VideoResourceDiffUpdater videoResourceDiffUpdater = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					videoResourceDiffUpdater.CalculateSizeInfo();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnalysisManifests_003Ed__7>(ref val, ref this);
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
	private struct _003CUpdateResourceProcedure_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoResourceDiffUpdater _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResourceDiffUpdater videoResourceDiffUpdater = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((ResourceDiffUpdater)videoResourceDiffUpdater).UpdateResourceProcedure();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResourceProcedure_003Ed__6>(ref val2, ref this);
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
				if (videoResourceDiffUpdater.UpdateStatus == EResDownloadStatus.Down)
				{
					VideoResUpdate.Instance.MountPaksByName(videoResourceDiffUpdater.VideoPacks);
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

	public List<int> VideoIds = new List<int>();

	public int Gender = -1;

	public readonly EVideoResSizeType VideoResType;

	private List<string> VideoPacks = new List<string>();

	public VideoResourceDiffUpdater(string name, int priority, EVideoResSizeType videoResType)
		: base(name, priority, new List<ResPackageInfo>())
	{
		VideoResType = videoResType;
	}

	public void SetDownloadVideos(List<int> videoIds, int gender)
	{
		VideoIds = videoIds;
		if (gender != -1)
		{
			Gender = gender;
		}
		List<string> videoResPakByVideoIds;
		if (VideoResType == EVideoResSizeType.Custom)
		{
			videoResPakByVideoIds = VideoResUpdate.Instance.GetVideoResPakByVideoIds(videoIds);
			videoResPakByVideoIds = ResourceDiffUpdaterManager.Instance.VideoModule.FilterVideoPacksByGender(videoResPakByVideoIds, gender);
		}
		else
		{
			videoResPakByVideoIds = new List<string>(VideoResUpdate.Instance.GetVideoResPak(VideoResType));
		}
		VideoPacks = new List<string>();
		foreach (string item in videoResPakByVideoIds)
		{
			if (VideoResUpdate.Instance.VideoMap.ContainsKey(item))
			{
				VideoPacks.Add(item);
			}
		}
		List<VideoResourceInfo> list = new List<VideoResourceInfo>();
		foreach (string videoPack in VideoPacks)
		{
			list.Add(VideoResUpdate.Instance.VideoMap[videoPack]);
		}
		ResPackageInfos = new List<ResPackageInfo>
		{
			new VideoResPackageInfo(list)
		};
	}

	[AsyncStateMachine(typeof(_003CUpdateResourceProcedure_003Ed__6))]
	public override UniTask UpdateResourceProcedure()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResourceProcedure_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResourceProcedure_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAnalysisManifests_003Ed__7))]
	protected override UniTask AnalysisManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAnalysisManifests_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnalysisManifests_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
