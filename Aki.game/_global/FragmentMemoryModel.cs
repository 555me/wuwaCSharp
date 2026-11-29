using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

[Model(0)]
public class FragmentMemoryModel : ModelBase
{
	public string ActivitySubViewTryPlayAnimation = "";

	public string MemoryFragmentMainViewTryPlayAnimation = "";

	private readonly Dictionary<int, FragmentMemoryCollectData> MemoryCollectMap = new Dictionary<int, FragmentMemoryCollectData>();

	public int CurrentTrackMapMarkId;

	public int CurrentTrackFragmentId;

	private readonly Dictionary<int, FragmentMemoryTopicData> TopicDataMap = new Dictionary<int, FragmentMemoryTopicData>();

	public int CurrentUnlockCollectId;

	private static FragmentMemoryModel? _Instance;

	public static FragmentMemoryModel Instance => _Instance;

	public void OnPhotoMemoryResponse(PhotoMemoryResponse response)
	{
		RebuildTopicData((IEnumerable<PhotoMemoryTopicInfo>)response.Topics);
	}

	public void OnPhotoMemoryUpdate(PhotoMemoryUpdateNotify notify)
	{
		UpdateTopicData((IEnumerable<PhotoMemoryTopicInfo>)notify.Topics);
		EventSystem.Instance.Emit(EEventName.OnFragmentMemoryDataUpdate);
	}

	public void TryRemoveCurrentTrackEntity()
	{
		if (CurrentTrackMapMarkId != 0)
		{
			MapModel.Instance.RemoveMapMark(EMarkType.Entity, CurrentTrackMapMarkId);
			CurrentTrackMapMarkId = 0;
		}
	}

	public void TryRemoveUntrackedCurrentTrackEntity()
	{
		if (CurrentTrackMapMarkId != 0)
		{
			TrackMapMarkParams curTrackMark = MapModel.Instance.GetCurTrackMark();
			if (curTrackMark == null || curTrackMark.MarkType != EMarkType.Entity || curTrackMark.MarkId != CurrentTrackMapMarkId)
			{
				TryRemoveCurrentTrackEntity();
			}
		}
	}

