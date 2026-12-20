#define UE_BUILD_SHIPPING
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Reward;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class ExploreAreaData
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckUpdatePlayPointData_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreAreaData _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreAreaData exploreAreaData = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006f;
				}
				if (!exploreAreaData.FlagUpdatePlayPointData)
				{
					UniTask val2 = exploreAreaData.RequestPlayPointData();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckUpdatePlayPointData_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_006f;
				}
				goto end_IL_000e;
				IL_006f:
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
	private struct _003CRequestPlayPointData_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreAreaData _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreAreaData exploreAreaData = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LevelPlayReportController.Instance.RequestPlayPointStateAsync(exploreAreaData.AreaId, exploreAreaData.GetSceneId());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestPlayPointData_003Ed__51>(ref val2, ref this);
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

	public int AreaId;

	public int CountryId;

	public int StateId;

	public int MapId;

	private int ExploreProgress;

	private int NextStageNeedProgress = 1;

	public readonly int MaxExploreProgress = 100;

	private readonly Dictionary<EExploreType, ExploreAreaItemData> ExploreAreaItemDataMap = new Dictionary<EExploreType, ExploreAreaItemData>();

	private readonly List<ExploreAreaItemData> ExploreAreaItemDataList = new List<ExploreAreaItemData>();

	private readonly Dictionary<int, int> ExploreAreaItemSubTypeMap = new Dictionary<int, int>();

	private string TitleId = "";

	private int AreaSortIndex;

	private readonly List<DailyActivityDefine.IActivityGoalData> StageRewardDataList = new List<DailyActivityDefine.IActivityGoalData>();

	private readonly Dictionary<int, DailyActivityDefine.IActivityGoalData> StageRewardDataMap = new Dictionary<int, DailyActivityDefine.IActivityGoalData>();

	private bool FlagUpdatePlayPointData;

	private bool FlagSaveLocalAreaStoryProgress;

	private readonly Dictionary<ELocalStorageGlobalKey, bool> FlagSaveLocalIconPercent = new Dictionary<ELocalStorageGlobalKey, bool>
	{
		[ELocalStorageGlobalKey.IconPercentAreaShow] = false,
		[ELocalStorageGlobalKey.IconPercentAreaStory] = false
	};

	private bool FlagSaveLocalAreaExplorePlayState;

	public string PreviewImage = "";

	public bool IsReachMaxProgress => ExploreProgress >= MaxExploreProgress;

	private void UpdateExploreProgress(int progress)
	{
		if (ExploreProgress == progress)
		{
			return;
		}
		ExploreProgress = progress;
		NextStageNeedProgress = MaxExploreProgress;
		bool flag = false;
		foreach (DailyActivityDefine.IActivityGoalData stageRewardData in StageRewardDataList)
		{
			if (stageRewardData.Goal > progress)
			{
				NextStageNeedProgress = stageRewardData.Goal;
				break;
			}
			if (!stageRewardData.Achieved)
			{
				stageRewardData.State = EDailyActiveState.FinishedAndNotTaken;
				flag = true;
			}
		}
		EventSystem.Instance.Emit(EEventName.OnAreaExploreProgressUpdate, AreaId);
		if (flag)
		{
			ExploreProgressModel.Instance.SureHasAreaRewardBox();
			EventSystem.Instance.Emit(EEventName.RedDotUpdateMapAreaBoxReward);
		}
	}

	public void Initialize(Area config)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		AreaId = config.AreaId;
		TitleId = config.Title;
		AreaSortIndex = config.SortIndex;
		CountryId = config.CountryId;
		StateId = config.StateId;
		MapId = config.MapConfigId;
		InitStageReward();
		Nullable storyConfigByAreaIdAndStage = AreaConfig.Instance.GetStoryConfigByAreaIdAndStage(AreaId, 1);
		if (storyConfigByAreaIdAndStage.HasValue)
		{
			AreaReport value = storyConfigByAreaIdAndStage.Value;
			PreviewImage = value.PicResource;
		}
	}

	private void InitStageReward()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ExploreProgressReward> areaStageAwardConfigByAreaId = ExploreProgressConfig.Instance.GetAreaStageAwardConfigByAreaId(AreaId);
		if (areaStageAwardConfigByAreaId != null)
		{
			foreach (ExploreProgressReward item in areaStageAwardConfigByAreaId)
			{
				ExploreProgressReward current = item;
				Nullable dropPackage = RewardConfig.Instance.GetDropPackage(current.DropReward);
				List<TItem> list = new List<TItem>();
				if (dropPackage.HasValue)
				{
					DropPackage value = dropPackage.Value;
					foreach (KeyValuePair<int, int> item2 in value.DropPreview())
					{
						list.Add(new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value));
					}
				}
				bool flag = ExploreProgressModel.Instance.IsAreaStageRewardIdAchieved(current.Id);
				ActivityGoalData activityGoalData = new ActivityGoalData
				{
					Id = current.Id,
					Goal = current.NeedExploreProgress,
					Rewards = list,
					Achieved = flag,
					State = (flag ? EDailyActiveState.FinishedAndTaken : EDailyActiveState.Unfinished)
				};
				StageRewardDataList.Add(activityGoalData);
				StageRewardDataMap[current.Id] = activityGoalData;
			}
		}
		NextStageNeedProgress = ((StageRewardDataList.Count > 0) ? StageRewardDataList[0].Goal : MaxExploreProgress);
	}

	public void Clear()
	{
		AreaId = 0;
		ExploreProgress = 0;
		NextStageNeedProgress = 1;
		ExploreAreaItemDataMap.Clear();
	}

	public void AddExploreAreaItemData(ExploreProgress exploreItemConfig)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		EExploreType exploreType = (EExploreType)exploreItemConfig.ExploreType;
		if (!ExploreAreaItemDataMap.ContainsKey(exploreType))
		{
			ExploreAreaItemData exploreAreaItemData = new ExploreAreaItemData();
			exploreAreaItemData.Initialize(exploreItemConfig);
			ExploreAreaItemDataMap[exploreType] = exploreAreaItemData;
			ExploreAreaItemDataList.Add(exploreAreaItemData);
		}
	}

	public void AddExploreAreaItemDataFinish()
	{
		SortExploreAreaItemDataList(ExploreAreaItemDataList);
		UpdateExploreAreaItemSubType();
	}

	public void SortExploreAreaItemDataList(List<ExploreAreaItemData> list)
	{
		list.Sort((ExploreAreaItemData aAreaItemData, ExploreAreaItemData bAreaItemData) =>
		{
			if (aAreaItemData.SortIndex != bAreaItemData.SortIndex)
			{
				return aAreaItemData.SortIndex - bAreaItemData.SortIndex;
			}
			int configId = aAreaItemData.ConfigId;
			int configId2 = bAreaItemData.ConfigId;
			return configId - configId2;
		});
	}

	private void UpdateExploreAreaItemSubType()
	{
		ExploreAreaItemSubTypeMap.Clear();
		foreach (ExploreAreaItemData exploreAreaItemData in ExploreAreaItemDataList)
		{
			int[] subTypes = exploreAreaItemData.SubTypes;
			foreach (int key in subTypes)
			{
				ExploreAreaItemSubTypeMap[key] = (int)exploreAreaItemData.ExploreType;
			}
		}
	}

	public void Refresh(AreaExploreInfo areaExploreInfo)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UpdateExploreProgress(areaExploreInfo.ExplorePercent);
		ExploreProgressConfig instance = ExploreProgressConfig.Instance;
		foreach (OneExploreItem item in areaExploreInfo.ExploreProgress)
		{
			Nullable exploreProgressConfigById = instance.GetExploreProgressConfigById(item.ExploreProgressId);
			int num;
			if (!exploreProgressConfigById.HasValue)
			{
				num = 0;
			}
			else
			{
				ExploreProgress value = exploreProgressConfigById.Value;
				num = value.ExploreType;
			}
			EExploreType key = (EExploreType)num;
			if (ExploreAreaItemDataMap.TryGetValue(key, out ExploreAreaItemData value2))
			{
				value2.Refresh(item);
			}
		}
	}

	public ExploreAreaItemData? GetExploreAreaItemData(EExploreType exploreType)
	{
		ExploreAreaItemDataMap.TryGetValue(exploreType, out ExploreAreaItemData value);
		return value;
	}

	public List<ExploreAreaItemData> GetAllExploreAreaItemData()
	{
		return ExploreAreaItemDataList;
	}

	public int GetProgress()
	{
		return ExploreProgress;
	}

	public string GetNameId()
	{
		return TitleId;
	}

	public int GetSortIndex()
	{
		return AreaSortIndex;
	}

	public int GetNextStageNeedProgress()
	{
		return NextStageNeedProgress;
	}

	public float GetStageProgress(bool isPercentage = false)
	{
		int num = ((!isPercentage) ? 1 : 100);
		return (float)GetProgress() / (float)GetNextStageNeedProgress() * (float)num;
	}

	public List<DailyActivityDefine.IActivityGoalData> GetStageRewardDataList()
	{
		return StageRewardDataList;
	}

	public void UpdateAchievedStageReward(int rewardId)
	{
		if (StageRewardDataMap.TryGetValue(rewardId, out DailyActivityDefine.IActivityGoalData value))
		{
			value.Achieved = true;
			value.State = EDailyActiveState.FinishedAndTaken;
		}
	}

	public bool HasCanTakeStageReward()
	{
		foreach (DailyActivityDefine.IActivityGoalData stageRewardData in StageRewardDataList)
		{
			if (stageRewardData.State == EDailyActiveState.FinishedAndNotTaken)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsCollectAllStageReward()
	{
		foreach (DailyActivityDefine.IActivityGoalData stageRewardData in StageRewardDataList)
		{
			if (stageRewardData.State != EDailyActiveState.FinishedAndTaken)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsShowRecommendPlayPoint()
	{
		foreach (ExploreAreaItemData exploreAreaItemData in ExploreAreaItemDataList)
		{
			if (exploreAreaItemData.IsShowRecommendPlayPoint)
			{
				return true;
			}
		}
		return false;
	}

	public List<ExploreAreaItemData> GetRecommendExploreItemDataList(bool hasNumLimit = true)
	{
		List<ExploreAreaItemData> list = new List<ExploreAreaItemData>();
		foreach (ExploreAreaItemData exploreAreaItemData in ExploreAreaItemDataList)
		{
			if (exploreAreaItemData.IsShowRecommendPlayPoint)
			{
				list.Add(exploreAreaItemData);
				if (hasNumLimit && list.Count >= 2)
				{
					break;
				}
			}
		}
		return list;
	}

	public List<ExploreAreaItemData> GetShowRecommendExploreItemDataList()
	{
		List<ExploreAreaItemData> list = new List<ExploreAreaItemData>();
		List<ExploreAreaItemData> recommendExploreItemDataList = GetRecommendExploreItemDataList();
		Dictionary<int, AreaExplorePlayState> localAreaExplorePlayStateMap = GetLocalAreaExplorePlayStateMap();
		foreach (ExploreAreaItemData item in recommendExploreItemDataList)
		{
			if (localAreaExplorePlayStateMap.TryGetValue((int)item.ExploreType, out var value))
			{
				List<IExplorePlayProgressItemData> playProgressDataList = item.PlayProgressDataList;
				int num = Math.Min(playProgressDataList.Count, value.PlayPointStateList.Count);
				for (int i = 0; i < num; i++)
				{
					IExplorePlayProgressItemData explorePlayProgressItemData = playProgressDataList[i];
					EPlayPointState ePlayPointState = value.PlayPointStateList[i];
					bool flag = ePlayPointState == EPlayPointState.Locked;
					bool flag2 = explorePlayProgressItemData.PlayPointState == EPlayPointState.ToBeCompleted;
					if (flag & flag2)
					{
						explorePlayProgressItemData.LastPlayPointState = ePlayPointState;
					}
				}
				localAreaExplorePlayStateMap.Remove((int)item.ExploreType);
			}
			else
			{
				item.IsNewRecommendPlay = true;
			}
			list.Add(item);
		}
		foreach (KeyValuePair<int, AreaExplorePlayState> item2 in localAreaExplorePlayStateMap)
		{
			int key = item2.Key;
			AreaExplorePlayState value2 = item2.Value;
			if (ExploreAreaItemDataMap.TryGetValue((EExploreType)key, out ExploreAreaItemData value3))
			{
				if (!value3.IsFinishedPlayPoint)
				{
					LogUnFinishLocalExploreItemData(value2);
				}
				else
				{
					list.Add(value3);
				}
			}
			else
			{
				LogNotLocalExploreItemData(value2);
			}
		}
		SortExploreAreaItemDataList(list);
		List<ExploreAreaItemData> list2 = new List<ExploreAreaItemData>();
		List<ExploreAreaItemData> list3 = new List<ExploreAreaItemData>();
		foreach (ExploreAreaItemData item3 in list)
		{
			if (item3.IsFinishedPlayPoint)
			{
				list2.Add(item3);
				continue;
			}
			if (item3.IsNewRecommendPlay)
			{
				list3.Add(item3);
				continue;
			}
			for (int j = 0; j < list3.Count; j++)
			{
				ExploreAreaItemData exploreAreaItemData = list3[j];
				if (j < list2.Count)
				{
					list2[j].SetSequenceData(exploreAreaItemData);
					exploreAreaItemData.SetFlagSequenceData(flag: true);
				}
			}
			list3.Clear();
			list2.Clear();
		}
		List<ExploreAreaItemData> list4 = new List<ExploreAreaItemData>();
		foreach (ExploreAreaItemData item4 in list)
		{
			if (!item4.GetFlagSequenceDataAndClean())
			{
				list4.Add(item4);
			}
		}
		return list4;
	}

	public void UpdatePlayPointData(Dictionary<int, LevelPlayStateMsg> idMap)
	{
		LogExploreAreaItemTypeInfo();
		foreach (KeyValuePair<int, List<int>> item in GetExploreTypeMapByIdMap(idMap))
		{
			int key = item.Key;
			List<int> value = item.Value;
			if (!ExploreAreaItemDataMap.TryGetValue((EExploreType)key, out ExploreAreaItemData value2))
			{
				continue;
			}
			value2.ClearPlayPointData();
			foreach (int item2 in value)
			{
				if (idMap.TryGetValue(item2, out LevelPlayStateMsg value3))
				{
					int num = item2;
					EPlayPointState playPointState = GetPlayPointState(num, value3, value2);
					value2.AddPlayPointData(new PlayPointInfo
					{
						PlayId = num,
						EntityId = value3.LevelPlayEntityId,
						PlayState = playPointState,
						IsClear = (value3.HideGroupInfo != null && value3.HideGroupInfo.Length > 0),
						ClearInfo = value3.HideGroupInfo,
						LevelPlayMarkUnlock = value3.LevelPlayMarkUnlock,
						IsUnlock = value3.IsUnlock
					});
				}
			}
			value2.PlayPointDataAddFinish();
		}
		FlagUpdatePlayPointData = true;
		EventSystem.Instance.Emit(EEventName.AreaPlayPointUpdate, AreaId);
	}

	public void UpdateTraceEntities(int exploratoryDegree, int[] entities)
	{
		if (ExploreAreaItemSubTypeMap.TryGetValue(exploratoryDegree, out var value) && ExploreAreaItemDataMap.TryGetValue((EExploreType)value, out ExploreAreaItemData value2))
		{
			value2.SetEntityList(entities);
		}
	}

	private EPlayPointState GetPlayPointState(int playIdNum, LevelPlayStateMsg playData, ExploreAreaItemData itemData)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		EPlayPointState ePlayPointState = ServerPlayState2Client.Map[playData.StateType];
		if (ePlayPointState == EPlayPointState.Completed)
		{
			return ePlayPointState;
		}
		if (playData.ExploratoryType == 19)
		{
			return ePlayPointState;
		}
		MapMark val;
		if (playData.CompleteNumber > 0)
		{
			Nullable mapMarkByPlayId = itemData.GetMapMarkByPlayId(playIdNum);
			if (mapMarkByPlayId.HasValue)
			{
				val = mapMarkByPlayId.GetValueOrDefault();
				if (val.HistoryState == 1)
				{
					return EPlayPointState.Completed;
				}
			}
		}
		if (ePlayPointState == EPlayPointState.Locked)
		{
			Nullable mapMarkByPlayId2 = itemData.GetMapMarkByPlayId(playIdNum);
			if (mapMarkByPlayId2.HasValue)
			{
				MapModel instance = MapModel.Instance;
				val = mapMarkByPlayId2.Value;
				if (instance.IsConfigMarkIdUnlock(val.MarkId))
				{
					return EPlayPointState.ToBeCompleted;
				}
			}
		}
		return ePlayPointState;
	}

	private Dictionary<int, List<int>> GetExploreTypeMapByIdMap(Dictionary<int, LevelPlayStateMsg> idMap)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, LevelPlayStateMsg> item in idMap)
		{
			int key = item.Key;
			LevelPlayStateMsg value = item.Value;
			if (ExploreAreaItemSubTypeMap.TryGetValue(value.ExploratoryType, out var value2))
			{
				if (!dictionary.ContainsKey(value2))
				{
					dictionary[value2] = new List<int>();
				}
				dictionary[value2].Add(key);
			}
		}
		return dictionary;
	}

	[Conditional("UE_BUILD_SHIPPING")]
	public void LogExploreAreaItemTypeInfo()
	{
		foreach (ExploreAreaItemData exploreAreaItemData in ExploreAreaItemDataList)
		{
			_ = exploreAreaItemData;
		}
	}

	[AsyncStateMachine(typeof(_003CCheckUpdatePlayPointData_003Ed__49))]
	public UniTask CheckUpdatePlayPointData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckUpdatePlayPointData_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckUpdatePlayPointData_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearFlagUpdatePlayPointData()
	{
		FlagUpdatePlayPointData = false;
	}

	[AsyncStateMachine(typeof(_003CRequestPlayPointData_003Ed__51))]
	public UniTask RequestPlayPointData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPlayPointData_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPlayPointData_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetSceneId()
	{
		return MapId;
	}

	public List<IMapExploreStoryItemData> GetStoryList()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int progress = GetProgress();
		float localAreaStoryProgress = GetLocalAreaStoryProgress();
		IReadOnlyList<AreaReport> storyList = AreaConfig.Instance.GetStoryList(AreaId);
		List<IMapExploreStoryItemData> list = new List<IMapExploreStoryItemData>();
		if (storyList == null)
		{
			return list;
		}
		foreach (AreaReport item in storyList)
		{
			AreaReport current = item;
			MapExploreStoryItemData mapExploreStoryItemData = new MapExploreStoryItemData
			{
				IsOpen = (progress >= current.Unlock)
			};
			if (mapExploreStoryItemData.IsOpen)
			{
				mapExploreStoryItemData.StoryContent = current.Content;
				mapExploreStoryItemData.StoryTitle = current.StageTitle;
			}
			mapExploreStoryItemData.LockedDesc = current.LockText;
			mapExploreStoryItemData.IsNewOpen = mapExploreStoryItemData.IsOpen && (float)current.Unlock > localAreaStoryProgress;
			list.Add(mapExploreStoryItemData);
		}
		return list;
	}

	public float GetStoryProgress(bool isPercentage = false)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AreaReport> storyList = AreaConfig.Instance.GetStoryList(AreaId);
		if (storyList == null)
		{
			return 0f;
		}
		int num = ((!isPercentage) ? 1 : 100);
		int progress = GetProgress();
		int num2;
		AreaReport val;
		if (storyList.Count <= 0)
		{
			num2 = MaxExploreProgress;
		}
		else
		{
			val = storyList[storyList.Count - 1];
			num2 = val.Unlock;
		}
		int num3 = num2;
		int num4 = num3;
		for (int i = 0; i < storyList.Count; i++)
		{
			val = storyList[i];
			if (val.Unlock > progress)
			{
				int num5;
				if (i <= 0)
				{
					num5 = 0;
				}
				else
				{
					val = storyList[i - 1];
					num5 = val.Unlock;
				}
				num4 = num5;
				break;
			}
		}
		return (float)num4 / (float)num3 * (float)num;
	}

	public bool HasNewStoryUnlocked()
	{
		if (AreaConfig.Instance.GetStoryList(AreaId) == null)
		{
			return false;
		}
		float localAreaStoryProgress = GetLocalAreaStoryProgress();
		if (GetStoryProgress(isPercentage: true) > localAreaStoryProgress)
		{
			FlagSaveLocalAreaStoryProgress = true;
			return true;
		}
		return false;
	}

	public float GetLocalAreaStoryProgress()
	{
		return (LocalStorage.GetGlobal<Dictionary<int, float>>(ELocalStorageGlobalKey.AreaStoryProgress) ?? new Dictionary<int, float>()).GetValueOrDefault(AreaId, 0f);
	}

	public bool SaveLocalAreaStoryProgress()
	{
		if (!FlagSaveLocalAreaStoryProgress)
		{
			return false;
		}
		Dictionary<int, float> dictionary = LocalStorage.GetGlobal<Dictionary<int, float>>(ELocalStorageGlobalKey.AreaStoryProgress) ?? new Dictionary<int, float>();
		dictionary[AreaId] = GetStoryProgress(isPercentage: true);
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.AreaStoryProgress, dictionary);
		FlagSaveLocalAreaStoryProgress = true;
		EventSystem.Instance.Emit(EEventName.AreaStoryProgressSave);
		return true;
	}

	private int GetIconPercentIndex()
	{
		return (int)((float)GetProgress() / 25f);
	}

	public IMapAreaOnlyShowItemData GetIconPercentData(ELocalStorageGlobalKey key)
	{
		int iconPercentIndex = GetIconPercentIndex();
		int num = Math.Min(iconPercentIndex, GetLocalIconPercent(key));
		int openCount = num;
		int num2 = Math.Max(0, iconPercentIndex - num);
		if (num2 > 0)
		{
			FlagSaveLocalIconPercent[key] = true;
		}
		return new MapAreaOnlyShowItemData
		{
			OpenCount = openCount,
			NewOpenCount = num2,
			IconPath = PreviewImage
		};
	}

	public IMapAreaOnlyShowItemData GetIconPercentDataAreaShow()
	{
		return GetIconPercentData(ELocalStorageGlobalKey.IconPercentAreaShow);
	}

	public void SaveLocalIconPercentAreaShow()
	{
		SaveLocalIconPercent(ELocalStorageGlobalKey.IconPercentAreaShow);
	}

	public IMapAreaOnlyShowItemData GetIconPercentDataAreaStory()
	{
		return GetIconPercentData(ELocalStorageGlobalKey.IconPercentAreaStory);
	}

	public void SaveLocalIconPercentAreaStory()
	{
		SaveLocalIconPercent(ELocalStorageGlobalKey.IconPercentAreaStory);
	}

	private int GetLocalIconPercent(ELocalStorageGlobalKey key)
	{
		return (LocalStorage.GetGlobal<Dictionary<int, int>>(key) ?? new Dictionary<int, int>()).GetValueOrDefault(AreaId, 0);
	}

	private void SaveLocalIconPercent(ELocalStorageGlobalKey key)
	{
		if (FlagSaveLocalIconPercent[key])
		{
			Dictionary<int, int> dictionary = LocalStorage.GetGlobal<Dictionary<int, int>>(key) ?? new Dictionary<int, int>();
			dictionary[AreaId] = GetIconPercentIndex();
			LocalStorage.SetGlobal(key, dictionary);
			FlagSaveLocalIconPercent[key] = false;
		}
	}

	public string GetStoryViewTitle()
	{
		string text = "AreaReportName_Text";
		string nameId = GetNameId();
		string? multiTextByKey = TextConfig.Instance.GetMultiTextByKey(text, text);
		string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey(nameId, nameId);
		return StringUtils.Format(multiTextByKey, new string[1] { multiTextByKey2 });
	}

	public void SaveLocalAreaExplorePlayState()
	{
		if (!FlagSaveLocalAreaExplorePlayState && IsShowRecommendPlayPoint())
		{
			Dictionary<int, Dictionary<int, AreaExplorePlayState>> dictionary = LocalStorage.GetGlobal<Dictionary<int, Dictionary<int, AreaExplorePlayState>>>(ELocalStorageGlobalKey.AreaExplorePlayState) ?? new Dictionary<int, Dictionary<int, AreaExplorePlayState>>();
			dictionary[AreaId] = GetAreaExplorePlayStateMap();
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.AreaExplorePlayState, dictionary);
			FlagSaveLocalAreaExplorePlayState = true;
		}
	}

	public void ClearFlagSaveLocalAreaExplorePlayState()
	{
		FlagSaveLocalAreaExplorePlayState = false;
	}

	public void ClearLocalAreaExplorePlayState()
	{
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.AreaExplorePlayState, new Dictionary<int, Dictionary<int, AreaExplorePlayState>>());
	}

	private Dictionary<int, AreaExplorePlayState> GetAreaExplorePlayStateMap()
	{
		Dictionary<int, AreaExplorePlayState> dictionary = new Dictionary<int, AreaExplorePlayState>();
		foreach (ExploreAreaItemData recommendExploreItemData in GetRecommendExploreItemDataList())
		{
			AreaExplorePlayState value = new AreaExplorePlayState
			{
				ExploreType = recommendExploreItemData.ExploreType,
				PlayPointStateList = new List<EPlayPointState>(recommendExploreItemData.GetPlayPointStateList())
			};
			dictionary[(int)recommendExploreItemData.ExploreType] = value;
		}
		return dictionary;
	}

	public Dictionary<int, AreaExplorePlayState> GetLocalAreaExplorePlayStateMap()
	{
		if ((LocalStorage.GetGlobal<Dictionary<int, Dictionary<int, AreaExplorePlayState>>>(ELocalStorageGlobalKey.AreaExplorePlayState) ?? new Dictionary<int, Dictionary<int, AreaExplorePlayState>>()).TryGetValue(AreaId, out var value))
		{
			return value;
		}
		return new Dictionary<int, AreaExplorePlayState>();
	}

	[Conditional("DEBUG")]
	public void LogInfo()
	{
	}

	public List<ExploreAreaItemData> GetLocalFinishRecommendExploreItems()
	{
		if (IsShowRecommendPlayPoint())
		{
			return new List<ExploreAreaItemData>();
		}
		Dictionary<int, AreaExplorePlayState> localAreaExplorePlayStateMap = GetLocalAreaExplorePlayStateMap();
		List<ExploreAreaItemData> list = new List<ExploreAreaItemData>();
		foreach (KeyValuePair<int, AreaExplorePlayState> item in localAreaExplorePlayStateMap)
		{
			AreaExplorePlayState value = item.Value;
			if (ExploreAreaItemDataMap.TryGetValue(value.ExploreType, out ExploreAreaItemData value2))
			{
				list.Add(value2);
			}
			else
			{
				LogNotLocalExploreItemData(value);
			}
		}
		return list;
	}

	[Conditional("UE_BUILD_SHIPPING")]
	private void LogNotLocalExploreItemData(IAreaExplorePlayState data)
	{
	}

	[Conditional("UE_BUILD_SHIPPING")]
	private void LogUnFinishLocalExploreItemData(IAreaExplorePlayState data)
	{
	}
}
