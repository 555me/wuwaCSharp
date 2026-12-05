using System;
using System.Collections.Generic;
using Aki.Config;

public class QuestTreeChapterData
{
	public int Id;

	public Nullable Config;

	public Dictionary<int, QuestTreeNodeData> NodeMap = new Dictionary<int, QuestTreeNodeData>();

	public bool IsUnlock
	{
		get
		{
			foreach (QuestTreeNodeData value in NodeMap.Values)
			{
				if (value.State > EQuestTreeNodeState.Locked)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsTracking
	{
		get
		{
			foreach (QuestTreeNodeData value in NodeMap.Values)
			{
				if (value.IsTracking)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasAvailableQuest
	{
		get
		{
			foreach (QuestTreeNodeData value in NodeMap.Values)
			{
				if (value.State == EQuestTreeNodeState.Available)
				{
					return true;
				}
			}
			return false;
		}
	}

	public (int, int) Progress
	{
		get
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			int num2 = NodeMap.Count;
			foreach (QuestTreeNodeData value in NodeMap.Values)
			{
				QuestTreeNode config;
				if (value.State == EQuestTreeNodeState.Finished)
				{
					config = value.Config;
					if (config.NodeType != 3)
					{
						num++;
					}
				}
				config = value.Config;
				if (config.NodeType == 3 || (value.IsMoonChasingQuest() && value.State == EQuestTreeNodeState.None))
				{
					num2--;
				}
			}
			return (num, num2);
		}
	}

	public string Image
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (IsUnlock)
			{
				QuestTreeChapter value = Config.Value;
				return value.Image;
			}
			EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_QuestTree_Chapter_Nv_Small");
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_QuestTree_Chapter_Nan_Small");
			if (playerGender != EPlayerGender.Female)
			{
				return resourcePath2;
			}
			return resourcePath;
		}
	}

	protected QuestTreeChapterData()
	{
	}

	public static QuestTreeChapterData Create(QuestTreeChapter config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		QuestTreeChapterData questTreeChapterData = new QuestTreeChapterData();
		questTreeChapterData.Config = config;
		questTreeChapterData.Id = config.Id;
		foreach (QuestTreeNode item in QuestTreeConfig.Instance.GetNodeListByChapterId(config.Id))
		{
			QuestTreeNodeData questTreeNodeData = QuestTreeNodeData.Create(item);
			questTreeChapterData.NodeMap[questTreeNodeData.Id] = questTreeNodeData;
		}
		foreach (QuestTreeNodeData value in questTreeChapterData.NodeMap.Values)
		{
			QuestTreeNode config2 = value.Config;
			Span<int> includeNodesBytes = config2.GetIncludeNodesBytes();
			for (int i = 0; i < includeNodesBytes.Length; i++)
			{
				int key = includeNodesBytes[i];
				questTreeChapterData.NodeMap.GetValueOrDefault(key)?.SetBelongedNode(value);
			}
		}
		return questTreeChapterData;
	}

	public void Clear()
	{
		foreach (QuestTreeNodeData value in NodeMap.Values)
		{
			value.Clear();
		}
		NodeMap.Clear();
	}

	public List<QuestTreeNodeData> GetAvailableNodeList()
	{
		List<QuestTreeNodeData> list = new List<QuestTreeNodeData>();
		foreach (QuestTreeNodeData value in NodeMap.Values)
		{
			if (value.State == EQuestTreeNodeState.Available)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<QuestTreeNodeData> GetMainNodeList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		List<QuestTreeNodeData> list = new List<QuestTreeNodeData>();
		QuestTreeNodeData questTreeNodeData = null;
		QuestTreeNode config;
		foreach (QuestTreeNodeData value in NodeMap.Values)
		{
			config = value.Config;
			if (config.QuestType == 1 && value.State != EQuestTreeNodeState.None && value.PreQuestNodes.Count == 0)
			{
				questTreeNodeData = value;
				break;
			}
		}
		if (questTreeNodeData == null)
		{
			return list;
		}
		list.Add(questTreeNodeData);
		QuestTreeNodeData nextQuestNode = questTreeNodeData.NextQuestNode;
		while (nextQuestNode != null && nextQuestNode.State != EQuestTreeNodeState.None)
		{
			list.Add(nextQuestNode);
			nextQuestNode = nextQuestNode.NextQuestNode;
		}
		QuestTreeNodeData questTreeNodeData2 = list[list.Count - 1];
		config = questTreeNodeData2.Config;
		if (!config.IsChapterEnding && questTreeNodeData2.State == EQuestTreeNodeState.Finished)
		{
			list.Add(QuestTreeModel.Instance.GetOrCreateDummyQuestTreeNodeData(questTreeNodeData2.Config));
		}
		return list;
	}

	public List<List<QuestTreeNodeData>> GetNoParentNodeGroupList()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, List<QuestTreeNodeData>> dictionary = new Dictionary<int, List<QuestTreeNodeData>>();
		foreach (QuestTreeNodeData value in NodeMap.Values)
		{
			QuestTreeNode config = value.Config;
			if (config.QuestType == 1 || value.BelongedNode != null || value.PreQuestNodes.Count > 0)
			{
				continue;
			}
			config = value.Config;
			if (config.SortOrder > 0)
			{
				config = value.Config;
				int nextNode = config.NextNode;
				if (!dictionary.ContainsKey(nextNode))
				{
					dictionary.Add(nextNode, new List<QuestTreeNodeData>());
				}
				dictionary.GetValueOrDefault(nextNode).Add(value);
			}
		}
		foreach (List<QuestTreeNodeData> value2 in dictionary.Values)
		{
			value2.Sort((QuestTreeNodeData a, QuestTreeNodeData b) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				QuestTreeNode config2 = a.Config;
				int sortOrder = config2.SortOrder;
				config2 = b.Config;
				return sortOrder - config2.SortOrder;
			});
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort((int a, int b) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			QuestTreeNodeData? valueOrDefault = NodeMap.GetValueOrDefault(a);
			int num;
			QuestTreeNode config2;
			if (valueOrDefault == null)
			{
				num = 0;
			}
			else
			{
				config2 = valueOrDefault.Config;
				num = config2.SortOrder;
			}
			QuestTreeNodeData? valueOrDefault2 = NodeMap.GetValueOrDefault(b);
			int num2;
			if (valueOrDefault2 == null)
			{
				num2 = 0;
			}
			else
			{
				config2 = valueOrDefault2.Config;
				num2 = config2.SortOrder;
			}
			return num - num2;
		});
		List<List<QuestTreeNodeData>> list2 = new List<List<QuestTreeNodeData>>();
		foreach (int item in list)
		{
			list2.Add(dictionary[item]);
		}
		return list2;
	}

	public QuestTreeNodeData? GetDefaultLocatingNode()
	{
		foreach (QuestTreeNodeData value in NodeMap.Values)
		{
			if (value.IsTracking)
			{
				return value;
			}
		}
		List<QuestTreeNodeData> mainNodeList = GetMainNodeList();
		if (mainNodeList.Count <= 0)
		{
			return null;
		}
		return mainNodeList[mainNodeList.Count - 1];
	}

	public List<QuestTreeNodeData> GetAcceptableNodeList()
	{
		List<QuestTreeNodeData> list = new List<QuestTreeNodeData>();
		foreach (QuestTreeNodeData value in NodeMap.Values)
		{
			if (value.State == EQuestTreeNodeState.Available)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public QuestTreeNodeData? GetCurTrackingNode()
	{
		foreach (QuestTreeNodeData value in NodeMap.Values)
		{
			if (value.IsTracking)
			{
				return value;
			}
		}
		return null;
	}
}
