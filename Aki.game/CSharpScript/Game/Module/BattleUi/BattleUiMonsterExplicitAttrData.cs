using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiMonsterExplicitAttrData
{
	private const int ENABLE_DUNGEON_SUB_TYPE_PARAM_ID = 100001;

	private const int MAX_SHOW_COUNT_PARAM_ID = 100002;

	public List<MonsterExplicitAttrRuleData> RuleDataList = new List<MonsterExplicitAttrRuleData>();

	private Dictionary<int, MonsterExplicitAttrData> AttrDataMap = new Dictionary<int, MonsterExplicitAttrData>();

	private int[]? EnableDungeonSubTypeList;

	private int MaxShowCount = 10;

	private int CurShowCount;

	public void Init()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		MonsterExplicitAttrParam value = ConfigMonsterExplicitAttrParamById.GetConfig(100001, true).Value;
		EnableDungeonSubTypeList = value.GetIntParamListArray();
		InitMaxShowCount();
		InitMonsterExplicitAttrRule();
	}

	public void Clear()
	{
		RuleDataList.Clear();
		CurShowCount = 0;
	}

	public void OnLeaveLevel()
	{
		CurShowCount = 0;
	}

	public bool TryAcquireShow()
	{
		if (CurShowCount >= MaxShowCount)
		{
			return false;
		}
		CurShowCount++;
		return true;
	}

	public void ReleaseShow()
	{
		CurShowCount--;
	}

	private void InitMaxShowCount()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMonsterExplicitAttrParamById.GetConfig(100002, true);
		if (config.HasValue)
		{
			MonsterExplicitAttrParam value = config.Value;
			if (value.IntParamListLength > 0)
			{
				value = config.Value;
				MaxShowCount = value.IntParamList(0);
			}
		}
	}

	public int[] GetEnableDungeonSubTypeList()
	{
		return EnableDungeonSubTypeList;
	}

	public MonsterExplicitAttrData? GetAttrData(int id)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		MonsterExplicitAttrData valueOrDefault = AttrDataMap.GetValueOrDefault(id);
		if (valueOrDefault != null)
		{
			return valueOrDefault;
		}
		Nullable config = ConfigMonsterExplicitAttrById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return null;
		}
		valueOrDefault = new MonsterExplicitAttrData();
		MonsterExplicitAttrData monsterExplicitAttrData = valueOrDefault;
		MonsterExplicitAttr value = config.Value;
		monsterExplicitAttrData.Id = value.Id;
		MonsterExplicitAttrData monsterExplicitAttrData2 = valueOrDefault;
		value = config.Value;
		monsterExplicitAttrData2.AttrId = value.AttrId;
		value = config.Value;
		int attrRangeListLength = value.AttrRangeListLength;
		for (int i = 0; i < attrRangeListLength; i++)
		{
			value = config.Value;
			Nullable val = value.AttrRangeList(i);
			if (val.HasValue)
			{
				IntArray value2 = val.Value;
				if (value2.ArrayIntLength == 2)
				{
					List<(int Lower, int Upper)> attrRangeList = valueOrDefault.AttrRangeList;
					value2 = val.Value;
					int item = value2.ArrayInt(0);
					value2 = val.Value;
					attrRangeList.Add((item, value2.ArrayInt(1)));
					continue;
				}
			}
			valueOrDefault.AttrRangeList.Add((0, 0));
		}
		value = config.Value;
		attrRangeListLength = value.PathLength;
		for (int j = 0; j < attrRangeListLength; j++)
		{
			List<string> pathList = valueOrDefault.PathList;
			value = config.Value;
			pathList.Add(value.Path(j));
		}
		MonsterExplicitAttrData monsterExplicitAttrData3 = valueOrDefault;
		value = config.Value;
		monsterExplicitAttrData3.IconType = value.IconType;
		AttrDataMap.Add(valueOrDefault.Id, valueOrDefault);
		return valueOrDefault;
	}

	private void InitMonsterExplicitAttrRule()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		RuleDataList.Clear();
		IReadOnlyList<MonsterExplicitAttrRule> configList = ConfigMonsterExplicitAttrRuleAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (MonsterExplicitAttrRule item in configList)
		{
			MonsterExplicitAttrRule current = item;
			MonsterExplicitAttrRuleData monsterExplicitAttrRuleData = new MonsterExplicitAttrRuleData();
			monsterExplicitAttrRuleData.ConfigId = current.Id;
			int attrIdListLength = current.AttrIdListLength;
			for (int i = 0; i < attrIdListLength; i++)
			{
				monsterExplicitAttrRuleData.AttrDataIdList.Add(current.AttrIdList(i));
			}
			monsterExplicitAttrRuleData.RuleType = (EMonsterExplicitAttrRuleType)current.RuleType;
			monsterExplicitAttrRuleData.Priority = current.Priority;
			RuleDataList.Add(monsterExplicitAttrRuleData);
		}
		RuleDataList.Sort((MonsterExplicitAttrRuleData a, MonsterExplicitAttrRuleData b) => a.Priority - b.Priority);
	}
}
