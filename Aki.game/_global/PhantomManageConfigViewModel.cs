using System;
using System.Collections.Generic;
using Aki.Protocol;

public class PhantomManageConfigViewModel : ViewModelBase<EPhantomManageConfigViewData>
{
	public PhantomManageConfigViewModel()
	{
		DataMap.Add(EPhantomManageConfigViewData.SelectType, (object)(PhantomSettingType)0);
		DataMap.Add(EPhantomManageConfigViewData.SelectIndex, null);
		DataMap.Add(EPhantomManageConfigViewData.SelectConfig, null);
		DataMap.Add(EPhantomManageConfigViewData.EditState, false);
		DataMap.Add(EPhantomManageConfigViewData.EditData, null);
		DataMap.Add(EPhantomManageConfigViewData.EditSwitch, false);
	}

	public void SetSelectType(PhantomSettingType type, bool notNotify = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetData(EPhantomManageConfigViewData.SelectType, type, notNotify);
	}

	public PhantomSettingType GetSelectType()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return (PhantomSettingType)GetData(EPhantomManageConfigViewData.SelectType);
	}

	public void SetSelectIndex(PhantomSettingType type, int index, bool notNotify = false)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<PhantomSettingType, int> dictionary = GetData(EPhantomManageConfigViewData.SelectIndex) as Dictionary<PhantomSettingType, int>;
		if (dictionary == null)
		{
			dictionary = new Dictionary<PhantomSettingType, int>();
		}
		if (dictionary.ContainsKey(type))
		{
			dictionary[type] = index;
		}
		else
		{
			dictionary.Add(type, index);
		}
		SetData(EPhantomManageConfigViewData.SelectIndex, dictionary, notNotify);
	}

	public int GetSelectIndex(PhantomSettingType type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!(GetData(EPhantomManageConfigViewData.SelectIndex) is Dictionary<PhantomSettingType, int> dictionary))
		{
			return 0;
		}
		if (dictionary.TryGetValue(type, out var value))
		{
			return value;
		}
		return 0;
	}

	public void SetSelectConfig(PhantomManageConfigData config, bool notNotify = false)
	{
		SetData(EPhantomManageConfigViewData.SelectConfig, config, notNotify);
	}

	public PhantomManageConfigData GetSelectConfig()
	{
		return GetData(EPhantomManageConfigViewData.SelectConfig) as PhantomManageConfigData;
	}

	public bool GetEditState()
	{
		return (bool)GetData(EPhantomManageConfigViewData.EditState);
	}

	public void SetEditState(bool state, bool notNotify = false)
	{
		SetData(EPhantomManageConfigViewData.EditState, state, notNotify);
	}

	public void InitEditDataSwitch(PhantomManageConfigData data, bool notNotify = false)
	{
		SetData(EPhantomManageConfigViewData.EditSwitch, data.GetIsOn(), notNotify);
		SetData(EPhantomManageConfigViewData.EditData, data.GetRuleIdMapValueList(), notNotify);
	}

	public void SetEditSwitch(bool isOn, bool notNotify = false)
	{
		SetData(EPhantomManageConfigViewData.EditSwitch, isOn, notNotify);
	}

	public bool GetEditSwitch()
	{
		return (bool)GetData(EPhantomManageConfigViewData.EditSwitch);
	}

	public Dictionary<int, int[]>? GetEditData()
	{
		return GetData(EPhantomManageConfigViewData.EditData) as Dictionary<int, int[]>;
	}

	public Dictionary<int, int[]>? GetEditDataByRuleId(int ruleId)
	{
		if (!(GetData(EPhantomManageConfigViewData.EditData) is Dictionary<int, int[]> dictionary))
		{
			return null;
		}
		Dictionary<int, int[]> dictionary2 = new Dictionary<int, int[]>();
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			if (ruleId == item.Key)
			{
				dictionary2.Add(item.Key, item.Value);
				return dictionary2;
			}
		}
		return null;
	}

	public void SetEditDataById(int ruleId, int value, bool isAdd, bool notNotify = false)
	{
		int[] arr = ((!GetEditDataByRuleId(ruleId).TryGetValue(ruleId, out int[] value2)) ? Array.Empty<int>() : value2);
		arr = (isAdd ? AddNumber(arr, value) : RemoveNumber(arr, value));
		Dictionary<int, int[]> dictionary = GetData(EPhantomManageConfigViewData.EditData) as Dictionary<int, int[]>;
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			if (ruleId == item.Key)
			{
				dictionary[item.Key] = arr;
			}
		}
		if (!notNotify)
		{
			Notify(EPhantomManageConfigViewData.EditData);
		}
	}

	public void SetEditDataByIdList(int ruleId, int[] valueList, bool notNotify = false)
	{
		Dictionary<int, int[]> dictionary = GetData(EPhantomManageConfigViewData.EditData) as Dictionary<int, int[]>;
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			if (ruleId == item.Key)
			{
				dictionary[item.Key] = valueList;
			}
		}
		if (!notNotify)
		{
			Notify(EPhantomManageConfigViewData.EditData);
		}
	}

	private int[] RemoveNumber(int[] arr, int value)
	{
		List<int> list = new List<int>();
		foreach (int num in arr)
		{
			if (num != value)
			{
				list.Add(num);
			}
		}
		return list.ToArray();
	}

	private int[] AddNumber(int[] arr, int value)
	{
		if (!new HashSet<int>(arr).Contains(value))
		{
			return new List<int>(arr) { value }.ToArray();
		}
		return arr;
	}
}
