using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.RecallQuest.Model;

public class QuestReviewModel : ModelBase
{
	private readonly Dictionary<string, Dictionary<int, object>> DataMap = new Dictionary<string, Dictionary<int, object>>();

	private readonly Dictionary<int, int> QuestEntryMap = new Dictionary<int, int>();

	private static QuestReviewModel? _Instance;

	public static QuestReviewModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<QuestReviewEntry> configList = ConfigQuestReviewEntryAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (QuestReviewEntry item in configList)
			{
				QuestReviewEntry current = item;
				int[] array = current.RelatedQuest();
				foreach (int key in array)
				{
					QuestEntryMap[key] = current.Id;
				}
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		foreach (Dictionary<int, object> value in DataMap.Values)
		{
			value.Clear();
		}
		DataMap.Clear();
		return true;
	}

	private TData? GetOrCreateData<TData, TConfig>(int id, Func<TConfig, TData> ctor, TConfig? config) where TData : class where TConfig : struct
	{
		if (id == 0)
		{
			return null;
		}
		string name = typeof(TData).Name;
		if (!DataMap.ContainsKey(name))
		{
			DataMap[name] = new Dictionary<int, object>();
		}
		if (!config.HasValue)
		{
			return null;
		}
		Dictionary<int, object> dictionary = DataMap[name];
		if (!dictionary.ContainsKey(id))
		{
			dictionary[id] = ctor(config.Value);
		}
		return dictionary[id] as TData;
	}

