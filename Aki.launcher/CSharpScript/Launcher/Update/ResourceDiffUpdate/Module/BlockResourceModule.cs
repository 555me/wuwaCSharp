using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Define.SimpleTabel;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Module;

public class BlockResourceModule : BaseResourceModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnalysisBlockPackManifests_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<ResPackageInfo> resPackageInfos;

		private string _003Cname_003E5__2;

		private DiffUpdate _003CdiffUpdater_003E5__3;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0087;
				}
				bool flag;
				if (resPackageInfos.Count != 0)
				{
					UrlPrefixDownload downloader = new UrlPrefixDownload();
					ResourceUpdateViewAgent uiAgent = new ResourceUpdateViewAgent();
					ResourceDiffUpdateUiEvent resourceDiffUpdateUiEvent = new ResourceDiffUpdateUiEvent();
					resourceDiffUpdateUiEvent.InitEvent(uiAgent);
					_003Cname_003E5__2 = "OptionalResourceUpdater";
					UpdateReportEvent reportEvent = new UpdateReportEvent(_003Cname_003E5__2);
					_003CdiffUpdater_003E5__3 = new DiffUpdate(resPackageInfos, downloader, resourceDiffUpdateUiEvent, reportEvent, forceUpdate: true, EUpdateType.IndependentLang);
					flag = true;
					goto IL_0087;
				}
				LauncherLog.Instance.Info("No block package to analysis manifests.", default(ReadOnlySpan<(string, object)>));
				result = true;
				goto end_IL_0007;
				IL_0087:
				try
				{
					Awaiter<List<RequestFileInfo>> val2;
					Awaiter<bool> val;
					List<RequestFileInfo> result2;
					switch (num)
					{
					default:
						val2 = _003CdiffUpdater_003E5__3.HasContentOnRemote().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CAnalysisBlockPackManifests_003Ed__3>(ref val2, ref this);
							return;
						}
						goto IL_00f9;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f9;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0164;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0164:
						if (!val.GetResult())
						{
							LauncherLog.Instance.Info("DownloadManifests failed", ("Updater", (object)_003Cname_003E5__2));
						}
						val = _003CdiffUpdater_003E5__3.ResolveManifests().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAnalysisBlockPackManifests_003Ed__3>(ref val, ref this);
							return;
						}
						break;
						IL_00f9:
						result2 = val2.GetResult();
						val = _003CdiffUpdater_003E5__3.DownloadManifests(result2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAnalysisBlockPackManifests_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_0164;
					}
					flag = val.GetResult();
					if (!flag)
					{
						LauncherLog.Instance.Info("ResolveManifests failed", ("Updater", (object)_003Cname_003E5__2));
					}
				}
				catch (Exception error)
				{
					flag = false;
					LauncherLog.Instance.ErrorWithStack("analysis manifests exception.", error, ("Updater", (object)_003Cname_003E5__2));
				}
				result = flag;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cname_003E5__2 = null;
				_003CdiffUpdater_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cname_003E5__2 = null;
			_003CdiffUpdater_003E5__3 = null;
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
	private struct _003CPrepareManifests_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BlockResourceModule _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlockResourceModule blockResourceModule = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					List<ResPackageInfo> resPackageInfos = new List<ResPackageInfo>(ResPackageInfo.OptionalDownLoadInfo.Values);
					val = blockResourceModule.AnalysisBlockPackManifests(resPackageInfos).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareManifests_003Ed__1>(ref val, ref this);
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

	[AsyncStateMachine(typeof(_003CPrepareManifests_003Ed__1))]
	public override UniTask<bool> PrepareManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareManifests_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareManifests_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override PackClassification ClassifyPacks(ResourceSelectionContext context, ETier tier = ETier.None, bool forceMax = false)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		long num = 0L;
		foreach (KeyValuePair<string, ResPackageInfo> item5 in ResPackageInfo.OptionalDownLoadInfo)
		{
			string key = item5.Key;
			ResPackageInfo value = item5.Value;
			(List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) tuple = value.AnalyzeRequireFiles(bForceDownload: false, tier);
			List<RequireFileInfo> item = tuple.requireFiles;
			long item2 = tuple.allFileExpectSize;
			int item3 = tuple.allFileCount;
			long num2 = 0L;
			foreach (RequireFileInfo item6 in item)
			{
				num2 += item6.Size;
			}
			list.Add(value);
			num += num2;
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("地块资源包:", key);
			buffer[1] = ("needSize:", $"{num2 / 1048576} MB");
			buffer[2] = ("needSpace:", $"{item2 / 1048576} MB");
			buffer[3] = ("space.count", item3);
			buffer[4] = ("requires.count", item.Count);
			instance.Info("Optional package.", buffer);
		}
		if (forceMax)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("maxSize", $"{num / 1048576} MB");
			buffer2[1] = ("maxPacks.count", list.Count);
			instance2.Info("Optional package 地图资源大小(forceMax)", buffer2);
			return new PackClassification
			{
				MinPacks = list,
				MaxPacks = list,
				MinSize = num,
				MaxSize = num
			};
		}
		HashSet<int> coreBlockIds = GetCoreBlockIds(context);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (int item7 in coreBlockIds)
		{
			MapBlockInfoRow byId = PackSelectionTables.MapBlockInfoTableInstance.GetById(item7);
			if (byId != null)
			{
				hashSet.Add(byId.PackName);
				continue;
			}
			LauncherLog.Instance.Warn($"Optional package 地块ID不存在: {item7}", default(ReadOnlySpan<(string, object)>));
		}
		LauncherLog.Instance.Info("Optional package 核心包PackName列表: " + string.Join(",", hashSet), default(ReadOnlySpan<(string, object)>));
		List<ResPackageInfo> list2 = new List<ResPackageInfo>();
		long num3 = 0L;
		foreach (KeyValuePair<string, ResPackageInfo> item8 in ResPackageInfo.OptionalDownLoadInfo)
		{
			string key2 = item8.Key;
			ResPackageInfo value2 = item8.Value;
			List<RequireFileInfo> item4 = value2.AnalyzeRequireFiles(bForceDownload: false, tier).requireFiles;
			long num4 = 0L;
			foreach (RequireFileInfo item9 in item4)
			{
				num4 += item9.Size;
			}
			if (hashSet.Contains(key2))
			{
				list2.Add(value2);
				num3 += num4;
			}
			else if (value2.ResourceVersionInfo.RecordVersion != null && value2.ResourceVersionInfo.RecordVersion != "")
			{
				list2.Add(value2);
				num3 += num4;
				LauncherLog.Instance.Info("Optional package 已经下载过的地块资源包 " + key2 + ", 会自动参与更新.", default(ReadOnlySpan<(string, object)>));
			}
		}
		LauncherLog instance3 = LauncherLog.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("minSize", $"{num3 / 1048576} MB");
		buffer3[1] = ("maxSize", $"{num / 1048576} MB");
		buffer3[2] = ("minPacks.count", list2.Count);
		buffer3[3] = ("maxPacks.count", list.Count);
		instance3.Info("Optional package 地图资源大小", buffer3);
		return new PackClassification
		{
			MinPacks = list2,
			MaxPacks = list,
			MinSize = num3,
			MaxSize = num
		};
	}

	[AsyncStateMachine(typeof(_003CAnalysisBlockPackManifests_003Ed__3))]
	private UniTask<bool> AnalysisBlockPackManifests(List<ResPackageInfo> resPackageInfos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAnalysisBlockPackManifests_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.resPackageInfos = resPackageInfos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnalysisBlockPackManifests_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public HashSet<int> GetCoreBlockIds(ResourceSelectionContext context)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int loginBlockId in GetLoginBlockIds(context))
		{
			hashSet.Add(loginBlockId);
		}
		foreach (int forceDownloadBlockId in GetForceDownloadBlockIds())
		{
			hashSet.Add(forceDownloadBlockId);
		}
		foreach (int recommendBlockId in GetRecommendBlockIds(context))
		{
			hashSet.Add(recommendBlockId);
		}
		LauncherLog.Instance.Info("最终核心包地块列表: " + string.Join(",", hashSet), default(ReadOnlySpan<(string, object)>));
		return hashSet;
	}

	private HashSet<int> GetLoginBlockIds(ResourceSelectionContext context)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ResourcePackagePositionData position in context.Positions)
		{
			int mapBlockFromPosition = GetMapBlockFromPosition(position.instanceId, position.x, position.y);
			if (mapBlockFromPosition >= 0)
			{
				hashSet.Add(mapBlockFromPosition);
				LauncherLog.Instance.Info($"登陆位置 instanceId:{position.instanceId} {position.x},{position.y} 依赖地块: {mapBlockFromPosition}", default(ReadOnlySpan<(string, object)>));
			}
			DungeonPackInfoRow byId = PackSelectionTables.DungeonPackInfoTableInstance.GetById(position.instanceId);
			if (byId == null || byId.ReachableBlockIds.Count <= 0)
			{
				continue;
			}
			foreach (int reachableBlockId in byId.ReachableBlockIds)
			{
				hashSet.Add(reachableBlockId);
			}
			LauncherLog.Instance.Info($"登陆位置 instanceId:{position.instanceId} 副本可达地块: {string.Join(",", byId.ReachableBlockIds)}", default(ReadOnlySpan<(string, object)>));
		}
		foreach (int currentBlockId in context.CurrentBlockIds)
		{
			hashSet.Add(currentBlockId);
			LauncherLog.Instance.Info($"登陆依赖地块: {currentBlockId}", default(ReadOnlySpan<(string, object)>));
		}
		foreach (int activeQuestId in context.ActiveQuestIds)
		{
			QuestRefMapBlockRow byId2 = PackSelectionTables.QuestRefMapBlockTableInstance.GetById(activeQuestId);
			if (byId2 == null)
			{
				continue;
			}
			foreach (int item in byId2.MapBlockId)
			{
				hashSet.Add(item);
			}
			LauncherLog.Instance.Info($"任务 {activeQuestId} 依赖地块: {string.Join(",", byId2.MapBlockId)}", default(ReadOnlySpan<(string, object)>));
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		List<DownLoadSubPackageRow> all = PackSelectionTables.DownLoadSubPackageTableInstance.GetAll();
		Dictionary<int, DownLoadSubPackageRow> dictionary = new Dictionary<int, DownLoadSubPackageRow>();
		foreach (DownLoadSubPackageRow item2 in all)
		{
			foreach (int item3 in item2.Area)
			{
				dictionary[item3] = item2;
			}
		}
		foreach (int item4 in hashSet)
		{
			if (dictionary.TryGetValue(item4, out var value))
			{
				foreach (int item5 in value.Area)
				{
					hashSet2.Add(item5);
				}
				LauncherLog.Instance.Info($"地块 {item4} 属于地块组 {string.Join(",", value.Area)}", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				hashSet2.Add(item4);
			}
		}
		LauncherLog.Instance.Info("依据登陆数据进核心包地块: " + string.Join(",", hashSet2), default(ReadOnlySpan<(string, object)>));
		return hashSet2;
	}

	private HashSet<int> GetForceDownloadBlockIds()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DownLoadSubPackageRow item in PackSelectionTables.DownLoadSubPackageTableInstance.GetAll())
		{
			if (!item.BelongKey)
			{
				continue;
			}
			LauncherLog.Instance.Info("下载条目配置强制进核心包地块: " + string.Join(",", item.Area), default(ReadOnlySpan<(string, object)>));
			foreach (int item2 in item.Area)
			{
				hashSet.Add(item2);
			}
		}
		return hashSet;
	}

	private HashSet<int> GetRecommendBlockIds(ResourceSelectionContext context)
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<int> list = EvaluateRecommendSubPackageIds(context.FinishedQuests, out List<string> matchedConfigs);
		List<string> list2 = new List<string>();
		foreach (int item in list)
		{
			DownLoadSubPackageRow byId = PackSelectionTables.DownLoadSubPackageTableInstance.GetById(item);
			if (byId == null)
			{
				LauncherLog.Instance.Warn($"关键任务完成度配置中资源包ID不存在: {item}", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			list2.Add($"{item}->{ResourceUpdateUtils.FormatLogList(byId.Area)}");
			foreach (int item2 in byId.Area)
			{
				hashSet.Add(item2);
			}
		}
		LauncherLog instance = LauncherLog.Instance;
		string message = "依据关键任务完成度进核心包地块: " + ResourceUpdateUtils.FormatLogList(hashSet);
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("matchedConfigs", ResourceUpdateUtils.FormatLogList(matchedConfigs));
		buffer[1] = ("SourceToArea", ResourceUpdateUtils.FormatLogList(list2));
		instance.Info(message, buffer);
		return hashSet;
	}

	private List<int> EvaluateRecommendSubPackageIds(HashSet<int> finishedQuests, out List<string> matchedConfigs)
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
			if (item.Source.Count > 0)
			{
				matchedConfigs.Add($"(Id={item.Id},FinishQuest={ResourceUpdateUtils.FormatLogList(item.FinishQuest)},UnfinishQuest={ResourceUpdateUtils.FormatLogList(item.UnfinishQuest)},Source={ResourceUpdateUtils.FormatLogList(item.Source)})");
			}
			foreach (int item4 in item.Source)
			{
				list.Add(item4);
			}
		}
		return list;
	}

	public int GetMapBlockFromPosition(int mapId, double x, double y)
	{
		List<MapBlockInfoRow> all = PackSelectionTables.MapBlockInfoTableInstance.GetAll();
		List<MapBlockInfoRow> list = new List<MapBlockInfoRow>();
		foreach (MapBlockInfoRow item in all)
		{
			if (item.MapId == mapId)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			DungeonPackInfoRow byId = PackSelectionTables.DungeonPackInfoTableInstance.GetById(mapId);
			if (byId != null && byId.OwnerBlockIds.Count == 1)
			{
				int num = byId.OwnerBlockIds[0];
				LauncherLog.Instance.Info($"MapId {mapId} 为副本，所在地块ID: {num}", default(ReadOnlySpan<(string, object)>));
				return num;
			}
			LauncherLog.Instance.Warn($"No map block info found for MapId: {mapId}", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		int result = -1;
		foreach (MapBlockInfoRow item2 in list)
		{
			List<Vector2D> regionBoxes = item2.RegionBoxes;
			if (regionBoxes.Count == 0)
			{
				result = item2.BlockId;
				continue;
			}
			for (int i = 0; i < regionBoxes.Count; i += 2)
			{
				Vector2D vector2D = regionBoxes[i];
				Vector2D vector2D2 = regionBoxes[i + 1];
				if (x >= (double)vector2D.X && x <= (double)vector2D2.X && y >= (double)vector2D.Y && y <= (double)vector2D2.Y)
				{
					return item2.BlockId;
				}
			}
		}
		return result;
	}

	public override void Delete(IReadOnlyList<string> pakNames)
	{
		Delete(pakNames, RemoteInfo.Instance.ActiveTier);
	}

	public void Delete(IReadOnlyList<string> pakNames, ETier tier)
	{
		if (tier == ETier.None && RemoteInfo.Instance.IsResourceQualityTierEnabled())
		{
			LauncherLog.Instance.Error("Optional package 删除地块资源时无法确定目标档位", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DegradeToMinPack(tier);
		foreach (string pakName in pakNames)
		{
			ResPackageInfo resPackageInfo = (ResPackageInfo.OptionalDownLoadInfo.TryGetValue(pakName, out ResPackageInfo value) ? value : null);
			if (resPackageInfo != null)
			{
				resPackageInfo.DeleteLocalFiles();
				resPackageInfo.ClearRecord();
				ResPackageInfo tierPackageInfo = resPackageInfo.GetTierPackageInfo(tier);
				if (tierPackageInfo != null)
				{
					tierPackageInfo.DeleteLocalFiles();
					tierPackageInfo.ClearRecord();
				}
			}
			else
			{
				LauncherLog.Instance.Warn("Optional package 卸载地块时未找到资源包信息: " + pakName, default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public override long GetLocalSize(IReadOnlyList<string> pakNames)
	{
		return GetLocalSize(pakNames, RemoteInfo.Instance.ActiveTier);
	}

	public long GetLocalSize(IReadOnlyList<string> pakNames, ETier tier)
	{
		if (tier == ETier.None && RemoteInfo.Instance.IsResourceQualityTierEnabled())
		{
			LauncherLog.Instance.Error("Optional package 获取地块资源大小时无法确定目标档位", default(ReadOnlySpan<(string, object)>));
			return 0L;
		}
		long num = 0L;
		foreach (string pakName in pakNames)
		{
			ResPackageInfo resPackageInfo = (ResPackageInfo.OptionalDownLoadInfo.TryGetValue(pakName, out ResPackageInfo value) ? value : null);
			if (resPackageInfo != null)
			{
				long item = resPackageInfo.AnalyzeRequireFiles(bForceDownload: false, tier).allFileSavedSize;
				num += item;
			}
			else
			{
				LauncherLog.Instance.Warn("Optional package 获取地块资源大小时未找到资源包信息: " + pakName, default(ReadOnlySpan<(string, object)>));
			}
		}
		return num;
	}

	public string? GetBlockPackName(int blockId)
	{
		MapBlockInfoRow byId = PackSelectionTables.MapBlockInfoTableInstance.GetById(blockId);
		if (byId != null)
		{
			return byId.PackName;
		}
		LauncherLog.Instance.Warn($"Optional package 获取地块资源包时未找到地块信息: {blockId}", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public bool IsAllBlockResourceDownloaded()
	{
		foreach (ResPackageInfo value in ResPackageInfo.OptionalDownLoadInfo.Values)
		{
			if (!value.IsCompleteDownload())
			{
				return false;
			}
			ResPackageInfo tierPackageInfo = value.GetTierPackageInfo(RemoteInfo.Instance.ActiveTier);
			if (tierPackageInfo != null && !tierPackageInfo.IsCompleteDownload())
			{
				return false;
			}
		}
		return true;
	}
}
