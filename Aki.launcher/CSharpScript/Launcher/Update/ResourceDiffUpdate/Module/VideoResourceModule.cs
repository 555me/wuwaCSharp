using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Module;

public class VideoResourceModule : BaseResourceModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareManifests_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VideoResourceModule _003C_003E4__this;

		private Awaiter<(List<LocalFileInfo>, List<RequireFileInfo>, long)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResourceModule videoResourceModule = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<(List<LocalFileInfo>, List<RequireFileInfo>, long)> val;
				if (num != 0)
				{
					videoResourceModule.Init();
					bool isSeparateVideo = VideoResUpdate.Instance.GetIsSeparateVideo();
					LauncherLog.Instance.Info($"Optional package 视频拆包: {isSeparateVideo}", default(ReadOnlySpan<(string, object)>));
					if (!isSeparateVideo)
					{
						goto IL_00c5;
					}
					val = VideoResUpdate.Instance.AnalyzeVideoManifests().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(List<LocalFileInfo>, List<RequireFileInfo>, long)>, _003CPrepareManifests_003Ed__6>(ref val, ref this);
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
				goto IL_00c5;
				IL_00c5:
				result = true;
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

	private const long MB_SIZE = 1048576L;

	private readonly Dictionary<int, List<int>> QuestRefMaleVideos = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, List<int>> QuestRefFemaleVideos = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, List<int>> QuestRefCommonVideos = new Dictionary<int, List<int>>();

	private bool Inited;

	private void Init()
	{
		if (Inited)
		{
			return;
		}
		foreach (QuestRefVideoConfigRow item2 in PackSelectionTables.QuestRefVideoConfigTableInstance.GetAll())
		{
			int item = int.Parse(item2.PakName.Split('_')[0]);
			if (item2.PakName.EndsWith("2"))
			{
				if (!QuestRefCommonVideos.ContainsKey(item2.QuestId))
				{
					QuestRefCommonVideos[item2.QuestId] = new List<int>();
				}
				QuestRefCommonVideos[item2.QuestId].Add(item);
			}
			else if (item2.GirlOrBoy == 1)
			{
				if (!QuestRefMaleVideos.ContainsKey(item2.QuestId))
				{
					QuestRefMaleVideos[item2.QuestId] = new List<int>();
				}
				QuestRefMaleVideos[item2.QuestId].Add(item);
			}
			else if (item2.GirlOrBoy == 0)
			{
				if (!QuestRefFemaleVideos.ContainsKey(item2.QuestId))
				{
					QuestRefFemaleVideos[item2.QuestId] = new List<int>();
				}
				QuestRefFemaleVideos[item2.QuestId].Add(item);
			}
		}
		Inited = true;
	}

	[AsyncStateMachine(typeof(_003CPrepareManifests_003Ed__6))]
	public override UniTask<bool> PrepareManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareManifests_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareManifests_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override PackClassification ClassifyPacks(ResourceSelectionContext context, ETier tier = ETier.None, bool forceMax = false)
	{
		LauncherStorageLib.Instance.DeleteGlobal(ELauncherStorageGlobalKey.UserFinishedVideoList);
		if (!VideoResUpdate.Instance.GetIsSeparateVideo())
		{
			LogClassification(tier, context.Gender, "未拆包", 0, 0, 0, 0, 0L, 0L);
			return new PackClassification
			{
				MinPacks = new List<ResPackageInfo>(),
				MaxPacks = new List<ResPackageInfo>(),
				MinSize = 0L,
				MaxSize = 0L
			};
		}
		HashSet<int> unFinishedVideos = GetUnFinishedVideos(context.FinishedQuests);
		VideoResPackageInfo videoResPackageInfo = BuildVideoPackInfo(unFinishedVideos, -1, tier);
		long num = videoResPackageInfo?.AnalyzeRequireFiles(bForceDownload: false, tier).totalDownloadSize ?? 0;
		if (forceMax)
		{
			List<ResPackageInfo> list = ((videoResPackageInfo != null) ? new List<ResPackageInfo> { videoResPackageInfo } : new List<ResPackageInfo>());
			LogClassification(tier, -1, "强制全量", unFinishedVideos.Count, unFinishedVideos.Count, list.Count, list.Count, num, num);
			return new PackClassification
			{
				MinPacks = list,
				MaxPacks = list,
				MinSize = num,
				MaxSize = num
			};
		}
		string reason;
		HashSet<int> hashSet;
		int gender;
		if (VideoResUpdate.Instance.IsVideoClearGrayBoxHit())
		{
			reason = "核心视频";
			hashSet = GetCoreVideoIds(context);
			LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.UserFinishedVideoList, hashSet);
			gender = context.Gender;
		}
		else
		{
			reason = "灰度未命中，采用全部未完成任务视频";
			hashSet = unFinishedVideos;
			gender = -1;
		}
		VideoResPackageInfo videoResPackageInfo2 = BuildVideoPackInfo(hashSet, gender, tier);
		long minSize = videoResPackageInfo2?.AnalyzeRequireFiles(bForceDownload: false, tier).totalDownloadSize ?? 0;
		LogClassification(tier, gender, reason, hashSet.Count, unFinishedVideos.Count, (videoResPackageInfo2 != null) ? 1 : 0, (videoResPackageInfo != null) ? 1 : 0, minSize, num);
		return new PackClassification
		{
			MinPacks = ((videoResPackageInfo2 != null) ? new List<ResPackageInfo> { videoResPackageInfo2 } : new List<ResPackageInfo>()),
			MaxPacks = ((videoResPackageInfo != null) ? new List<ResPackageInfo> { videoResPackageInfo } : new List<ResPackageInfo>()),
			MinSize = minSize,
			MaxSize = num
		};
	}

	private static void LogClassification(ETier tier, int gender, string reason, int minVideoCount, int maxVideoCount, int minPackCount, int maxPackCount, long minSize, long maxSize)
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray9<(string, object)> buffer = default;
		buffer[0] = ("tier", tier);
		buffer[1] = ("gender", gender);
		buffer[2] = ("reason", reason);
		buffer[3] = ("minVideoIds.count", minVideoCount);
		buffer[4] = ("maxVideoIds.count", maxVideoCount);
		buffer[5] = ("minPacks.count", minPackCount);
		buffer[6] = ("maxPacks.count", maxPackCount);
		buffer[7] = ("minSize", $"{(double)minSize / 1048576.0:F2} MB");
		buffer[8] = ("maxSize", $"{(double)maxSize / 1048576.0:F2} MB");
		instance.Info("Optional package 视频资源大小", buffer);
	}

	private List<VideoResourceInfo> GetVideoResourceInfos(HashSet<int> videoIds, int gender, ETier tier = ETier.None)
	{
		if (videoIds.Count == 0)
		{
			return new List<VideoResourceInfo>();
		}
		List<int> videoIds2 = new List<int>(videoIds);
		List<string> videoResPakByVideoIds = VideoResUpdate.Instance.GetVideoResPakByVideoIds(videoIds2, tier);
		videoResPakByVideoIds = FilterVideoPacksByGender(videoResPakByVideoIds, gender);
		Dictionary<string, VideoResourceInfo> videoMap = VideoResUpdate.Instance.GetVideoMap(tier);
		List<VideoResourceInfo> list = new List<VideoResourceInfo>();
		foreach (string item in videoResPakByVideoIds)
		{
			if (videoMap.TryGetValue(item, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	private VideoResPackageInfo? BuildVideoPackInfo(HashSet<int> videoIds, int gender, ETier tier = ETier.None)
	{
		List<VideoResourceInfo> videoResourceInfos = GetVideoResourceInfos(videoIds, gender, tier);
		if (videoResourceInfos.Count == 0)
		{
			return null;
		}
		return new VideoResPackageInfo(videoResourceInfos);
	}

	public HashSet<int> GetCoreVideoIds(ResourceSelectionContext context)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int activeQuestId in context.ActiveQuestIds)
		{
			HashSet<int> questRefVideo = GetQuestRefVideo(activeQuestId, context.Gender);
			foreach (int item in questRefVideo)
			{
				hashSet.Add(item);
			}
			if (questRefVideo.Count > 0)
			{
				LauncherLog.Instance.Info($"当前任务 {activeQuestId} 引用视频: {string.Join(",", questRefVideo)}", default(ReadOnlySpan<(string, object)>));
			}
		}
		List<int> list = EvaluateRecommendVideoQuestIds(context.FinishedQuests, out List<string> matchedConfigs);
		LauncherLog.Instance.Info("依据关键任务完成度推荐视频任务列表: " + ResourceUpdateUtils.FormatLogList(list), ("matchedConfigs", (object)ResourceUpdateUtils.FormatLogList(matchedConfigs)));
		foreach (int item2 in list)
		{
			if (context.FinishedQuests.Contains(item2))
			{
				continue;
			}
			foreach (int item3 in GetQuestRefVideo(item2, context.Gender))
			{
				hashSet.Add(item3);
			}
		}
		LauncherLog.Instance.Info("最终核心包视频列表: " + string.Join(",", hashSet), default(ReadOnlySpan<(string, object)>));
		return hashSet;
	}

	private List<int> EvaluateRecommendVideoQuestIds(HashSet<int> finishedQuests, out List<string> matchedConfigs)
	{
		List<int> list = new List<int>();
		matchedConfigs = new List<string>();
		foreach (RecommendPackRow item in PackSelectionTables.RecommendPackTableInstance.GetAll())
		{
			bool flag = true;
			foreach (int item2 in item.FinishQuest)
			{
				if (!finishedQuests.Contains(item2))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			bool flag2 = true;
			foreach (int item3 in item.UnfinishQuest)
			{
				if (finishedQuests.Contains(item3))
				{
					flag2 = false;
					break;
				}
			}
			if (!flag2)
			{
				continue;
			}
			if (item.VideoQuestId.Count > 0)
			{
				matchedConfigs.Add($"(Id={item.Id},FinishQuest={ResourceUpdateUtils.FormatLogList(item.FinishQuest)},UnfinishQuest={ResourceUpdateUtils.FormatLogList(item.UnfinishQuest)},VideoQuestId={ResourceUpdateUtils.FormatLogList(item.VideoQuestId)})");
			}
			foreach (int item4 in item.VideoQuestId)
			{
				list.Add(item4);
			}
		}
		return list;
	}

	private HashSet<int> GetQuestRefVideo(int questId, int gender)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (QuestRefCommonVideos.TryGetValue(questId, out List<int> value))
		{
			foreach (int item in value)
			{
				hashSet.Add(item);
			}
		}
		if ((gender == 1 || gender == -1) && QuestRefMaleVideos.TryGetValue(questId, out List<int> value2))
		{
			foreach (int item2 in value2)
			{
				hashSet.Add(item2);
			}
		}
		if ((gender == 0 || gender == -1) && QuestRefFemaleVideos.TryGetValue(questId, out List<int> value3))
		{
			foreach (int item3 in value3)
			{
				hashSet.Add(item3);
			}
		}
		return hashSet;
	}

	public override void Delete(IReadOnlyList<string> pakNames)
	{
		foreach (string pakName in pakNames)
		{
			VideoResourceInfo videoResourceInfo = (VideoResUpdate.Instance.VideoMap.TryGetValue(pakName, out VideoResourceInfo value) ? value : null);
			if (videoResourceInfo != null)
			{
				VideoResUpdate.Instance.DeleteSingle(videoResourceInfo);
			}
			else
			{
				LauncherLog.Instance.Warn("Optional package 卸载视频时未找到资源包信息: " + pakName, default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public override long GetLocalSize(IReadOnlyList<string> pakNames)
	{
		long num = 0L;
		foreach (string pakName in pakNames)
		{
			VideoResourceInfo videoResourceInfo = (VideoResUpdate.Instance.VideoMap.TryGetValue(pakName, out VideoResourceInfo value) ? value : null);
			if (videoResourceInfo != null)
			{
				long item = VideoResUpdate.Instance.AnalyzeSingle(videoResourceInfo).Item4;
				num += item;
			}
			else
			{
				LauncherLog.Instance.Warn("Optional package 获取视频资源大小时未找到资源包信息: " + pakName, default(ReadOnlySpan<(string, object)>));
			}
		}
		return num;
	}

	public void DeleteByVideoIds(HashSet<int> videoIds)
	{
		LauncherLog.Instance.Info("Optional package 按视频ID卸载, videoIds: " + string.Join(",", videoIds), default(ReadOnlySpan<(string, object)>));
		List<int> videoIds2 = new List<int>(videoIds);
		List<string> videoResPakByVideoIds = VideoResUpdate.Instance.GetVideoResPakByVideoIds(videoIds2);
		Delete(videoResPakByVideoIds);
	}

	public long GetLocalSizeByVideoIds(HashSet<int> videoIds)
	{
		List<int> videoIds2 = new List<int>(videoIds);
		List<string> videoResPakByVideoIds = VideoResUpdate.Instance.GetVideoResPakByVideoIds(videoIds2);
		long localSize = GetLocalSize(videoResPakByVideoIds);
		LauncherLog.Instance.Info($"Optional package 按视频ID获取本地大小, videoIds.count: {videoIds.Count}, size: {(double)localSize / 1048576.0} MB", default(ReadOnlySpan<(string, object)>));
		return localSize;
	}

	public List<string> FilterVideoPacksByGender(List<string> packs, int gender)
	{
		return gender switch
		{
			1 => packs.FindAll((string v) => !v.EndsWith("_0")), 
			0 => packs.FindAll((string v) => !v.EndsWith("_1")), 
			_ => packs, 
		};
	}

	public HashSet<int> GetUnusedVideos(HashSet<int> finishedQuests)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int finishedQuest in finishedQuests)
		{
			if (QuestRefCommonVideos.TryGetValue(finishedQuest, out List<int> value))
			{
				foreach (int item in value)
				{
					hashSet.Add(item);
				}
			}
			if (QuestRefMaleVideos.TryGetValue(finishedQuest, out List<int> value2))
			{
				foreach (int item2 in value2)
				{
					hashSet.Add(item2);
				}
			}
			if (!QuestRefFemaleVideos.TryGetValue(finishedQuest, out List<int> value3))
			{
				continue;
			}
			foreach (int item3 in value3)
			{
				hashSet.Add(item3);
			}
		}
		HashSet<int> unFinishedVideos = GetUnFinishedVideos(finishedQuests);
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (int item4 in hashSet)
		{
			if (!unFinishedVideos.Contains(item4))
			{
				hashSet2.Add(item4);
			}
		}
		LauncherLog.Instance.Info("不再需要的视频列表: " + string.Join(",", hashSet2), default(ReadOnlySpan<(string, object)>));
		return hashSet2;
	}

	public List<int> FilterVideoByFinishedQuest(IReadOnlyList<int> videoIds, HashSet<int> finishedQuests)
	{
		HashSet<int> unFinishedVideos = GetUnFinishedVideos(finishedQuests);
		List<int> list = new List<int>();
		foreach (int videoId in videoIds)
		{
			if (unFinishedVideos.Contains(videoId))
			{
				list.Add(videoId);
			}
		}
		return list;
	}

	private HashSet<int> GetUnFinishedVideos(HashSet<int>? finishedQuests = null)
	{
		HashSet<int> hashSet = finishedQuests ?? new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (KeyValuePair<int, List<int>> questRefCommonVideo in QuestRefCommonVideos)
		{
			if (hashSet.Contains(questRefCommonVideo.Key))
			{
				continue;
			}
			foreach (int item in questRefCommonVideo.Value)
			{
				hashSet2.Add(item);
			}
		}
		foreach (KeyValuePair<int, List<int>> questRefMaleVideo in QuestRefMaleVideos)
		{
			if (hashSet.Contains(questRefMaleVideo.Key))
			{
				continue;
			}
			foreach (int item2 in questRefMaleVideo.Value)
			{
				hashSet2.Add(item2);
			}
		}
		foreach (KeyValuePair<int, List<int>> questRefFemaleVideo in QuestRefFemaleVideos)
		{
			if (hashSet.Contains(questRefFemaleVideo.Key))
			{
				continue;
			}
			foreach (int item3 in questRefFemaleVideo.Value)
			{
				hashSet2.Add(item3);
			}
		}
		LauncherLog.Instance.Info("所有未完成任务引用视频列表: " + string.Join(",", hashSet2), default(ReadOnlySpan<(string, object)>));
		return hashSet2;
	}
}
