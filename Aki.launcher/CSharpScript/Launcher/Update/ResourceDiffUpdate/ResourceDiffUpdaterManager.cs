using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Module;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate;

public class ResourceDiffUpdaterManager : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyDecision_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager viewMgr;

		public ResourceDiffUpdaterManager _003C_003E4__this;

		public DiffUpdate diffUpdate;

		private bool _003CneedSpaceCheck_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Expected Obj, but got Unknown
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected Obj, but got Unknown
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdaterManager resourceDiffUpdaterManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask task;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0360;
					}
					_003CneedSpaceCheck_003E5__2 = false;
					bool flag = CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsOnlyPlatform();
					EResUpdateType eResUpdateType = (flag ? LauncherPackageStateLib.GetPcPackageType(RemoteInfo.Instance.ActiveTier) : LauncherPackageStateLib.GetSavedPackageType(RemoteInfo.Instance.ActiveTier));
					ETier? targetResourceQualityTier = HotFixManager.GetTargetResourceQualityTier();
					if ((!RemoteInfo.Instance.IsResourceQualityTierEnabled() || (RemoteInfo.Instance.ActiveTier != ETier.None && (!targetResourceQualityTier.HasValue || targetResourceQualityTier.Value == RemoteInfo.Instance.ActiveTier))) && eResUpdateType != EResUpdateType.NotSet)
					{
						resourceDiffUpdaterManager.ResUpdateState = ((eResUpdateType == EResUpdateType.Max) ? EResUpdateType.Max : EResUpdateType.Min);
						LauncherLog.Instance.Info(flag ? $"Optional package 使用PC包体类型: {resourceDiffUpdaterManager.ResUpdateState}" : $"Optional package 使用玩家上次选择的包体类型: {resourceDiffUpdaterManager.ResUpdateState}", default(ReadOnlySpan<(string, object)>));
						_003CneedSpaceCheck_003E5__2 = true;
						goto IL_021b;
					}
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					HotFixManager.DownLoadViewChosePromise = tcs;
					HotFixManager.DownLoadViewChoseDoneCallBack = () =>
					{
						tcs.TrySetResult();
					};
					viewMgr.SetDownLoadActive(value: true);
					task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyDecision_003Ed__24>(ref val, ref this);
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
				resourceDiffUpdaterManager.ResUpdateState = HotFixManager.ResDownLoadType;
				resourceDiffUpdaterManager.UserChoose = 1;
				LauncherLog.Instance.Info($"Optional package 用户选择下载类型: {resourceDiffUpdaterManager.ResUpdateState}", default(ReadOnlySpan<(string, object)>));
				resourceDiffUpdaterManager.RecordUserSelection();
				goto IL_021b;
				IL_0360:
				val.GetResult();
				LauncherLog.Instance.Info("Optional package 剩余空间已满足，继续进入热更下载", default(ReadOnlySpan<(string, object)>));
				goto IL_0380;
				IL_021b:
				resourceDiffUpdaterManager.DeleteLegacyVideoDirForTierPlatform();
				resourceDiffUpdaterManager.ClearNonCurrentTierResourcesOnMobile();
				resourceDiffUpdaterManager.ReportInitialResDownloadState(successDownload: false, bStart: true);
				if (_003CneedSpaceCheck_003E5__2)
				{
					long num2 = (HotFixManager.NeedDownLoadByte = resourceDiffUpdaterManager.GetResSize(resourceDiffUpdaterManager.ResUpdateState));
					long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
					if (freeSpace < num2)
					{
						LauncherLog.Instance.Info($"Optional package 剩余空间不足, 需要: {num2} bytes, 剩余: {freeSpace} bytes", default(ReadOnlySpan<(string, object)>));
						UniTaskCompletionSource fcsTcs = new UniTaskCompletionSource();
						HotFixManager.FreeSpaceCheckPromise = fcsTcs;
						HotFixManager.FreeSpaceCheckDoneCallBack = () =>
						{
							fcsTcs.TrySetResult();
						};
						viewMgr.SetFreeSpaceTipsPopActive(value: true);
						task = fcsTcs.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyDecision_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0360;
					}
				}
				goto IL_0380;
				IL_0380:
				switch (resourceDiffUpdaterManager.ResUpdateState)
				{
				case EResUpdateType.Max:
					diffUpdate.AppendResPackageInfo(resourceDiffUpdaterManager.CurrentDecision.MaxPacks);
					resourceDiffUpdaterManager.LogEffectiveResourceSelection();
					break;
				case EResUpdateType.Min:
					diffUpdate.AppendResPackageInfo(resourceDiffUpdaterManager.CurrentDecision.MinPacks);
					resourceDiffUpdaterManager.LogEffectiveResourceSelection();
					break;
				default:
					LauncherLog.Instance.Error($"Optional package 未知下载选项: {resourceDiffUpdaterManager.ResUpdateState}", default(ReadOnlySpan<(string, object)>));
					break;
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
	private struct _003CCheckOptionalPacks_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResourceDiffUpdaterManager _003C_003E4__this;

		public DiffUpdate diffUpdate;

		public HotFixManager viewMgr;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdaterManager resourceDiffUpdaterManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033a;
				}
				resourceDiffUpdaterManager.UpdatePlayerInfoFromHttpData();
				LauncherLog.Instance.Info("Optional package CheckOptionalPacks开始", default(ReadOnlySpan<(string, object)>));
				resourceDiffUpdaterManager.TraceId = new Random().Next(0, 1000000);
				resourceDiffUpdaterManager.UserChoose = 2;
				resourceDiffUpdaterManager.StartTime = (long)DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalMilliseconds;
				IResourceTypeModule[] modules = new IResourceTypeModule[3] { resourceDiffUpdaterManager.BlockModule, resourceDiffUpdaterManager.VideoModule, resourceDiffUpdaterManager.VoiceModule };
				resourceDiffUpdaterManager.CurrentDiffUpdate = diffUpdate;
				if (resourceDiffUpdaterManager.IsGrayBoxHit() && HotFixManager.LaunchSubPackageHttpData != null)
				{
					if (RemoteInfo.Instance.IsResourceQualityTierEnabled() && RemoteInfo.Instance.ActiveTier == ETier.None)
					{
						List<ETier> deviceSupportTiers = LauncherDeviceTierLib.GetDeviceSupportTiers();
						if (deviceSupportTiers.Count == 1)
						{
							ETier activeTier = LauncherDeviceTierLib.GetActiveTier();
							if (activeTier != ETier.None && !deviceSupportTiers.Contains(activeTier))
							{
								HotFixManager.SelectResourceQualityTier = deviceSupportTiers[0];
								LauncherLog.Instance.Info("Optional package 本地档位不受支持, 打开界面重新选择", ("localTier", (object)LauncherDeviceTierLib.TierToLabel(activeTier)));
							}
							else
							{
								RemoteInfo.Instance.ActiveTier = deviceSupportTiers[0];
								LauncherLog.Instance.Info("Optional package 可用画质仅一级, 直接采用: " + LauncherDeviceTierLib.TierToLabel(deviceSupportTiers[0]), default(ReadOnlySpan<(string, object)>));
							}
						}
					}
					resourceDiffUpdaterManager.UpdateDecision();
					UniTask val2 = resourceDiffUpdaterManager.ApplyDecision(diffUpdate, viewMgr);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckOptionalPacks_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_033a;
				}
				if (RemoteInfo.Instance.IsResourceQualityTierEnabled() && RemoteInfo.Instance.ActiveTier == ETier.None)
				{
					RemoteInfo.Instance.ActiveTier = LauncherDeviceTierLib.GetHighestSupportTier();
				}
				resourceDiffUpdaterManager.DeleteLegacyVideoDirForTierPlatform();
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("GrayBoxHit", $"{resourceDiffUpdaterManager.IsGrayBoxHit()}");
				buffer[1] = ("HttpDataUndefined", $"{HotFixManager.LaunchSubPackageHttpData == null}");
				buffer[2] = ("档位", LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier));
				instance.Info("Optional package 不满足下载条件, 直接全量下载.;", buffer);
				long num2 = (resourceDiffUpdaterManager.BaseReqFileSize = diffUpdate.CalcNeedSizeInfo(RemoteInfo.Instance.ActiveTier).Item5);
				SelectionDecision selectionDecision = (resourceDiffUpdaterManager.CurrentDecision = OptionalPackSelector.SelectMax(modules, resourceDiffUpdaterManager.Context, RemoteInfo.Instance.ActiveTier));
				resourceDiffUpdaterManager.ResUpdateState = EResUpdateType.Max;
				resourceDiffUpdaterManager.SetResSize(EResUpdateType.Max, selectionDecision.MaxSize + num2);
				diffUpdate.AppendResPackageInfo(selectionDecision.MaxPacks);
				resourceDiffUpdaterManager.LogEffectiveResourceSelection();
				goto end_IL_000e;
				IL_033a:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResourceDiffUpdaterManager _003C_003E4__this;

		private IResourceTypeModule[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdaterManager resourceDiffUpdaterManager = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					IResourceTypeModule[] array = new IResourceTypeModule[3] { resourceDiffUpdaterManager.BlockModule, resourceDiffUpdaterManager.VideoModule, resourceDiffUpdaterManager.VoiceModule };
					_003C_003E7__wrap1 = array;
					_003C_003E7__wrap2 = 0;
					goto IL_00ba;
				}
				Awaiter<bool> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a4;
				IL_00a4:
				val.GetResult();
				_003C_003E7__wrap2++;
				goto IL_00ba;
				IL_00ba:
				if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
				{
					val = _003C_003E7__wrap1[_003C_003E7__wrap2].PrepareManifests().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInit_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				_003C_003E7__wrap1 = null;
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

	private const string OPTIONAL_RESOURCE_DOWNLOAD_GRAY_BOX = "OptionalResourceDownloadGrayBox";

	private const long MB_SIZE = 1048576L;

	public readonly BlockResourceModule BlockModule = new BlockResourceModule();

	public readonly VideoResourceModule VideoModule = new VideoResourceModule();

	public readonly VoiceResourceModule VoiceModule = new VoiceResourceModule();

	private readonly Dictionary<ETier, Dictionary<EResUpdateType, long>> ResourceSizeMap = new Dictionary<ETier, Dictionary<EResUpdateType, long>>();

	private SelectionDecision? CurrentDecision;

	private long BaseReqFileSize;

	private DiffUpdate? CurrentDiffUpdate;

	public EResUpdateType ResUpdateState;

	public int TraceId = -1;

	public long StartTime = -1L;

	private int UserChoose = 2;

	public readonly ResourceSelectionContext Context = new ResourceSelectionContext();

	private static ResourceDiffUpdaterManager? _instance;

	public static ResourceDiffUpdaterManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ResourceDiffUpdaterManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void UpdatePlayerInfoFromHttpData(SubPackageHttpData? httpData = null, string? uid = null)
	{
		if (httpData == null)
		{
			httpData = HotFixManager.LaunchSubPackageHttpData;
		}
		if (uid == null)
		{
			FLoginStruct? loginData = HotFixManager.LoginData;
			uid = ((loginData != null) ? loginData.Uid : null);
		}
		Context.ActiveQuestIds = httpData?.NeedConfirmQuestIdSet ?? new List<int>();
		Context.CurrentBlockIds = httpData?.CurrentBlockIdSet ?? new List<int>();
		Context.Gender = httpData?.Sex ?? (-1);
		Context.Positions = httpData?.Positions ?? new List<ResourcePackagePositionData>();
		InitFinishedQuests(uid, httpData?.Mp4FinishQuestFlag, httpData?.FinishQuestIdSet);
	}

	public void MergeRecallQuests(int? curRecallId)
	{
		if (!curRecallId.HasValue || curRecallId == 0)
		{
			return;
		}
		RecallConfigRow byId = PackSelectionTables.RecallConfigTableInstance.GetById(curRecallId.Value);
		if (byId == null)
		{
			LauncherLog.Instance.Warn("Optional package 回顾配置缺失", ("curRecallId", (object)curRecallId));
			return;
		}
		foreach (int questId in byId.QuestIds)
		{
			if (!Context.ActiveQuestIds.Contains(questId))
			{
				Context.ActiveQuestIds.Add(questId);
			}
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("curRecallId", curRecallId);
		buffer[1] = ("recallQuestIds", string.Join(",", byId.QuestIds));
		instance.Info("Optional package 回顾任务并入核心包", buffer);
	}

	public void InitFinishedQuests(string? sdkUid, List<uint>? mp4FinishQuestFlag, List<int>? finishQuestIdSet)
	{
		Context.FinishedQuests.Clear();
		if (sdkUid == null)
		{
			LauncherLog.Instance.Warn("Optional package 用户SDK Uid未定义, 无法初始化已完成任务列表", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string item = ((mp4FinishQuestFlag != null) ? "HTTP位图" : "本地缓存");
		string item2 = "未使用";
		if (mp4FinishQuestFlag != null)
		{
			foreach (int item3 in ResourceUpdateUtils.ParseMp4FinishQuestFlagToSet(mp4FinishQuestFlag))
			{
				RefResourceQuestListRow byId = PackSelectionTables.RefResourceQuestListTableInstance.GetById(item3);
				if (byId != null && byId.HasRefResource == 1)
				{
					Context.FinishedQuests.Add(byId.QuestId);
				}
			}
		}
		else
		{
			Dictionary<string, HashSet<int>> global = LauncherStorageLib.Instance.GetGlobal<Dictionary<string, HashSet<int>>>(ELauncherStorageGlobalKey.UserFinishedQuests);
			item2 = ((global == null) ? "不存在" : "未命中UID");
			if (global != null && global.ContainsKey(sdkUid))
			{
				item2 = "命中UID";
				foreach (int item4 in global[sdkUid])
				{
					Context.FinishedQuests.Add(item4);
				}
			}
		}
		foreach (int item5 in finishQuestIdSet ?? new List<int>())
		{
			Context.FinishedQuests.Add(item5);
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("sdkUid", sdkUid);
		buffer[1] = ("source", item);
		buffer[2] = ("cacheState", item2);
		buffer[3] = ("FinishQuestIdSet", ResourceUpdateUtils.FormatLogList(finishQuestIdSet));
		buffer[4] = ("FinishedQuests", ResourceUpdateUtils.FormatLogList(Context.FinishedQuests));
		instance.Info("Optional package 用户已完成任务列表", buffer);
	}

	public void AddCurQuest(int questId)
	{
		if (!Context.ActiveQuestIds.Contains(questId))
		{
			Context.ActiveQuestIds.Add(questId);
		}
	}

	public void UpdateFinishedQuests(List<int> quests)
	{
		LauncherLog.Instance.Info("Optional package 更新已完成任务列表: " + string.Join(",", quests), default(ReadOnlySpan<(string, object)>));
		Context.FinishedQuests.Clear();
		foreach (int quest in quests)
		{
			Context.FinishedQuests.Add(quest);
		}
	}

	public void AddFinishedQuest(int questId)
	{
		Context.FinishedQuests.Add(questId);
	}

	public void UpdateCurrentBlockIds(List<int> blockIds)
	{
		LauncherLog.Instance.Info("Optional package 更新当前地块列表: " + string.Join(",", blockIds), default(ReadOnlySpan<(string, object)>));
		Context.CurrentBlockIds = blockIds;
	}

	public void UpdatePositions(int instanceId, double x, double y, double z)
	{
		ResourcePackagePositionData resourcePackagePositionData = new ResourcePackagePositionData();
		resourcePackagePositionData.instanceId = instanceId;
		resourcePackagePositionData.x = x;
		resourcePackagePositionData.y = y;
		resourcePackagePositionData.z = z;
		Context.Positions = new List<ResourcePackagePositionData> { resourcePackagePositionData };
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__22))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckOptionalPacks_003Ed__23))]
	public UniTask CheckOptionalPacks(DiffUpdate diffUpdate, HotFixManager viewMgr)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckOptionalPacks_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.diffUpdate = diffUpdate;
		obj.viewMgr = viewMgr;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckOptionalPacks_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyDecision_003Ed__24))]
	private UniTask ApplyDecision(DiffUpdate diffUpdate, HotFixManager viewMgr)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyDecision_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.diffUpdate = diffUpdate;
		obj.viewMgr = viewMgr;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyDecision_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LogEffectiveResourceSelection()
	{
		string item = ((RemoteInfo.Instance.ActiveTier == ETier.None) ? "未分级" : LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier));
		string item2;
		if (ResUpdateState == EResUpdateType.Max)
		{
			item2 = "全量包";
		}
		else
		{
			item2 = ((ResUpdateState == EResUpdateType.Min) ? "精简包" : "未设置");
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("资源等级", item);
		buffer[1] = ("包体类型", item2);
		instance.Info("Optional package 本次流程生效的资源配置", buffer);
	}

	private void DeleteLegacyVideoDirForTierPlatform()
	{
		if (RemoteInfo.Instance.IsResourceQualityTierEnabled() && RemoteInfo.Instance.ActiveTier != ETier.None)
		{
			VideoResUpdate.Instance.DeleteLegacyVideoDir();
		}
	}

	private void ClearNonCurrentTierResourcesOnMobile()
	{
		ETier activeTier = RemoteInfo.Instance.ActiveTier;
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform() || !RemoteInfo.Instance.IsResourceQualityTierEnabled() || activeTier == ETier.None)
		{
			return;
		}
		LauncherLog.Instance.Info("Optional package 清理移动端非当前档位资源", ("activeTier", (object)LauncherDeviceTierLib.TierToLabel(activeTier)));
		foreach (ResPackageInfo allTierableBaseInfo in ResPackageInfo.GetAllTierableBaseInfos())
		{
			ResPackageInfo tierPackageInfo = allTierableBaseInfo.GetTierPackageInfo(activeTier);
			foreach (ResPackageInfo allTierPackageInfo in allTierableBaseInfo.GetAllTierPackageInfos())
			{
				if (allTierPackageInfo != tierPackageInfo)
				{
					allTierPackageInfo.ClearRecord();
					allTierPackageInfo.DeleteTierLocalFiles();
				}
			}
		}
		ETier[] array = new ETier[3]
		{
			ETier.SD,
			ETier.HD,
			ETier.UHD
		};
		foreach (ETier eTier in array)
		{
			if (eTier != activeTier)
			{
				VideoResUpdate.Instance.DeleteTierVideoDir(eTier);
			}
		}
	}

	public void UpdateDecision()
	{
		IResourceTypeModule[] modules = new IResourceTypeModule[3] { BlockModule, VideoModule, VoiceModule };
		ETier activeTier = RemoteInfo.Instance.ActiveTier;
		SelectionDecision selectionDecision = (CurrentDecision = OptionalPackSelector.Select(modules, Context, activeTier));
		if (CurrentDiffUpdate != null)
		{
			long item = CurrentDiffUpdate.CalcNeedSizeInfo(activeTier).Item5;
			BaseReqFileSize = item;
		}
		long num = selectionDecision.MinSize + BaseReqFileSize;
		long num2 = selectionDecision.MaxSize + BaseReqFileSize;
		SetResSize(EResUpdateType.Max, num2, activeTier);
		SetResSize(EResUpdateType.Min, num, activeTier);
		LauncherLog.Instance.Info($"Optional package 分包计算完成: 档位: {((LauncherDeviceTierLib.TierToLabel(activeTier) != "") ? LauncherDeviceTierLib.TierToLabel(activeTier) : "(默认)")}, 全量包大小: {num2 / 1048576:F2} MB, 精简包大小: {num / 1048576:F2} MB", default(ReadOnlySpan<(string, object)>));
	}

	public void SwitchResTier(ETier? tier = null)
	{
		if (tier.HasValue)
		{
			if (tier == RemoteInfo.Instance.ActiveTier)
			{
				return;
			}
			if (!RemoteInfo.Instance.IsResourceQualityTierEnabled())
			{
				LauncherLog.Instance.Warn("Optional package 分级开关未开启, 忽略切换画质档位请求", default(ReadOnlySpan<(string, object)>));
				return;
			}
			LauncherLog.Instance.Info("Optional package 切换画质档位: " + LauncherDeviceTierLib.TierToLabel(tier.Value), default(ReadOnlySpan<(string, object)>));
			RemoteInfo.Instance.ActiveTier = tier.Value;
		}
		UpdateDecision();
	}

	public bool IsGrayBoxHit()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			LauncherLog.Instance.Info("云游戏不开启分包", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!UKuroLauncherLibrary.NeedHotPatch())
		{
			LauncherLog.Instance.Info("Hot patch not needed, skipping optional package gray box check", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		EResUpdateType eResUpdateType = (CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsOnlyPlatform() ? LauncherPackageStateLib.GetCommandLinePackageType() : EResUpdateType.NotSet);
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsOnlyPlatform() && eResUpdateType == EResUpdateType.NotSet)
		{
			LauncherLog.Instance.Info("Windows平台未获取到包体类型命令行参数,分包关闭", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		bool flag = UKuroLauncherLibrary.IsEnableOptionalPackage();
		LauncherLog.Instance.Info($"PlatformType : {CSharpScript.Launcher.Platform.Platform.Instance.Type}, EnableOptionalPackage: {flag}", default(ReadOnlySpan<(string, object)>));
		if (flag)
		{
			if (UKuroStaticLibrary.IsModuleLoaded("KuroSDK") && BaseConfigController.Instance.GetPublicValue("UseSDK") == "1")
			{
				return BaseConfigController.Instance.CheckGrayBoxHitByDeviceId("OptionalResourceDownloadGrayBox", UKuroSDKManager.GetBasicInfo().DeviceId);
			}
			LauncherLog.Instance.Info("Optional package 灰度检查: SDK未启用, 灰度命中", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		LauncherLog.Instance.Info("Optional package not enabled, skipping gray box check", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	public void RecordUserSelection()
	{
		LauncherPackageStateLib.SetSavedPackageType(RemoteInfo.Instance.ActiveTier, ResUpdateState);
		LauncherLog.Instance.Info($"Optional package 记录玩家选择的包体类型: {ResUpdateState}", default(ReadOnlySpan<(string, object)>));
		if (RemoteInfo.Instance.IsResourceQualityTierEnabled())
		{
			if (CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsOnlyPlatform() && !LauncherPackageStateLib.SetPackageType(RemoteInfo.Instance.ActiveTier, ResUpdateState))
			{
				LauncherLog.Instance.Error($"Optional package 同步启动器包体类型失败: {ResUpdateState}", default(ReadOnlySpan<(string, object)>));
			}
			ETier eTier = ((RemoteInfo.Instance.ActiveTier != ETier.None) ? RemoteInfo.Instance.ActiveTier : LauncherDeviceTierLib.GetRecommendedTier());
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.ResourceQualityTier, eTier);
			LauncherLog.Instance.Info("Optional package 记录玩家选择的画质档位: " + LauncherDeviceTierLib.TierToLabel(eTier), default(ReadOnlySpan<(string, object)>));
		}
	}

	private ETier ResolveTierKey(ETier? tier = null)
	{
		return tier ?? RemoteInfo.Instance.ActiveTier;
	}

	private void SetResSize(EResUpdateType resType, long size, ETier? tier = null)
	{
		ETier key = ResolveTierKey(tier);
		if (!ResourceSizeMap.TryGetValue(key, out Dictionary<EResUpdateType, long> value))
		{
			value = new Dictionary<EResUpdateType, long>();
			ResourceSizeMap[key] = value;
		}
		value[resType] = size;
	}

	public long GetResSize(EResUpdateType resType, ETier? tier = null)
	{
		ETier key = ResolveTierKey(tier);
		if (!ResourceSizeMap.TryGetValue(key, out Dictionary<EResUpdateType, long> value) || !value.TryGetValue(resType, out var value2))
		{
			return 0L;
		}
		return value2;
	}

	public long GetTierPacksSavedSize(ETier tier)
	{
		long num = 0L;
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		list.Add(ResPackageInfo.ResourceInfo);
		list.AddRange(ResPackageInfo.GetAllLanguageInfos());
		list.AddRange(ResPackageInfo.GetAllOptionalDownLoadInfo());
		foreach (ResPackageInfo item3 in list)
		{
			ResPackageInfo resPackageInfo = item3?.GetTierPackageInfo(tier);
			if (resPackageInfo != null)
			{
				long item = resPackageInfo.CalculateSavedSizeAndTotalSize().Item1;
				num += item;
			}
		}
		foreach (VideoResourceInfo value in VideoResUpdate.Instance.GetVideoMap(tier).Values)
		{
			long item2 = VideoResUpdate.Instance.AnalyzeSingle(value).Item4;
			num += item2;
		}
		return num;
	}

	public double GetSpendTime()
	{
		return (double)((long)DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalMilliseconds - StartTime) * 0.001;
	}

	public void ReportInitialResDownloadState(bool successDownload, bool bStart = false)
	{
		if (ProcedureUtil.IsFirstTimeUpdateForPackage())
		{
			EResUpdateType resUpdateState = ResUpdateState;
			int downloadTime = (int)GetSpendTime();
			int downloadStatus = (bStart ? 1 : ((!successDownload) ? 2 : 0));
			FLoginStruct? loginData = HotFixManager.LoginData;
			InitialResDownloadStateLog initialResDownloadStateLog = new InitialResDownloadStateLog((int)resUpdateState, downloadTime, downloadStatus, ((loginData != null) ? loginData.Uid : null) ?? "", $"{TraceId}", UserChoose, (int)(HotFixManager.GetAllCanClearSpace() / 1048576), (int)(GetResSize(ResUpdateState) / 1048576));
			initialResDownloadStateLog.i_download_pkg = (int)HotFixManager.LocalResourceQualityTier;
			if (initialResDownloadStateLog.i_download_pkg == 0)
			{
				initialResDownloadStateLog.i_download_pkg = (int)LauncherDeviceTierLib.GetActiveTier();
			}
			initialResDownloadStateLog.i_recommand_pkg = (int)LauncherDeviceTierLib.GetRecommendedTier();
			initialResDownloadStateLog.i_storage_bef = (int)(VideoResUpdate.Instance.GetFreeSpace() / 1073741824);
			initialResDownloadStateLog.Report();
		}
	}

	public void ReportResDownloadDeviceStorageState(long needSize, long freeSize, bool isRetry)
	{
		EResUpdateType resUpdateState = ResUpdateState;
		bool ifStorageAlert = !isRetry;
		int requiredSpace = (int)(needSize / 1048576);
		int remainingSpace = (int)(freeSize / 1048576);
		FLoginStruct? loginData = HotFixManager.LoginData;
		new ResDownloadDeviceStorageState((int)resUpdateState, ifStorageAlert, requiredSpace, remainingSpace, ((loginData != null) ? loginData.Uid : null) ?? "", $"{TraceId}", UserChoose).Report();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ResourceDiffUpdaterManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ResourceDiffUpdaterManager()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
