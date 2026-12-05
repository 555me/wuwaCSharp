using System;
using System.Collections.Generic;
using System.Text;
using FilterDefine;

public class FilterResultData : IStaticVariableResetter
{
	private static int IncrementId;

	private int ConfigIdInternal;

	private Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> SelectRuleMap = new Dictionary<FilterDefine.EFilterType, Dictionary<int, string>>();

	public readonly int UniqueId = -1;

	public int ConfigId => ConfigIdInternal;

	static FilterResultData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		IncrementId = 0;
	}

	public FilterResultData()
	{
		UniqueId = ++IncrementId;
	}

	public void SetConfigId(int configId)
	{
		ConfigIdInternal = configId;
	}

	public void AddSingleRuleData(FilterDefine.EFilterType filterType, int key, string value)
	{
		if (!SelectRuleMap.TryGetValue(filterType, out Dictionary<int, string> value2))
		{
			value2 = new Dictionary<int, string>();
		}
		value2[key] = value;
		SelectRuleMap[filterType] = value2;
	}

	public void SetSelectRuleData(FilterDefine.EFilterType filterType, Dictionary<int, string> filterIdSet)
	{
		SelectRuleMap[filterType] = filterIdSet;
	}

	public void SetRuleData(Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> data)
	{
		SelectRuleMap = data;
	}

	public Dictionary<int, string>? GetSelectRuleDataById(FilterDefine.EFilterType filterType)
	{
		if (SelectRuleMap.TryGetValue(filterType, out Dictionary<int, string> value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> GetSelectRuleData()
	{
		return SelectRuleMap;
	}

	public void ClearSelectRuleData()
	{
		SelectRuleMap.Clear();
	}

	public string ShowAllFilterContent()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Dictionary<int, string> value3 in SelectRuleMap.Values)
		{
			foreach (KeyValuePair<int, string> item in value3)
			{
				int key = item.Key;
				string value = item.Value;
				int mainAttributeCost = PhantomBattleModel.Instance.GetMainAttributeCost(key);
				string value2 = value;
				if (mainAttributeCost != 0)
				{
					string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("PhantomFilterCostSuffix");
					value2 = value + StringUtils.Format(configTextByKey, new string[1] { mainAttributeCost.ToString() });
				}
				stringBuilder.Append(value2);
				stringBuilder.Append(',');
			}
		}
		stringBuilder.Length = ((stringBuilder.Length > 0) ? (stringBuilder.Length - 1) : 0);
		return stringBuilder.ToString();
	}

	public FilterStorageData ConvertToStorageData()
	{
		Dictionary<FilterDefine.EFilterType, List<int>> dictionary = new Dictionary<FilterDefine.EFilterType, List<int>>();
		foreach (KeyValuePair<FilterDefine.EFilterType, Dictionary<int, string>> item in SelectRuleMap)
		{
			List<int> list = new List<int>();
			foreach (int key in item.Value.Keys)
			{
				list.Add(key);
			}
			dictionary.Add(item.Key, list);
		}
		return new FilterStorageData
		{
			ConfigId = ConfigId,
			SelectRuleMap = dictionary
		};
	}
}