	public QuestReviewNodeData? GetQuestReviewNodeDataById(int id)
	{
		if (id == 0)
		{
			return null;
		}
		Nullable config = ConfigQuestReviewNodeById.GetConfig(id, true);
		return GetOrCreateData<QuestReviewNodeData, QuestReviewNode>(id, (Func<QuestReviewNode, QuestReviewNodeData>)((QuestReviewNode config2) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new QuestReviewNodeData(config2);
		}), config);
	}

	public QuestReviewTabData? GetQuestReviewTabDataById(int id)
	{
		if (id == 0)
		{
			return null;
		}
		Nullable config = ConfigQuestReviewTabById.GetConfig(id, true);
		return GetOrCreateData<QuestReviewTabData, QuestReviewTab>(id, (Func<QuestReviewTab, QuestReviewTabData>)((QuestReviewTab config2) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new QuestReviewTabData(config2);
		}), config);
	}

	public QuestReviewTreeData? GetQuestReviewTreeDataById(int id)
	{
		if (id == 0)
		{
			return null;
		}
		Nullable config = ConfigQuestReviewTreeById.GetConfig(id, true);
		return GetOrCreateData<QuestReviewTreeData, QuestReviewTree>(id, (Func<QuestReviewTree, QuestReviewTreeData>)((QuestReviewTree config2) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new QuestReviewTreeData(config2);
		}), config);
	}

	public QuestReviewEntryData? GetQuestReviewEntryDataById(int id)
	{
		if (id == 0)
		{
			return null;
		}
		Nullable config = ConfigQuestReviewEntryById.GetConfig(id, true);
		return GetOrCreateData<QuestReviewEntryData, QuestReviewEntry>(id, (Func<QuestReviewEntry, QuestReviewEntryData>)((QuestReviewEntry config2) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new QuestReviewEntryData(config2);
		}), config);
	}

	public QuestReviewLineData? GetQuestReviewLineDataById(int id)
	{
		if (id == 0)
		{
			return null;
		}
		Nullable config = ConfigQuestReviewLineById.GetConfig(id, true);
		return GetOrCreateData<QuestReviewLineData, QuestReviewLine>(id, (Func<QuestReviewLine, QuestReviewLineData>)((QuestReviewLine config2) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new QuestReviewLineData(config2);
		}), config);
	}

	public List<int>? GetNodeIdListByQuestLineId(int questLineId)
	{
		QuestReviewLineData questReviewLineDataById = GetQuestReviewLineDataById(questLineId);
		if (questReviewLineDataById == null)
		{
			return null;
		}
		QuestReviewNodeData questReviewNodeDataById = GetQuestReviewNodeDataById(questReviewLineDataById.StartNode);
		if (questReviewNodeDataById == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < 5; i++)
		{
			list.Add(0);
		}
		QuestReviewNodeData questReviewNodeData = questReviewNodeDataById;
		while (questReviewNodeData != null)
		{
			list[questReviewNodeData.PosIndex] = questReviewNodeData.Id;
			QuestReviewNodeData questReviewNodeDataById2 = GetQuestReviewNodeDataById(questReviewNodeData.Successor);
			if (questReviewNodeDataById2 != null)
			{
				questReviewNodeDataById2.Predecessor = questReviewNodeData.Id;
			}
			if (questReviewNodeData.IsBranching)
			{
				break;
			}
			questReviewNodeData = questReviewNodeDataById2;
		}
		return list;
	}

	public bool IsQuestLineHasAnyVisibleNode(int questLineId)
	{
		if (GetQuestReviewLineDataById(questLineId) == null)
		{
			return false;
		}
		List<int> nodeIdListByQuestLineId = GetNodeIdListByQuestLineId(questLineId);
		if (nodeIdListByQuestLineId == null)
		{
			return false;
		}
		foreach (int item in nodeIdListByQuestLineId)
		{
			if (IsNodeVisible(item))
			{
				return true;
			}
		}
		return false;
	}

	public QuestReviewNodeData? GetSuccessorNodeByNodeId(int nodeId)
	{
		QuestReviewNodeData questReviewNodeDataById = GetQuestReviewNodeDataById(nodeId);
		if (questReviewNodeDataById == null)
		{
			return null;
		}
		return GetQuestReviewNodeDataById(questReviewNodeDataById.Successor);
	}

	public QuestReviewNodeData? GetPredecessorNodeByNodeId(int nodeId)
	{
		QuestReviewNodeData questReviewNodeDataById = GetQuestReviewNodeDataById(nodeId);
		if (questReviewNodeDataById == null)
		{
			return null;
		}
		return GetQuestReviewNodeDataById(questReviewNodeDataById.Predecessor);
	}

	public QuestReviewEntryData? GetQuestEntryDataByQuestId(int questId)
	{
		if (QuestEntryMap.TryGetValue(questId, out var value))
		{
			return GetQuestReviewEntryDataById(value);
		}
		return null;
	}

	public bool TabHasRedDot(int tabId)
	{
		QuestReviewTabData questReviewTabDataById = GetQuestReviewTabDataById(tabId);
		if (questReviewTabDataById == null)
		{
			return false;
		}
		QuestReviewTreeData questReviewTreeDataById = GetQuestReviewTreeDataById(questReviewTabDataById.QuestTree);
		if (questReviewTreeDataById == null)
		{
			return false;
		}
		foreach (int questLine in questReviewTreeDataById.QuestLines)
		{
			QuestReviewLineData questReviewLineDataById = GetQuestReviewLineDataById(questLine);
			if (questReviewLineDataById == null || questReviewLineDataById.State != EQuestReviewLineState.Show)
			{
				continue;
			}
			List<int> nodeIdListByQuestLineId = GetNodeIdListByQuestLineId(questLine);
			if (nodeIdListByQuestLineId == null)
			{
				continue;
			}
			foreach (int item in nodeIdListByQuestLineId)
			{
				QuestReviewNodeData questReviewNodeDataById = GetQuestReviewNodeDataById(item);
				bool flag = IsNodeVisible(item);
				if ((questReviewNodeDataById?.HasRedDot ?? false) & flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	public QuestReviewLineData? GetTempLineData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigQuestReviewLineById.GetConfig(1100, true);
		if (!config.HasValue)
		{
			return null;
		}
		return new QuestReviewLineData(config.Value)
		{
			IsTempLine = true
		};
	}

	public bool IsNodeVisible(int nodeId)
	{
		QuestReviewNodeData questReviewNodeDataById = GetQuestReviewNodeDataById(nodeId);
		if (questReviewNodeDataById == null || questReviewNodeDataById.State == EQuestReviewNodeState.Locked)
		{
			return false;
		}
		if (questReviewNodeDataById.ShowOnceUnlock)
		{
			return true;
		}
		QuestReviewNodeData predecessorNodeByNodeId = GetPredecessorNodeByNodeId(nodeId);
		if (predecessorNodeByNodeId != null && predecessorNodeByNodeId.State != EQuestReviewNodeState.Finished)
		{
			return false;
		}
		return true;
	}

	private static bool IsInRecallMode()
	{
		return RecallQuestModel.Instance.IsInRecallInstance();
	}

	private static QuestReviewRecallLocalState GetOrCreateRecallLocalState()
	{
		QuestReviewRecallLocalState questReviewRecallLocalState = LocalStorage.GetPlayer<QuestReviewRecallLocalState>(ELocalStoragePlayerKey.QuestReviewRecallState);
		if (questReviewRecallLocalState == null)
		{
			questReviewRecallLocalState = new QuestReviewRecallLocalState();
		}
		QuestReviewRecallLocalState questReviewRecallLocalState2 = questReviewRecallLocalState;
		if (questReviewRecallLocalState2.NodeRedDot == null)
		{
			questReviewRecallLocalState2.NodeRedDot = new Dictionary<int, bool>();
		}
		questReviewRecallLocalState2 = questReviewRecallLocalState;
		if (questReviewRecallLocalState2.NodeUnlockAnim == null)
		{
			questReviewRecallLocalState2.NodeUnlockAnim = new Dictionary<int, bool>();
		}
		questReviewRecallLocalState2 = questReviewRecallLocalState;
		if (questReviewRecallLocalState2.LineUnlockAnim == null)
		{
			questReviewRecallLocalState2.LineUnlockAnim = new Dictionary<int, bool>();
		}
		questReviewRecallLocalState2 = questReviewRecallLocalState;
		if (questReviewRecallLocalState2.LineDestroyAnim == null)
		{
			questReviewRecallLocalState2.LineDestroyAnim = new Dictionary<int, bool>();
		}
		questReviewRecallLocalState2 = questReviewRecallLocalState;
		if (questReviewRecallLocalState2.TabUnlockAnim == null)
		{
			questReviewRecallLocalState2.TabUnlockAnim = new Dictionary<int, bool>();
		}
		return questReviewRecallLocalState;
	}

	private static void SaveRecallLocalState(QuestReviewRecallLocalState state)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewRecallState, state);
	}

	public void ClearRecallLocalState()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewRecallState, new QuestReviewRecallLocalState());
	}

	public bool GetNodeFirstTimeShow(int nodeId)
	{
		if (IsInRecallMode())
		{
			if (!GetOrCreateRecallLocalState().NodeUnlockAnim.TryGetValue(nodeId, out var value))
			{
				return true;
			}
			return value;
		}
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeUnlockAnim);
		if (player != null && player.TryGetValue(nodeId, out var value2))
		{
			return value2;
		}
		return true;
	}

	public void SetNodeFirstTimeShow(int nodeId, bool value)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.NodeUnlockAnim[nodeId] = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeUnlockAnim) ?? new Dictionary<int, bool>();
			dictionary[nodeId] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewNodeUnlockAnim, dictionary);
		}
	}

	public bool GetNodeRedDot(int nodeId)
	{
		if (IsInRecallMode())
		{
			if (!GetOrCreateRecallLocalState().NodeRedDot.TryGetValue(nodeId, out var value))
			{
				return true;
			}
			return value;
		}
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeRedDot);
		if (player != null && player.TryGetValue(nodeId, out var value2))
		{
			return value2;
		}
		return true;
	}

	public void SetNodeRedDot(int nodeId, bool value)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.NodeRedDot[nodeId] = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeRedDot) ?? new Dictionary<int, bool>();
			dictionary[nodeId] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewNodeRedDot, dictionary);
		}
	}

	public bool GetLineFirstTimeShow(int lineId)
	{
		if (IsInRecallMode())
		{
			if (!GetOrCreateRecallLocalState().LineUnlockAnim.TryGetValue(lineId, out var value))
			{
				return true;
			}
			return value;
		}
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineUnlockAnim);
		if (player != null && player.TryGetValue(lineId, out var value2))
		{
			return value2;
		}
		return true;
	}

	public void SetLineFirstTimeShow(int lineId, bool value)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.LineUnlockAnim[lineId] = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineUnlockAnim) ?? new Dictionary<int, bool>();
			dictionary[lineId] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewLineUnlockAnim, dictionary);
		}
	}

	public bool GetLineFirstTimeDestroy(int lineId)
	{
		if (IsInRecallMode())
		{
			if (!GetOrCreateRecallLocalState().LineDestroyAnim.TryGetValue(lineId, out var value))
			{
				return true;
			}
			return value;
		}
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineDestroyAnim);
		if (player != null && player.TryGetValue(lineId, out var value2))
		{
			return value2;
		}
		return true;
	}

	public void SetLineFirstTimeDestroy(int lineId, bool value)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.LineDestroyAnim[lineId] = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineDestroyAnim) ?? new Dictionary<int, bool>();
			dictionary[lineId] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewLineDestroyAnim, dictionary);
		}
	}

	public bool GetLineHasFused()
	{
		if (IsInRecallMode())
		{
			return GetOrCreateRecallLocalState().NewLineHasFused;
		}
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.QuestReviewNewLineHasFused, defaultValue: false);
	}

	public void SetLineHasFused(bool value)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.NewLineHasFused = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewNewLineHasFused, value);
		}
	}

	public bool GetTabFirstTimeShow(int tabId)
	{
		if (IsInRecallMode())
		{
			if (!GetOrCreateRecallLocalState().TabUnlockAnim.TryGetValue(tabId, out var value))
			{
				return true;
			}
			return value;
		}
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewTabUnlockAnim);
		if (player != null && player.TryGetValue(tabId, out var value2))
		{
			return value2;
		}
		return true;
	}

	public void SetTabFirstTimeShow(int tabId, bool value)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.TabUnlockAnim[tabId] = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewTabUnlockAnim) ?? new Dictionary<int, bool>();
			dictionary[tabId] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewTabUnlockAnim, dictionary);
		}
	}

	public bool HasQuestLineFused()
	{
		if (IsInRecallMode())
		{
			return GetOrCreateRecallLocalState().HasFused;
		}
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.QuestReviewHasFused, defaultValue: false);
	}

	public void SetQuestLineFused(bool value = true)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.HasFused = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewHasFused, value);
		}
	}

	public bool IsFirstEntry()
	{
		if (IsInRecallMode())
		{
			return GetOrCreateRecallLocalState().MainViewEntryAnim;
		}
		return LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.QuestReviewMainViewEntryAnim) ?? true;
	}

	public void SetFirstEntry(bool value)
	{
		if (IsInRecallMode())
		{
			QuestReviewRecallLocalState orCreateRecallLocalState = GetOrCreateRecallLocalState();
			orCreateRecallLocalState.MainViewEntryAnim = value;
			SaveRecallLocalState(orCreateRecallLocalState);
		}
		else
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewMainViewEntryAnim, value);
		}
	}

	public void UpdateAllQuestReviewEntryData(IEnumerable<QuestReviewEntryInfo> dataList)
	{
		foreach (QuestReviewEntryInfo data in dataList)
		{
			GetQuestReviewEntryDataById(data.EntryId)?.UpdateByServerData(data);
		}
	}

	public void UpdateAllQuestReviewLineData(IEnumerable<QuestReviewLineInfo> dataList)
	{
		foreach (QuestReviewLineInfo data in dataList)
		{
			GetQuestReviewLineDataById(data.LineId)?.UpdateByServerData(data);
		}
	}

	public void UpdateAllQuestReviewNodeData(IEnumerable<QuestReviewNodeInfo> dataList)
	{
		foreach (QuestReviewNodeInfo data in dataList)
		{
			GetQuestReviewNodeDataById(data.NodeId)?.UpdateByServerData(data);
		}
	}

	public void UpdateAllQuestReviewTabData(IEnumerable<QuestReviewTabInfo> dataList)
	{
		foreach (QuestReviewTabInfo data in dataList)
		{
			GetQuestReviewTabDataById(data.TabId)?.UpdateByServerData(data);
		}
	}

	public static QuestReviewModel GetOrCreateInstance()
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
		_Instance = new QuestReviewModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestReviewModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
