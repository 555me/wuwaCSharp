using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;

public class SortResultData : IStaticVariableResetter
{
	private int ConfigIdInternal;

	private SortViewBaseSort? SelectBaseSort;

	private Dictionary<int, string>? SelectAttributeSort;

	private bool IsAscending;

	private static int IncrementId;

	public readonly int UniqueId;

	public int ConfigId => ConfigIdInternal;

	static SortResultData()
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

	public SortResultData()
	{
		UniqueId = ++IncrementId;
	}

	public void SetConfigId(int configId)
	{
		ConfigIdInternal = configId;
	}

	public void SetSelectBaseSort(SortViewBaseSort baseSort)
	{
		SelectBaseSort = baseSort;
	}

	public void SetSelectAttributeSort(Dictionary<int, string> attributeSort)
	{
		SelectAttributeSort = attributeSort;
	}

	public SortViewBaseSort? GetSelectBaseSort()
	{
		return SelectBaseSort;
	}

	public Dictionary<int, string>? GetSelectAttributeSort()
	{
		return SelectAttributeSort;
	}

	public void SetIsAscending(bool value)
	{
		IsAscending = value;
	}

	public bool GetIsAscending()
	{
		return IsAscending;
	}

	public HashSet<int> GetAllSelectRuleSet()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		Nullable sortConfig = SortConfig.Instance.GetSortConfig(ConfigId);
		Sort value = sortConfig.Value;
		int[] array = value.FrontSortList();
		foreach (int item in array)
		{
			hashSet.Add(item);
		}
		hashSet.Add(SelectBaseSort.RuleId);
		if (SelectAttributeSort != null)
		{
			foreach (int key in SelectAttributeSort.Keys)
			{
				hashSet.Add(key);
			}
		}
		value = sortConfig.Value;
		array = value.LastSortList();
		foreach (int item2 in array)
		{
			hashSet.Add(item2);
		}
		return hashSet;
	}

	public string ShowAllSortContent()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SelectBaseSort.RuleName);
		stringBuilder.Append(',');
		if (SelectAttributeSort != null)
		{
			foreach (string value in SelectAttributeSort.Values)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(',');
			}
		}
		stringBuilder.Length = ((stringBuilder.Length > 0) ? (stringBuilder.Length - 1) : 0);
		return stringBuilder.ToString();
	}

	public SortStorageData ConvertToStorageData()
	{
		SortStorageData sortStorageData = new SortStorageData
		{
			ConfigId = ConfigId,
			IsAscending = IsAscending
		};
		SortViewBaseSort selectBaseSort = GetSelectBaseSort();
		if (selectBaseSort != null)
		{
			sortStorageData.SelectBaseSort = selectBaseSort.RuleId;
		}
		Dictionary<int, string> selectAttributeSort = GetSelectAttributeSort();
		if (selectAttributeSort != null)
		{
			List<int> selectAttributeSort2 = new List<int>(selectAttributeSort.Keys);
			sortStorageData.SelectAttributeSort = selectAttributeSort2;
		}
		return sortStorageData;
	}
}
