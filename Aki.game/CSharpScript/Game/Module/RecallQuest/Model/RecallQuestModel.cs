using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.RecallQuest.Model;

[Model(0)]
public class RecallQuestModel : ModelBase
{
	private readonly Dictionary<int, RecallData> RecallDataMap = new Dictionary<int, RecallData>();

	private readonly Dictionary<int, HashSet<int>> InstanceIdsWithSaveDataMap = new Dictionary<int, HashSet<int>>();

	private readonly RecallInventoryData InventoryData = new RecallInventoryData();

	public bool HasQueriedItemBag;

	private int CurrentRecallId;

	private readonly Dictionary<int, int> CurrentRecallQuestMap = new Dictionary<int, int>();

	private readonly HashSet<int> CurrentRecallQuestIds = new HashSet<int>();

	public int CurrentRecallTrackQuestId;

	public RecallExploreSkillRouletteNotify? CacheRecallExploreSkillRouletteData;

	public int? CacheRecallExploreSkillId;

	public int RecallExploreSkillRevision;

	private static RecallQuestModel? _Instance;

	public static RecallQuestModel Instance => _Instance;

	public void ClearCachedExploreSkill()
	{
		CacheRecallExploreSkillId = null;
	}

	protected override bool OnInit()
	{
		ClearCachedExploreSkill();
		RecallDataMap.Clear();
		InstanceIdsWithSaveDataMap.Clear();
		InventoryData.Clear();
		HasQueriedItemBag = false;
		CurrentRecallId = 0;
		CurrentRecallQuestIds.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		ClearCachedExploreSkill();
		RecallDataMap.Clear();
		InstanceIdsWithSaveDataMap.Clear();
		InventoryData.Clear();
		HasQueriedItemBag = false;
		CurrentRecallId = 0;
		CurrentRecallQuestIds.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		ClearCachedExploreSkill();
		if (CurrentRecallId > 0 && CurrentRecallTrackQuestId == 0)
		{
			if (HasQueriedItemBag)
			{
				HasQueriedItemBag = false;
				InventoryData.Clear();
				InventoryModel.Instance.ResetInventoryDataProxy();
			}
			Quest curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
			if (curTrackedQuest != null)
			{
				if ((int)curTrackedQuest.Type == 15)
				{
					CurrentRecallTrackQuestId = ((curTrackedQuest.Id > 0) ? curTrackedQuest.Id : 0);
				}
				curTrackedQuest.SetTrack(value: false);
			}
			Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "缓存当前回顾跟踪任务Id", new ReadOnlySpan<(string, object)>(("CurrentRecallTrackQuestId", (object)CurrentRecallTrackQuestId)));
		}
		return true;
	}

	public void TryReTrackRecallQuest()
	{
		if (CurrentRecallTrackQuestId > 0)
		{
			Quest quest = QuestNewModel.Instance.GetQuest(CurrentRecallTrackQuestId);
			if (quest != null)
			{
				quest.SetTrack(value: true);
				Log.Instance.Info((ELogModule)108, (ELogAuthor)28, "回顾副本：尝试重新追踪之前的任务", new ReadOnlySpan<(string, object)>(("questId", (object)CurrentRecallTrackQuestId)));
			}
			CurrentRecallTrackQuestId = 0;
		}
	}

	public void SetPastRecallIds(IReadOnlyList<RecallInfo> data)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		RecallDataMap.Clear();
		foreach (RecallInfo datum in data)
		{
			int recallId = datum.RecallId;
			ERecallStatus status = (ERecallStatus)datum.State;
			RecallDataMap[recallId] = new RecallData(recallId, status);
		}
	}

	public bool IsRecallCanContinue(int recallId)
	{
		if (RecallDataMap.TryGetValue(recallId, out RecallData value) && value.Status == ERecallStatus.InProgress)
		{
			return true;
		}
		return false;
	}

	public bool IsRecallHasData(int recallId)
	{
		if (RecallDataMap.TryGetValue(recallId, out RecallData value) && (value.Status == ERecallStatus.Finished || value.Status == ERecallStatus.InProgress))
		{
			return true;
		}
		return false;
	}

	public ERecallStatus GetRecallStatus(int recallId)
	{
		if (RecallDataMap.TryGetValue(recallId, out RecallData value))
		{
			return value.Status;
		}
		return ERecallStatus.InActive;
	}

	public RecallInventoryData GetInventoryData()
	{
		return InventoryData;
	}

	public void ClearInventoryData()
	{
		InventoryData.Clear();
	}

	public void SetCurrentRecallId(int recallId)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		CurrentRecallId = recallId;
		Nullable recallQuestConfig = RecallQuestConfig.Instance.GetRecallQuestConfig(recallId);
		int num = 0;
		while (true)
		{
			int num2 = num;
			RecallConfig value = recallQuestConfig.Value;
			if (num2 < value.RecallQuestsLength)
			{
				value = recallQuestConfig.Value;
				Nullable val = value.RecallQuests(num);
				if (val.HasValue)
				{
					Dictionary<int, int> currentRecallQuestMap = CurrentRecallQuestMap;
					DicIntInt value2 = val.Value;
					int value3 = value2.Value;
					value2 = val.Value;
					currentRecallQuestMap[value3] = value2.Key;
				}
				num++;
				continue;
			}
			break;
		}
	}

	public int GetCurrentRecallId()
	{
		return CurrentRecallId;
	}

	public void SetInstanceIdsWithSaveData(int recallId, IEnumerable<int> instanceIds)
	{
		InstanceIdsWithSaveDataMap[recallId] = new HashSet<int>(instanceIds);
	}

	public bool GetIfInstanceHasSaveData(int instanceId)
	{
		if (InstanceIdsWithSaveDataMap.TryGetValue(CurrentRecallId, out HashSet<int> value))
		{
			return value.Contains(instanceId);
		}
		return false;
	}

	public void RecordCurrentRecallQuestId(int questId)
	{
		CurrentRecallQuestIds.Add(questId);
	}

	public void RecordCurrentRecallQuestIds(IReadOnlyList<int> questIds)
	{
		foreach (int questId in questIds)
		{
			CurrentRecallQuestIds.Add(questId);
		}
	}

	public List<int> TakeCurrentRecallQuestIds()
	{
		List<int> result = new List<int>(CurrentRecallQuestIds);
		CurrentRecallQuestIds.Clear();
		return result;
	}

	public int TryGetRecallQuestIdByQuestId(int questId)
	{
		if (!IsInRecallInstance())
		{
			return questId;
		}
		CurrentRecallQuestMap.TryGetValue(questId, out var value);
		if (value == 0)
		{
			return questId;
		}
		return value;
	}

	public int TryGetRecallLevelPlayIdByLevelPlayId(int levelPlayId)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInRecallInstance())
		{
			return levelPlayId;
		}
		Nullable currentRecallQuestConfig = GetCurrentRecallQuestConfig();
		if (!currentRecallQuestConfig.HasValue)
		{
			return levelPlayId;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			RecallConfig value = currentRecallQuestConfig.Value;
			if (num2 >= value.RecallLevelsLength)
			{
				break;
			}
			value = currentRecallQuestConfig.Value;
			Nullable val = value.RecallLevels(num);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				if (value2.Value == levelPlayId)
				{
					value2 = val.Value;
					return value2.Key;
				}
			}
			num++;
		}
		return levelPlayId;
	}

	public bool IsInRecallInstance()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int? num;
		if (!instanceDungeon.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.InstType;
		}
		return num == 6;
	}

	public int GetMapId(int? mapId = null)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (mapId.HasValue)
		{
			Nullable recallQuestConfig = RecallQuestConfig.Instance.GetRecallQuestConfig(CurrentRecallId);
			if (recallQuestConfig.HasValue)
			{
				int num = 0;
				while (true)
				{
					int num2 = num;
					RecallConfig value = recallQuestConfig.Value;
					if (num2 >= value.DungeonIdMapLength)
					{
						break;
					}
					value = recallQuestConfig.Value;
					Nullable val = value.DungeonIdMap(num);
					if (val.HasValue)
					{
						DicIntInt value2 = val.Value;
						if (value2.Key == mapId.Value)
						{
							value2 = val.Value;
							return value2.Value;
						}
					}
					num++;
				}
			}
			return mapId.Value;
		}
		int? instanceMapConfigId = InstanceDungeonConfig.Instance.GetInstanceMapConfigId(CreatureModel.Instance.GetInstanceId());
		if (instanceMapConfigId > 0)
		{
			return instanceMapConfigId.Value;
		}
		return CreatureModel.Instance.GetInstanceId();
	}

	public bool CanMissionShowFirstRow()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (IsInRecallInstance())
		{
			Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			int? num;
			if (!instanceDungeon.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
			int? num2 = num;
			if (num2 != 14)
			{
				return num2 != 2;
			}
			return false;
		}
		return false;
	}

	public bool CheckIfRecallEntity(int? entityId)
	{
		if (!entityId.HasValue || entityId == 0)
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		return RecallQuestConfig.Instance.GetRecallEntityIds(GetCurrentRecallId(), instanceId).Contains(entityId.Value);
	}

	public HashSet<int> GetCurrentRecallDungeonIdSet()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		if (CurrentRecallId == 0)
		{
			return hashSet;
		}
		Nullable recallQuestConfig = RecallQuestConfig.Instance.GetRecallQuestConfig(CurrentRecallId);
		if (!recallQuestConfig.HasValue)
		{
			return hashSet;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			RecallConfig value = recallQuestConfig.Value;
			if (num2 >= value.DungeonIdsLength)
			{
				break;
			}
			value = recallQuestConfig.Value;
			hashSet.Add(value.DungeonIds(num));
			num++;
		}
		return hashSet;
	}

	public List<int> GetCurrentRecallFunctionIds()
	{
		if (CurrentRecallId == 0)
		{
			return new List<int>();
		}
		return GetRecallFunctionIds(CurrentRecallId);
	}

	public List<int> GetRecallFunctionIds(int recallId)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable recallQuestConfig = RecallQuestConfig.Instance.GetRecallQuestConfig(recallId);
		List<int> list = new List<int>();
		if (!recallQuestConfig.HasValue)
		{
			return list;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			RecallConfig value = recallQuestConfig.Value;
			if (num2 >= value.FunctionIdsLength)
			{
				break;
			}
			value = recallQuestConfig.Value;
			int num3 = value.FunctionIds(num);
			Nullable recallFunctionConfig = RecallQuestConfig.Instance.GetRecallFunctionConfig(num3);
			if (recallFunctionConfig.HasValue)
			{
				bool flag = true;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					RecallFunction value2 = recallFunctionConfig.Value;
					if (num5 >= value2.NeedFinishQuestIdsLength)
					{
						break;
					}
					value2 = recallFunctionConfig.Value;
					int questId = value2.NeedFinishQuestIds(num4);
					if (!QuestNewModel.Instance.CheckQuestFinished(questId))
					{
						flag = false;
						break;
					}
					num4++;
				}
				if (flag)
				{
					list.Add(num3);
				}
			}
			num++;
		}
		list.Sort((int a, int b) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			Nullable recallFunctionConfig2 = RecallQuestConfig.Instance.GetRecallFunctionConfig(a);
			Nullable recallFunctionConfig3 = RecallQuestConfig.Instance.GetRecallFunctionConfig(b);
			RecallFunction value3 = recallFunctionConfig2.Value;
			int sort = value3.Sort;
			value3 = recallFunctionConfig3.Value;
			return sort - value3.Sort;
		});
		return list;
	}

	public bool CheckRecallRouletteFunction(int functionId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RecallRouletteFunc> configList = ConfigRecallRouletteFuncAll.GetConfigList(true);
		if (configList == null)
		{
			return true;
		}
		foreach (RecallRouletteFunc item in configList)
		{
			RecallRouletteFunc current = item;
			if (current.FunctionId != functionId)
			{
				continue;
			}
			for (int i = 0; i < current.NeedFinishQuestIdsLength; i++)
			{
				if (!QuestNewModel.Instance.CheckQuestFinished(current.NeedFinishQuestIds(i)))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public int GetLoadingId()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentRecallId == 0)
		{
			return 0;
		}
		RecallConfig value = RecallQuestConfig.Instance.GetRecallQuestConfig(CurrentRecallId).Value;
		return value.LoadingId;
	}

	public string GetBgTexturePath()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentRecallQuestConfig = GetCurrentRecallQuestConfig();
		if (!currentRecallQuestConfig.HasValue)
		{
			return "";
		}
		int num = 0;
		RecallConfig value = currentRecallQuestConfig.Value;
		if (value.FunctionViewTextureLength > 1 && WorldLevelModel.Instance.Sex == 0)
		{
			num = 1;
		}
		value = currentRecallQuestConfig.Value;
		return value.FunctionViewTexture(num);
	}

	public Nullable GetCurrentRecallQuestConfig()
	{
		if (CurrentRecallId == 0)
		{
			return null;
		}
		return RecallQuestConfig.Instance.GetRecallQuestConfig(CurrentRecallId);
	}

	public static RecallQuestModel GetOrCreateInstance()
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
		_Instance = new RecallQuestModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RecallQuestModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
