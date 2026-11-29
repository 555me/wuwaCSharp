using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.WorldMap;

public class ExploreAreaItemData
{
	public int AreaId;

	public EExploreType ExploreType;

	public int ExploreProgressId;

	public int ConfigId;

	private int ExploreProgress;

	private int CurrentCount;

	private int TotalCount;

	private string? TypeNameId;

	private int PhantomSkillId;

	private string? UnlockTextId;

	private string? LockTextId;

	private bool IsPhantomSkillUnlock;

	private int CountMode;

	public string Icon;

	public string DescBg;

	public int SortIndex;

	public string LockDescId;

	public string DescId;

	public int[] SubTypes;

	public int UnlockConditionId;

	public int AccessPathId;

	public Dictionary<int, int> SpecialPlayPointIndexMap = new Dictionary<int, int>();

	public bool IsRecommend;

	private bool IsShowProgress;

	public bool IsShowTrackBtn;

	public bool IsNewRecommendPlay;

	public ExploreAreaItemData? SequenceData;

	public bool FlagSequenceData;

	public readonly List<IExplorePlayProgressItemData> PlayProgressDataList = new List<IExplorePlayProgressItemData>();

	public int PlayPointTotalCount;

	public int PlayPointCompletedCount;

	public int PlayPointToBeCompletedCount;

	public int PlayPointLockedCount;

	public EExploreTrackType UnlockTrackType;

	public EExploreTrackType LockTrackType;

	public readonly Dictionary<int, IPlayPointInfo> PlayIdMap = new Dictionary<int, IPlayPointInfo>();

	private IPlayPointInfo? FindPlayIdInfo;

	public string SpecialPlayerDesc;

	private bool IsUnlock;

	private int[] EntityList;

	public bool IsShowProgressBar
	{
		get
		{
			if (IsShowProgress && PlayPointTotalCount > 0)
			{
				return !IsCompleted();
			}
			return false;
		}
	}

	public bool IsFinishedPlayPoint => PlayPointCompletedCount >= PlayPointTotalCount;

	public bool IsShowRecommendPlayPoint
	{
		get
		{
			if (IsRecommend && !IsFinishedPlayPoint && IsUnlocked())
			{
				return IsNearestPlayPointUnlock();
			}
			return false;
		}
	}

