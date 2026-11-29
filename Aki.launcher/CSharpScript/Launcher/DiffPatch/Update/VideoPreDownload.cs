using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.DiffPatch.Update;

public class VideoPreDownload : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitVideoPreDownload_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoPreDownload _003C_003E4__this;

		public string platform;

		public string mixUri;

		public string appVersion;

		private Awaiter<RemoteVideoConfigUpdateTime?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoPreDownload videoPreDownload = _003C_003E4__this;
			try
			{
				Awaiter<RemoteVideoConfigUpdateTime> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0169;
				}
				if (!videoPreDownload.Inited)
				{
					videoPreDownload.Inited = true;
					videoPreDownload.Platform = platform;
					LauncherLog.Instance.Info("Init Video PreDownload", default(ReadOnlySpan<(string, object)>));
					val = VideoResUpdate.Instance.RequestVideoCfgForPath(mixUri + "/" + videoPreDownload.Platform).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteVideoConfigUpdateTime>, _003CInitVideoPreDownload_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				goto end_IL_000e;
				IL_0169:
				val2.GetResult();
				VideoResUpdate.Instance.ResolveVideoManifestsFromPath(videoPreDownload.Video, mixUri, mixUri, appVersion);
				goto end_IL_000e;
				IL_00d2:
				RemoteVideoConfigUpdateTime result = val.GetResult();
				videoPreDownload.ConfigUpdateInfo = result;
				if (videoPreDownload.ConfigUpdateInfo != null)
				{
					val2 = VideoResUpdate.Instance.DownloadVideoCfgManifestForConfig(videoPreDownload.ConfigUpdateInfo, mixUri, appVersion).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitVideoPreDownload_003Ed__4>(ref val2, ref this);
						return;
					}
					goto IL_0169;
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

	private RemoteVideoConfigUpdateTime? ConfigUpdateInfo;

	private readonly Dictionary<string, VideoResourceInfo> Video = new Dictionary<string, VideoResourceInfo>();

	private bool Inited;

	private string Platform = "";

	private static VideoPreDownload? _instance;

	public static VideoPreDownload Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new VideoPreDownload();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CInitVideoPreDownload_003Ed__4))]
	public UniTask InitVideoPreDownload(string mixUri, string appVersion, string platform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CInitVideoPreDownload_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mixUri = mixUri;
		obj.appVersion = appVersion;
		obj.platform = platform;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitVideoPreDownload_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public (List<LocalFileInfo>, List<RequireFileInfo>) AnalyzePreDownloadRequireFiles()
	{
		List<LocalFileInfo> list = new List<LocalFileInfo>();
		List<RequireFileInfo> list2 = new List<RequireFileInfo>();
		HashSet<int> unusedVideos = ResourceDiffUpdaterManager.Instance.VideoModule.GetUnusedVideos(ResourceDiffUpdaterManager.Instance.Context.FinishedQuests);
		foreach (KeyValuePair<string, VideoResourceInfo> item in Video)
		{
			if (!VideoResUpdate.Instance.VideoMap.ContainsKey(item.Key))
			{
				string key = item.Key;
				VideoResourceInfo value = item.Value;
				if (!int.TryParse(key.Split('_')[0], out var result))
				{
					LauncherLog.Instance.Warn("VideoRes invalid video id", ("res", (object)key));
				}
				else if (!unusedVideos.Contains(result))
				{
					var (collection, collection2, _, _) = VideoResUpdate.Instance.AnalyzeSingle(value);
					list.AddRange(collection);
					list2.AddRange(collection2);
				}
			}
		}
		return (list, list2);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		VideoPreDownload? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static VideoPreDownload()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
