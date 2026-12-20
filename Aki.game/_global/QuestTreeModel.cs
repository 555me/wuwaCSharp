using System;
using System.Collections.Generic;
using Aki.Config;

[Model(0)]
public class QuestTreeModel : ModelBase
{
	private readonly Dictionary<int, QuestTreeChapterData> ChapterDataMap = new Dictionary<int, QuestTreeChapterData>();

	public QuestTreeMainViewModel ViewModelMain = QuestTreeMainViewModel.Create();

	public QuestTreeChapterViewModel ViewModelChapter = QuestTreeChapterViewModel.Create();

	private QuestTreeNodeData? DummyQuestTreeNodeData;

	private readonly HashSet<int> ServerUnlockedChapterIds = new HashSet<int>();

	private readonly HashSet<int> ServerUnlockedNodeIds = new HashSet<int>();

	private static QuestTreeModel? _Instance;

	public static QuestTreeModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		foreach (QuestTreeChapter allChapter in QuestTreeConfig.Instance.GetAllChapters())
		{
			QuestTreeChapterData questTreeChapterData = QuestTreeChapterData.Create(allChapter);
			ChapterDataMap[questTreeChapterData.Id] = questTreeChapterData;
		}
		return true;
	}

	protected override bool OnClear()
	{
		foreach (QuestTreeChapterData value in ChapterDataMap.Values)
		{
			value.Clear();
		}
		ChapterDataMap.Clear();
		ViewModelMain.Clear();
		ServerUnlockedChapterIds.Clear();
		ServerUnlockedNodeIds.Clear();
		return true;
	}

	public void UpdateServerUnlockInfo(IReadOnlyList<int> chapterIds, IReadOnlyList<int> nodeIds)
	{
		ServerUnlockedChapterIds.Clear();
		foreach (int chapterId in chapterIds)
		{
			ServerUnlockedChapterIds.Add(chapterId);
		}
		ServerUnlockedNodeIds.Clear();
		foreach (int nodeId in nodeIds)
		{
			ServerUnlockedNodeIds.Add(nodeId);
		}
	}

	public bool IsNodeUnlockedByServer(int nodeId)
	{
		return ServerUnlockedNodeIds.Contains(nodeId);
	}

	public bool IsChapterUnlockedByServer(int chapterId)
	{
		return ServerUnlockedChapterIds.Contains(chapterId);
	}

	public QuestTreeChapterData? GetChapterDataById(int id)
	{
		return ChapterDataMap.GetValueOrDefault(id);
	}

	public List<QuestTreeChapterData> GetAllChapterData()
	{
		return new List<QuestTreeChapterData>(ChapterDataMap.Values);
	}

	public List<QuestTreeChapterData> GetVisibleChapterDataList()
	{
		List<QuestTreeChapterData> list = new List<QuestTreeChapterData>();
		List<QuestTreeChapterData> allChapterData = GetAllChapterData();
		int i = 0;
		int num = allChapterData.Count - 1;
		while (num >= 0 && !allChapterData[num].IsUnlock)
		{
			num--;
		}
		for (; i < allChapterData.Count && i <= num + 1; i++)
		{
			QuestTreeChapterData item = allChapterData[i];
			list.Add(item);
		}
		return list;
	}

	public List<QuestTreeNodeData> GetAllAcceptableNodeList()
	{
		List<QuestTreeNodeData> list = new List<QuestTreeNodeData>();
		foreach (QuestTreeChapterData value in ChapterDataMap.Values)
		{
			foreach (QuestTreeNodeData acceptableNode in value.GetAcceptableNodeList(onlyMainAndRole: true))
			{
				list.Add(acceptableNode);
			}
		}
		return list;
	}

	public QuestTreeChapterData? GetCurTrackingChapterData()
	{
		foreach (QuestTreeChapterData value in ChapterDataMap.Values)
		{
			if (value.IsTracking)
			{
				return value;
			}
		}
		return null;
	}

	public QuestTreeNodeData GetOrCreateDummyQuestTreeNodeData(QuestTreeNode dummyConfig)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (DummyQuestTreeNodeData == null)
		{
			DummyQuestTreeNodeData = QuestTreeNodeData.CreateDummyNode(dummyConfig);
		}
		return DummyQuestTreeNodeData;
	}

	public QuestTreeNodeData? GetNodeDataFromQuestId(int questId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		foreach (QuestTreeChapterData value in ChapterDataMap.Values)
		{
			foreach (QuestTreeNodeData value2 in value.NodeMap.Values)
			{
				QuestTreeNode config = value2.Config;
				if (config.NodeType != 3)
				{
					config = value2.Config;
					if (config.GetQuestArrayBytes().Contains(questId))
					{
						return value2;
					}
				}
			}
		}
		return null;
	}

	public QuestTreeNodeData? GetNodeDataFromNodeId(int nodeId)
	{
		foreach (QuestTreeChapterData value in ChapterDataMap.Values)
		{
			QuestTreeNodeData valueOrDefault = value.NodeMap.GetValueOrDefault(nodeId);
			if (valueOrDefault != null)
			{
				return valueOrDefault;
			}
		}
		return null;
	}

	public static QuestTreeModel GetOrCreateInstance()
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
		_Instance = new QuestTreeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestTreeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