	public void Initialize(ExploreProgress config)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		AreaId = config.Area;
		ExploreType = (EExploreType)config.ExploreType;
		PhantomSkillId = config.PhantomSkillId;
		UnlockTextId = config.UnlockTextId;
		LockTextId = config.LockTextId;
		UnlockConditionId = config.UnlockCondition;
		SpecialPlayPointIndexMap = config.SpecialPlayerMap();
		IsRecommend = config.IsRecommend;
		IsShowProgress = config.IsShowProgress;
		SubTypes = new int[config.SubTypeScore().Count];
		int num = 0;
		foreach (int key in config.SubTypeScore().Keys)
		{
			SubTypes[num] = key;
			num++;
		}
		SpecialPlayerDesc = config.SpecialPlayerDesc;
		ConfigId = config.Id;
		IsShowTrackBtn = config.IsShowTrack;
		UnlockTrackType = (EExploreTrackType)config.UnlockTrackType;
		LockTrackType = (EExploreTrackType)config.LockTrackType;
		AccessPathId = config.AccessPathId;
		IsPhantomSkillUnlock = false;
		if (PhantomSkillId != 0)
		{
			IsPhantomSkillUnlock = RouletteModel.Instance.UnlockExploreSkillDataMap.ContainsKey(PhantomSkillId);
		}
		ExploreType value = ExploreProgressConfig.Instance.GetExploreTypeByType((int)ExploreType).Value;
		TypeNameId = value.Name;
		CountMode = value.CountMode;
		Icon = value.Icon;
		DescBg = value.DescBg;
		SortIndex = value.SortIndex;
		LockDescId = value.LockDescId;
		DescId = value.DescId;
	}

	public void Refresh(OneExploreItem info)
	{
		ExploreProgress = info.ExplorePercent;
		ExploreProgressId = info.ExploreProgressId;
		CurrentCount = info.CurCount;
		TotalCount = info.TotalCount;
		IsUnlock = info.UnLock;
		UpdateDefaultPlayPointData();
	}

	public int GetProgress()
	{
		return ExploreProgress;
	}

	public int GetCurrentCount()
	{
		return CurrentCount;
	}

	public int GetTotalCount()
	{
		return TotalCount;
	}

	public string GetNameId()
	{
		return TypeNameId;
	}

	public string GetPlayDetailTitle()
	{
		string text = "PrefabTextItem_1918495092_Text";
		string nameId = GetNameId();
		string? multiTextByKey = TextConfig.Instance.GetMultiTextByKey(text, text);
		string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey(nameId, nameId);
		return StringUtils.Format(multiTextByKey, new string[1] { multiTextByKey2 });
	}

	public bool IsPercent()
	{
		return CountMode == 0;
	}

	public bool IsCompleted()
	{
		if (ExploreProgress < 100)
		{
			if (CurrentCount > 0 && TotalCount > 0)
			{
				return CurrentCount >= TotalCount;
			}
			return false;
		}
		return true;
	}

	public bool HasPhantomSkill()
	{
		return PhantomSkillId != 0;
	}

	public string? GetUnlockTextId()
	{
		return UnlockTextId;
	}

	public string? GetLockTextId()
	{
		return LockTextId;
	}

	public bool GetIsPhantomSkillUnlock()
	{
		return IsPhantomSkillUnlock;
	}

	public int? GetPhantomSkillHelpId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(PhantomSkillId);
		if (!exploreConfigById.HasValue)
		{
			return null;
		}
		ExploreTools valueOrDefault = exploreConfigById.GetValueOrDefault();
		return valueOrDefault.HelpId;
	}

	public bool IsUnlocked()
	{
		return IsUnlock;
	}

	public string GetLockDetailId()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (UnlockConditionId == 0)
		{
			return "";
		}
		Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(UnlockConditionId);
		if (conditionGroupConfig.HasValue)
		{
			ConditionGroup value = conditionGroupConfig.Value;
			return value.HintText;
		}
		return "";
	}

	private void UpdateDefaultPlayPointData()
	{
		if (PlayProgressDataList.Count <= 0 && IsShowProgress)
		{
			PlayPointCompletedCount = CurrentCount;
			PlayPointToBeCompletedCount = 0;
			PlayPointLockedCount = TotalCount - CurrentCount;
			PlayPointTotalCount = TotalCount;
			for (int i = 0; i < TotalCount; i++)
			{
				PlayProgressDataList.Add(new ExplorePlayProgressItemData
				{
					ExploreType = ExploreType,
					PlayPointType = EPlayPointType.Normal,
					PlayPointState = ((i < CurrentCount) ? EPlayPointState.Completed : EPlayPointState.Locked)
				});
			}
		}
	}

	public bool IsSubType(int subType)
	{
		return Array.IndexOf(SubTypes, subType) >= 0;
	}

	public void AddPlayPointData(IPlayPointInfo info)
	{
		PlayIdMap.Add(info.PlayId, info);
		PlayPointTotalCount++;
		if (info.PlayState == EPlayPointState.Completed)
		{
			PlayPointCompletedCount++;
		}
		else if (info.PlayState == EPlayPointState.ToBeCompleted)
		{
			PlayPointToBeCompletedCount++;
		}
		else
		{
			PlayPointLockedCount++;
		}
		PlayProgressDataList.Add(new ExplorePlayProgressItemData
		{
			ExploreType = ExploreType,
			PlayPointType = EPlayPointType.Normal,
			PlayPointState = info.PlayState,
			PlayPointId = info.PlayId,
			EntityId = info.EntityId,
			IsClear = info.IsClear,
			ClearInfo = info.ClearInfo,
			IsUnlock = info.IsUnlock
		});
	}

	public void ClearPlayPointData()
	{
		PlayIdMap.Clear();
		PlayPointTotalCount = 0;
		PlayPointCompletedCount = 0;
		PlayPointToBeCompletedCount = 0;
		PlayPointLockedCount = 0;
		PlayProgressDataList.Clear();
	}

	public void PlayPointDataAddFinish()
	{
		if (PlayProgressDataList.Count == 0)
		{
			return;
		}
		PlayProgressDataList.Sort((IExplorePlayProgressItemData a, IExplorePlayProgressItemData b) => b.PlayPointState - a.PlayPointState);
		foreach (KeyValuePair<int, int> item in SpecialPlayPointIndexMap)
		{
			int key = item.Key;
			int value = item.Value;
			if (key < PlayProgressDataList.Count)
			{
				PlayProgressDataList[key].PlayPointType = (EPlayPointType)value;
			}
		}
	}

	public bool HasSpecialPlayPoint()
	{
		foreach (IExplorePlayProgressItemData playProgressData in PlayProgressDataList)
		{
			if (playProgressData.PlayPointType == EPlayPointType.Hidden)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsNearestPlayPointUnlock()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable nearTrackMapMark = GetNearTrackMapMark();
		bool result = true;
		if (nearTrackMapMark.HasValue)
		{
			MapMark value = nearTrackMapMark.Value;
			if (value.GameplayLockJumpId != 0)
			{
				value = nearTrackMapMark.Value;
				if (!(value.GameplayLockText == ""))
				{
					value = nearTrackMapMark.Value;
					if (!GetPlayIdIsUnlock(value.RelativeId))
					{
						result = false;
					}
					return result;
				}
			}
		}
		return result;
	}

	public void TrackPoint()
	{
		if (PlayIdMap.Count > 0)
		{
			TrackPlayPoint();
		}
		else
		{
			TrackEntityPoint();
		}
	}

	private void TrackEntityPoint()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int exploratoryDegree = SubTypes[0];
		ExploreProgressController.Instance.ExploreEntityTraceRequest(exploratoryDegree, AreaId);
	}

	public bool TrackPlayPoint()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (TrackExploreType())
		{
			return true;
		}
		if (IsFinishedPlayPoint)
		{
			return false;
		}
		EPlayPointState trackPlayState = GetTrackPlayState();
		List<IPlayPointInfo> playPointIdsByState = GetPlayPointIdsByState(trackPlayState);
		if (playPointIdsByState.Count == 0)
		{
			return false;
		}
		Nullable markByPointState = GetMarkByPointState(trackPlayState, playPointIdsByState);
		if (!markByPointState.HasValue)
		{
			return false;
		}
		switch (trackPlayState)
		{
		case EPlayPointState.ToBeCompleted:
		{
			MapModel instance = MapModel.Instance;
			MapMark value = markByPointState.Value;
			if (!instance.IsMarkFogUnlock(value.MarkId))
			{
				GenericPromptController.Instance.ShowPromptByCode("MapAreaIsLock");
				return false;
			}
			MapModel instance2 = MapModel.Instance;
			value = markByPointState.Value;
			if (!instance2.IsConfigMarkIdUnlock(value.MarkId))
			{
				MapModel instance3 = MapModel.Instance;
				value = markByPointState.Value;
				instance3.CreateTempMapMark(value.MarkId);
			}
			EventSystem instance4 = EventSystem.Instance;
			NavigateMark navigateMark = new NavigateMark();
			value = markByPointState.Value;
			navigateMark.MarkId = value.MarkId;
			value = markByPointState.Value;
			navigateMark.MarkType = (EMarkType)value.ObjectType;
			navigateMark.Focal = true;
			navigateMark.NeedTempShow = true;
			instance4.Emit(EEventName.WorldMapNavigate, navigateMark);
			break;
		}
		case EPlayPointState.Locked:
			TrackLockedPlayPointMark(markByPointState.Value);
			break;
		}
		return true;
	}

	public Nullable GetNearTrackMapMark()
	{
		if (PlayIdMap.Count <= 0)
		{
			return null;
		}
		if (IsFinishedPlayPoint)
		{
			return null;
		}
		EPlayPointState trackPlayState = GetTrackPlayState();
		List<IPlayPointInfo> playPointIdsByState = GetPlayPointIdsByState(trackPlayState);
		if (playPointIdsByState.Count == 0)
		{
			return null;
		}
		return GetMarkByPointState(trackPlayState, playPointIdsByState);
	}

	public Nullable GetMarkByPointState(EPlayPointState state, List<IPlayPointInfo> playIds)
	{
		return ((state == EPlayPointState.Locked) ? LockTrackType : UnlockTrackType) switch
		{
			EExploreTrackType.Nearest => GetNearMapMarkByPlayIds(playIds), 
			EExploreTrackType.MinId => GetMinMarkIdPlayPoint(playIds), 
			_ => null, 
		};
	}

	public bool GetPlayIdIsUnlock(int playId)
	{
		if (PlayIdMap.TryGetValue(playId, out IPlayPointInfo value))
		{
			return value.IsUnlock;
		}
		return true;
	}

	private void TrackLockedPlayPointMark(MapMark nearMark)
	{
		IPlayPointInfo? findPlayIdInfo = FindPlayIdInfo;
		if (findPlayIdInfo != null && findPlayIdInfo.IsClear == true)
		{
			FindClearPlayPointMark();
			return;
		}
		NavigateMarkShowRange navigateMarkShowRange = new NavigateMarkShowRange
		{
			MarkId = nearMark.MarkId,
			MarkType = (EMarkType)nearMark.ObjectType,
			Tips = "NoPlayPoint_Text",
			GamePlayId = nearMark.RelativeId,
			ExploreTypeName = GetNameId()
		};
		WorldMapModel.Instance.NavigateMarkShowRangeInfo = navigateMarkShowRange;
		EventSystem.Instance.Emit(EEventName.NavigateMarkAndShowRange, navigateMarkShowRange);
	}

	private void FindClearPlayPointMark()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ExploreClearPlayPointMark);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			string text = FindPlayIdInfo?.ClearInfo;
			if (text != null)
			{
				string[] array = text.Split('_');
				string text2 = array[0].ToLower();
				string clearId = array[1];
				if (text2 == "q")
				{
					FindQuestMark(clearId);
				}
				else if (text2 == "l")
				{
					FindPlayPointMark(clearId);
				}
			}
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void FindQuestMark(string clearId)
	{
		int questId = int.Parse(clearId);
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		int valueOrDefault = (quest?.GetCurrentActiveChildQuestNode()?.NodeId).GetValueOrDefault();
		int valueOrDefault2 = (quest?.GetDefaultMark(valueOrDefault)).GetValueOrDefault();
		if (valueOrDefault2 != 0 && (quest == null || !quest.IsSuspend()))
		{
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = valueOrDefault2,
				MarkType = EMarkType.Quest,
				Focal = true,
				NeedTempShow = true
			});
			CheckClearFindMarkIsHideRange(valueOrDefault2, EMarkType.Quest);
		}
	}

	private void FindPlayPointMark(string clearId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		int playId = int.Parse(clearId);
		Nullable mapMarkByPlayId = GetMapMarkByPlayId(playId);
		if (mapMarkByPlayId.HasValue)
		{
			EventSystem instance = EventSystem.Instance;
			NavigateMark navigateMark = new NavigateMark();
			MapMark value = mapMarkByPlayId.Value;
			navigateMark.MarkId = value.MarkId;
			value = mapMarkByPlayId.Value;
			navigateMark.MarkType = (EMarkType)value.ObjectType;
			navigateMark.Focal = true;
			navigateMark.NeedTempShow = true;
			instance.Emit(EEventName.WorldMapNavigate, navigateMark);
			value = mapMarkByPlayId.Value;
			int markId = value.MarkId;
			value = mapMarkByPlayId.Value;
			CheckClearFindMarkIsHideRange(markId, (EMarkType)value.ObjectType);
		}
	}

	private void CheckClearFindMarkIsHideRange(int markId, EMarkType markType)
	{
		NavigateMarkShowRange navigateMarkShowRangeInfo = WorldMapModel.Instance.NavigateMarkShowRangeInfo;
		if (navigateMarkShowRangeInfo != null && navigateMarkShowRangeInfo.MarkId == markId && navigateMarkShowRangeInfo != null && navigateMarkShowRangeInfo.MarkType == markType)
		{
			EventSystem.Instance.Emit(EEventName.HideNavigateMarkRange);
		}
	}

	private bool TrackExploreType()
	{
		if (PlayIdMap.Count > 0)
		{
			return false;
		}
		ScrollingTipsController.Instance.ShowTipsByText($"Track ExploreType: {ExploreType}, AreaId: {AreaId}");
		return true;
	}

	private EPlayPointState GetTrackPlayState()
	{
		EPlayPointState result = EPlayPointState.Locked;
		if (PlayPointToBeCompletedCount > 0)
		{
			result = EPlayPointState.ToBeCompleted;
		}
		return result;
	}

	private List<IPlayPointInfo> GetPlayPointIdsByState(EPlayPointState findState)
	{
		List<IPlayPointInfo> list = new List<IPlayPointInfo>();
		foreach (IPlayPointInfo value in PlayIdMap.Values)
		{
			if (value.PlayState == findState)
			{
				list.Add(value);
			}
		}
		_ = list.Count;
		return list;
	}

	private Nullable GetNearMapMarkByPlayIds(List<IPlayPointInfo> infoList)
	{
		if (infoList.Count == 0)
		{
			return null;
		}
		int scale = 1000;
		Vector myPos = WorldMapModel.Instance.GetPlayerPosition();
		myPos.DivisionEqual((double)scale);
		List<(IPlayPointInfo, Nullable)> list = new List<(IPlayPointInfo, Nullable)>();
		foreach (IPlayPointInfo info in infoList)
		{
			Nullable mapMarkByPlayInfo = GetMapMarkByPlayInfo(info);
			if (mapMarkByPlayInfo.HasValue)
			{
				list.Add((info, mapMarkByPlayInfo));
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		list.Sort(((IPlayPointInfo Info, Nullable Mark) a, (IPlayPointInfo Info, Nullable Mark) b) =>
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			if (a.Info.IsUnlock != b.Info.IsUnlock)
			{
				if (!a.Info.IsUnlock)
				{
					return 1;
				}
				return -1;
			}
			WorldMapModel instance = WorldMapModel.Instance;
			MapMark value = a.Mark.Value;
			int entityConfigId = value.EntityConfigId;
			value = a.Mark.Value;
			Vector entityPosition = instance.GetEntityPosition(entityConfigId, value.MapId);
			WorldMapModel instance2 = WorldMapModel.Instance;
			value = b.Mark.Value;
			int entityConfigId2 = value.EntityConfigId;
			value = b.Mark.Value;
			Vector entityPosition2 = instance2.GetEntityPosition(entityConfigId2, value.MapId);
			entityPosition.DivisionEqual((double)(scale * 100));
			entityPosition2.DivisionEqual((double)(scale * 100));
			double num = Vector.DistSquared(myPos, entityPosition);
			double value2 = Vector.DistSquared(myPos, entityPosition2);
			return num.CompareTo(value2);
		});
		(IPlayPointInfo, Nullable) tuple = list[0];
		(FindPlayIdInfo, _) = tuple;
		return tuple.Item2;
	}

	private Nullable GetMinMarkIdPlayPoint(List<IPlayPointInfo> infoList)
	{
		if (infoList.Count == 0)
		{
			return null;
		}
		List<(IPlayPointInfo, Nullable)> list = new List<(IPlayPointInfo, Nullable)>();
		foreach (IPlayPointInfo info in infoList)
		{
			Nullable mapMarkByPlayInfo = GetMapMarkByPlayInfo(info);
			if (mapMarkByPlayInfo.HasValue)
			{
				list.Add((info, mapMarkByPlayInfo));
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		list.Sort(((IPlayPointInfo Info, Nullable Mark) a, (IPlayPointInfo Info, Nullable Mark) b) =>
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			if (a.Info.IsUnlock != b.Info.IsUnlock)
			{
				if (!a.Info.IsUnlock)
				{
					return 1;
				}
				return -1;
			}
			MapMark value = a.Mark.Value;
			int markId = value.MarkId;
			value = b.Mark.Value;
			return markId - value.MarkId;
		});
		(IPlayPointInfo, Nullable) tuple = list[0];
		(FindPlayIdInfo, _) = tuple;
		return tuple.Item2;
	}

	private Nullable GetMapMarkByPlayInfo(IPlayPointInfo info)
	{
		return GetMapMarkByPlayId(info.PlayId);
	}

	public Nullable GetMapMarkByPlayId(int playId)
	{
		ExploreAreaData exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(AreaId);
		if (exploreAreaData == null)
		{
			return null;
		}
		return MapConfig.Instance.GetMapMarkByRelativeId(playId, exploreAreaData.GetSceneId());
	}

	public EPlayPointState[] GetPlayPointStateList()
	{
		EPlayPointState[] array = new EPlayPointState[PlayProgressDataList.Count];
		for (int i = 0; i < PlayProgressDataList.Count; i++)
		{
			array[i] = PlayProgressDataList[i].PlayPointState;
		}
		return array;
	}

	public void LogInfo()
	{
	}

	public void FinishNewRecommendPlay()
	{
		IsNewRecommendPlay = false;
	}

	public void SetSequenceData(ExploreAreaItemData? data = null)
	{
		SequenceData = data;
	}

	public void SetFlagSequenceData(bool flag)
	{
		FlagSequenceData = flag;
	}

	public bool GetFlagSequenceDataAndClean()
	{
		bool flagSequenceData = FlagSequenceData;
		FlagSequenceData = false;
		return flagSequenceData;
	}

	public List<IExplorePlayProgressItemData> GetPlayProgressDataIgnoreHiddenList()
	{
		List<IExplorePlayProgressItemData> list = new List<IExplorePlayProgressItemData>();
		foreach (IExplorePlayProgressItemData playProgressData in PlayProgressDataList)
		{
			ExplorePlayProgressItemData item = new ExplorePlayProgressItemData
			{
				ExploreType = playProgressData.ExploreType,
				PlayPointType = playProgressData.PlayPointType,
				PlayPointState = playProgressData.PlayPointState,
				PlayPointId = playProgressData.PlayPointId,
				LastPlayPointState = playProgressData.LastPlayPointState,
				EntityId = playProgressData.EntityId,
				IgnoreHiddenType = true,
				IsClear = playProgressData.IsClear,
				ClearInfo = playProgressData.ClearInfo,
				IsUnlock = playProgressData.IsUnlock
			};
			list.Add(item);
		}
		return list;
	}

	public void SetEntityList(int[] entityList)
	{
		EntityList = entityList;
		CalcEntityDistance();
		CreateEntityMark();
	}

	public void CalcEntityDistance()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (EntityList == null || EntityList.Length < 2)
		{
			return;
		}
		int num = 1000;
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(AreaId);
		if (!areaInfo.HasValue)
		{
			return;
		}
		Area value = areaInfo.Value;
		int mapConfigId = value.MapConfigId;
		Vector playerPosition = WorldMapModel.Instance.GetPlayerPosition();
		double num2 = 2147483647.0;
		int num3 = 0;
		playerPosition.DivisionEqual((double)num);
		for (int i = 0; i < EntityList.Length; i++)
		{
			int pbDataId = EntityList[i];
			Vector entityPosition = WorldMapModel.Instance.GetEntityPosition(pbDataId, mapConfigId);
			entityPosition.DivisionEqual((double)num);
			double num4 = Vector.DistSquared(playerPosition, entityPosition);
			if (num4 < num2)
			{
				num2 = num4;
				num3 = i;
			}
		}
		if (num3 > 0)
		{
			int item = EntityList[num3];
			List<int> list = new List<int>(EntityList);
			list.RemoveAt(num3);
			list.Insert(0, item);
			EntityList = list.ToArray();
		}
	}

	public void CreateEntityMark()
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (EntityList.Length == 0)
		{
			Log.Instance.Error((ELogModule)224, (ELogAuthor)88, "实体Id列表为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!ExploreProgressDefine.exploreType2MarkType.TryGetValue((int)ExploreType, out var value))
		{
			Log.Instance.Error((ELogModule)224, (ELogAuthor)88, "找不到探索项对应的标记类型", new ReadOnlySpan<(string, object)>(("ExploreType", (object)ExploreType)));
			return;
		}
		if (!ExploreProgressDefine.exploreType2Config.TryGetValue((int)ExploreType, out var value2))
		{
			Log.Instance.Error((ELogModule)224, (ELogAuthor)88, "找不到探索项对应的标记id配置", new ReadOnlySpan<(string, object)>(("ExploreType", (object)ExploreType)));
			return;
		}
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(AreaId);
		if (!areaInfo.HasValue)
		{
			Log.Instance.Error((ELogModule)224, (ELogAuthor)88, "找不到探索项对应的区域id配置", new ReadOnlySpan<(string, object)>(("ExploreType", (object)ExploreType)));
			return;
		}
		int entityId = EntityList[0];
		MapModel instance = MapModel.Instance;
		EMarkType markType = value;
		int configId = value2;
		Area value3 = areaInfo.Value;
		int num = instance.CreateDyMarkByEntity(entityId, markType, configId, value3.MapConfigId);
		MapModel.Instance.AddPendingTempMapMarkList(num);
		EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
		{
			MarkId = num,
			MarkType = value,
			Focal = true
		});
	}
}
