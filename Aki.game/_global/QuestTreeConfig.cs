using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class QuestTreeConfig : ConfigBase
{
	private Dictionary<int, Dictionary<string, Dictionary<int, QuestTreeCustomJumpConfig>>>? CustomGotoConfigMap;

	private static QuestTreeConfig? _Instance;

	public static QuestTreeConfig Instance => _Instance;

	protected override bool OnClear()
	{
		CustomGotoConfigMap = null;
		return true;
	}

	private Dictionary<int, Dictionary<string, Dictionary<int, QuestTreeCustomJumpConfig>>> GetCustomGotoConfigMap()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (CustomGotoConfigMap == null)
		{
			Dictionary<int, Dictionary<string, Dictionary<int, QuestTreeCustomJumpConfig>>> dictionary = new Dictionary<int, Dictionary<string, Dictionary<int, QuestTreeCustomJumpConfig>>>();
			foreach (QuestTreeCustomJumpConfig item in GetAllCustomGotoConfig())
			{
				QuestTreeCustomJumpConfig current = item;
				if (!dictionary.TryGetValue(current.QuestId, out var value))
				{
					value = new Dictionary<string, Dictionary<int, QuestTreeCustomJumpConfig>>();
					dictionary[current.QuestId] = value;
				}
				if (!value.TryGetValue(current.PreConditionType, out var value2))
				{
					value2 = new Dictionary<int, QuestTreeCustomJumpConfig>();
					value[current.PreConditionType] = value2;
				}
				value2[current.ConditionIndex] = current;
			}
			CustomGotoConfigMap = dictionary;
		}
		return CustomGotoConfigMap;
	}

	public IReadOnlyList<QuestTreeChapter> GetAllChapters()
	{
		return ConfigQuestTreeChapterAll.GetConfigList(true) ?? new List<QuestTreeChapter>();
	}

	public Nullable GetChapterById(int chapterId)
	{
		return ConfigQuestTreeChapterById.GetConfig(chapterId, true);
	}

	public IReadOnlyList<QuestTreeNode> GetNodeListByChapterId(int chapterId)
	{
		return ConfigQuestTreeNodeByChapterId.GetConfigList(chapterId, true) ?? new List<QuestTreeNode>();
	}

	public Nullable GetNodeById(int nodeId)
	{
		return ConfigQuestTreeNodeById.GetConfig(nodeId, true);
	}

	public Nullable GetNodeUnlockConditionById(int unlockId)
	{
		return ConfigQuestTreeNodeUnlockById.GetConfig(unlockId, true);
	}

	public Nullable GetNodeUnlockConditionDefaultConfigByType(string type)
	{
		return ConfigNodeUnlockDefaultById.GetConfig(type, true);
	}

	public int GetMoonChasingQuestId()
	{
		return ConfigCommonParamById.GetIntConfig("MoonChasingQuestId").GetValueOrDefault();
	}

	public float GetScrollingScaleDelta()
	{
		return ConfigCommonParamById.GetFloatConfig("QuestTreeScrollingScaleDelta") ?? 0.01f;
	}

	public Nullable GetCustomGotoConfigByQuestIdAndType(int questId, string type, int conditionIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (GetCustomGotoConfigMap().TryGetValue(questId, out Dictionary<string, Dictionary<int, QuestTreeCustomJumpConfig>> value) && value.TryGetValue(type, out var value2))
		{
			if (value2.TryGetValue(conditionIndex, out var value3))
			{
				return value3;
			}
			if (value2.TryGetValue(1, out var value4))
			{
				return value4;
			}
		}
		return null;
	}

	public IReadOnlyList<QuestTreeCustomJumpConfig> GetAllCustomGotoConfig()
	{
		return ConfigQuestTreeCustomJumpConfigAll.GetConfigList(true) ?? new List<QuestTreeCustomJumpConfig>();
	}

	public static QuestTreeConfig GetOrCreateInstance()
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
		_Instance = new QuestTreeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestTreeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
