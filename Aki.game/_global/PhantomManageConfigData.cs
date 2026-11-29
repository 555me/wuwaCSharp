using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class PhantomManageConfigData
{
	private PhantomSettingType Type;

	private int Index = -1;

	private bool IsOn;

	private string Name;

	private Dictionary<int, int[]> RuleIdMapValueList = new Dictionary<int, int[]>();

	private int DisplayIndex = -1;

	public PhantomManageConfigData(int index)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Index = index;
		Name = TextConfig.Instance.GetMultiText("PhantomProject_EmptyProject");
		int filterIdConst = InventoryModel.Instance.GetFilterIdConst();
		Filter value = FilterConfig.Instance.GetFilterConfig(filterIdConst).Value;
		int[] array = value.RuleList();
		foreach (int key in array)
		{
			RuleIdMapValueList.Add(key, Array.Empty<int>());
		}
		Name = TextConfig.Instance.GetMultiText("PhantomProject_EmptyProject");
	}

	public void SetDisplayIndex(int displayIndex)
	{
		DisplayIndex = displayIndex;
	}

	public int GetDisplayIndex()
	{
		return DisplayIndex;
	}

	public int GetIndex()
	{
		return Index;
	}

	public string GetIndexString()
	{
		int num = Index + 1;
		if (num >= 10)
		{
			return num.ToString();
		}
		return $"0{num}";
	}

	public bool GetIsOn()
	{
		return IsOn;
	}

	public void SetIsOn(bool isOn)
	{
		IsOn = isOn;
	}

	public string GetName()
	{
		return Name;
	}

	public void SetName(string name)
	{
		Name = name;
	}

	public new PhantomSettingType GetType()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Type;
	}

	public int[] GetValueListByRuleId(int ruleId)
	{
		if (RuleIdMapValueList.TryGetValue(ruleId, out int[] value))
		{
			return value;
		}
		return Array.Empty<int>();
	}

	public Dictionary<int, int[]> GetRuleIdMapValueList()
	{
		return new Dictionary<int, int[]>(RuleIdMapValueList);
	}

	public void SetRuleIdMapValueList(Dictionary<int, int[]> map)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		RuleIdMapValueList.Clear();
		RuleIdMapValueList.Clear();
		int filterIdConst = InventoryModel.Instance.GetFilterIdConst();
		Filter value = FilterConfig.Instance.GetFilterConfig(filterIdConst).Value;
		int[] array = value.RuleList();
		foreach (int key in array)
		{
			if (map.TryGetValue(key, out int[] value2))
			{
				RuleIdMapValueList.Add(key, value2);
			}
			else
			{
				RuleIdMapValueList.Add(key, Array.Empty<int>());
			}
		}
	}

	public void SetType(PhantomSettingType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
	}

	public bool IsEmpty()
	{
		if (RuleIdMapValueList.Count == 0)
		{
			return true;
		}
		foreach (int[] value in RuleIdMapValueList.Values)
		{
			if (value.Length != 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsEqual(bool editSwitch, Dictionary<int, int[]>? editData)
	{
		if (editData == null || editSwitch != IsOn)
		{
			return false;
		}
		foreach (KeyValuePair<int, int[]> ruleIdMapValue in RuleIdMapValueList)
		{
			if (!editData.TryGetValue(ruleIdMapValue.Key, out int[] value))
			{
				return false;
			}
			if (value.Length != ruleIdMapValue.Value.Length)
			{
				return false;
			}
			for (int i = 0; i < value.Length; i++)
			{
				if (value[i] != ruleIdMapValue.Value[i])
				{
					return false;
				}
			}
		}
		return true;
	}

	public void Parse(OnePhantomSetting setting)
	{
		Reset(indexReset: true, nameReset: true);
		IsOn = setting.On;
		Name = setting.Name;
		Index = setting.Index;
		foreach (OneItemFilterRule rule in setting.RuleList)
		{
			if (RuleIdMapValueList.ContainsKey(rule.FilterRuleId))
			{
				int[] array = new int[rule.IdList.Count];
				rule.IdList.CopyTo(array, 0);
				RuleIdMapValueList[rule.FilterRuleId] = array;
			}
			else
			{
				int[] array2 = new int[rule.IdList.Count];
				rule.IdList.CopyTo(array2, 0);
				RuleIdMapValueList.Add(rule.FilterRuleId, array2);
			}
		}
	}

	public OnePhantomSetting Integrate()
	{
		List<OneItemFilterRule> list = new List<OneItemFilterRule>();
		foreach (KeyValuePair<int, int[]> ruleIdMapValue in RuleIdMapValueList)
		{
			OneItemFilterRule val = OneItemFilterRule.Create();
			val.FilterRuleId = ruleIdMapValue.Key;
			val.IdList.AddRange((IEnumerable<int>)ruleIdMapValue.Value);
			list.Add(val);
		}
		OnePhantomSetting val2 = OnePhantomSetting.Create();
		val2.Index = Index;
		val2.On = IsOn;
		val2.Name = Name;
		val2.RuleList.AddRange((IEnumerable<OneItemFilterRule>)list);
		return val2;
	}

	public void Reset(bool indexReset = false, bool nameReset = false)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Index = (indexReset ? (-1) : Index);
		IsOn = false;
		Name = (nameReset ? TextConfig.Instance.GetMultiText("PhantomProject_EmptyProject") : Name);
		RuleIdMapValueList.Clear();
		int filterIdConst = InventoryModel.Instance.GetFilterIdConst();
		Filter value = FilterConfig.Instance.GetFilterConfig(filterIdConst).Value;
		int[] array = value.RuleList();
		foreach (int key in array)
		{
			RuleIdMapValueList.Add(key, Array.Empty<int>());
		}
	}

	public PhantomManageConfigData Clone()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return new PhantomManageConfigData(Index)
		{
			IsOn = IsOn,
			Name = Name,
			Type = Type,
			RuleIdMapValueList = new Dictionary<int, int[]>(RuleIdMapValueList)
		};
	}
}