	private void UpdateTopicData(IEnumerable<PhotoMemoryTopicInfo> data)
	{
		foreach (PhotoMemoryTopicInfo datum in data)
		{
			int id = datum.Id;
			if (TopicDataMap.TryGetValue(id, out FragmentMemoryTopicData value))
			{
				value.Phrase(datum);
			}
			else
			{
				FragmentMemoryTopicData value2 = CreateTopicData(datum);
				TopicDataMap.Add(id, value2);
			}
			foreach (FragmentMemoryCollectData collectData in TopicDataMap[id].GetCollectDataList())
			{
				if (MemoryCollectMap.ContainsKey(collectData.GetId()))
				{
					MemoryCollectMap[collectData.GetId()] = collectData;
				}
				else
				{
					MemoryCollectMap.Add(collectData.GetId(), collectData);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.FragmentRewardEntranceRedDot);
	}

	private void RebuildTopicData(IEnumerable<PhotoMemoryTopicInfo> topicInfo)
	{
		TopicDataMap.Clear();
		MemoryCollectMap.Clear();
		foreach (PhotoMemoryTopicInfo item in topicInfo)
		{
			FragmentMemoryTopicData fragmentMemoryTopicData = CreateTopicData(item);
			TopicDataMap.Add(item.Id, fragmentMemoryTopicData);
			foreach (FragmentMemoryCollectData collectData in fragmentMemoryTopicData.GetCollectDataList())
			{
				MemoryCollectMap.Add(collectData.GetId(), collectData);
			}
		}
		EventSystem.Instance.Emit(EEventName.FragmentRewardEntranceRedDot);
	}

	public List<int> GetCollectedIds()
	{
		List<int> list = new List<int>();
		foreach (FragmentMemoryTopicData value in TopicDataMap.Values)
		{
			foreach (FragmentMemoryCollectData collectData in value.GetCollectDataList())
			{
				if (collectData.GetIfUnlock())
				{
					list.Add(collectData.GetId());
				}
			}
		}
		return list;
	}

	public IReadOnlyList<PhotoMemoryTopic> GetAllFragmentTopic()
	{
		return FragmentMemoryConfig.Instance.GetAllPhotoMemoryTopic();
	}

	public bool GetTopicUnlockState(int id)
	{
		return GetTopicDataById(id) != null;
	}

	public string GetUnlockConditionText(int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryTopic value = FragmentMemoryConfig.Instance.GetPhotoMemoryTopicById(id).Value;
		return LevelGeneralCommons.GetConditionGroupHintText(value.ConditionGroupId) ?? "";
	}

	public void OnPhotoMemoryCollectUpdate(PhotoMemoryCollectNotify notify)
	{
		int id = notify.CollectInfo.Id;
		if (!MemoryCollectMap.TryGetValue(id, out FragmentMemoryCollectData value))
		{
			Log.Instance.Info((ELogModule)232, (ELogAuthor)28, "记忆历程数据刷新时找不到数据", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			value = new FragmentMemoryCollectData();
		}
		value.Phrase(notify.CollectInfo);
		EventSystem.Instance.Emit(EEventName.OnFragmentMemoryCollectUpdate);
	}

	private FragmentMemoryTopicData CreateTopicData(PhotoMemoryTopicInfo data)
	{
		FragmentMemoryTopicData fragmentMemoryTopicData = new FragmentMemoryTopicData();
		fragmentMemoryTopicData.Phrase(data);
		return fragmentMemoryTopicData;
	}

	public FragmentMemoryCollectData? GetCollectDataById(int id)
	{
		if (MemoryCollectMap.TryGetValue(id, out FragmentMemoryCollectData value))
		{
			return value;
		}
		return null;
	}

	public FragmentMemoryTopicData? GetTopicDataById(int id)
	{
		if (!TopicDataMap.TryGetValue(id, out FragmentMemoryTopicData value))
		{
			return null;
		}
		if (value != null && !value.GetUnlockState())
		{
			return null;
		}
		return value;
	}

	public bool GetRedDotState()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhotoMemoryTopic> allFragmentTopic = GetAllFragmentTopic();
		if (allFragmentTopic.Count == 0)
		{
			return false;
		}
		PhotoMemoryTopic val = allFragmentTopic[allFragmentTopic.Count - 1];
		int id = val.Id;
		if (TopicDataMap.TryGetValue(id, out FragmentMemoryTopicData value))
		{
			return value?.GetRedDotState() ?? false;
		}
		return false;
	}

	public bool GetTopicFirstOpenRedDotState(int topicId)
	{
		ServerStorageUtil.OverrideLocalListToServerSet(ELocalStoragePlayerKey.FragmentMemoryOpened, (EClientStorageSystemIdType)74);
		return !(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)74) as ServerStorageSet).Has(topicId);
	}

	public bool GetCurrentActivityFragmentMemoryRedDotState()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType(16);
		if (currentActivitiesByType != null && currentActivitiesByType.Count > 0)
		{
			foreach (ActivityBaseData item in currentActivitiesByType)
			{
				if ((item as FragmentMemoryActivityData).EntranceRedDot())
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SaveTopicOpened(int topicId)
	{
		if (TopicDataMap.TryGetValue(topicId, out FragmentMemoryTopicData value) && value.GetUnlockState())
		{
			ServerStorageUtil.OverrideLocalListToServerSet(ELocalStoragePlayerKey.FragmentMemoryOpened, (EClientStorageSystemIdType)74);
			ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)74) as ServerStorageSet;
			if (!serverStorageSet.Has(topicId))
			{
				serverStorageSet.Add(topicId);
				EventSystem.Instance.Emit(EEventName.FragmentRewardTopicRedDot, topicId);
				EventSystem.Instance.Emit(EEventName.FragmentRewardEntranceRedDot);
			}
		}
	}

	public static FragmentMemoryModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FragmentMemoryModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FragmentMemoryModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
