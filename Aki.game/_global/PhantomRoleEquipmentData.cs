using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class PhantomRoleEquipmentData
{
	private int RoleId;

	private int[] PhantomItemIncrId;

	private RolePhantomPropInfo? Prop;

	public PhantomRoleEquipmentData()
	{
		PhantomItemIncrId = new int[5];
	}

	public void Phrase(object data)
	{
		RolePhantomEquipInfo val = (RolePhantomEquipInfo)((data is RolePhantomEquipInfo) ? data : null);
		if (val != null)
		{
			RoleId = val.RoleId;
			if (val.PhantomItemIncrId != null)
			{
				int[] array = new int[val.PhantomItemIncrId.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = val.PhantomItemIncrId[i];
				}
				PhantomItemIncrId = array;
			}
			else
			{
				PhantomItemIncrId = new int[5];
			}
		}
		else
		{
			RolePhantomPropInfo val2 = (RolePhantomPropInfo)((data is RolePhantomPropInfo) ? data : null);
			if (val2 != null)
			{
				Prop = val2;
			}
		}
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public void RemoveIncrIdLocal(int uniqueId)
	{
		if (uniqueId > 0)
		{
			int num = Array.IndexOf(PhantomItemIncrId, uniqueId);
			if (num >= 0)
			{
				PhantomItemIncrId[num] = 0;
			}
		}
	}

	public List<int> GetIncrIdList()
	{
		return new List<int>(PhantomItemIncrId);
	}

	public RolePhantomPropInfo? GetPropData()
	{
		return Prop;
	}

	public bool CheckPhantomIsMain(int uniqueId)
	{
		if (PhantomItemIncrId.Length == 0)
		{
			return false;
		}
		return PhantomItemIncrId[0] == uniqueId;
	}

	public bool CheckPhantomIsSub(int uniqueId)
	{
		if (PhantomItemIncrId.Length == 0)
		{
			return false;
		}
		if (PhantomItemIncrId[0] != uniqueId)
		{
			return Array.IndexOf(PhantomItemIncrId, uniqueId) >= 0;
		}
		return false;
	}

	public bool CheckMonsterIsEquip(int monsterId)
	{
		int num = PhantomItemIncrId.Length;
		for (int i = 0; i < num; i++)
		{
			PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(PhantomItemIncrId[i]);
			if (phantomItemDataByUniqueId != null && phantomItemDataByUniqueId.GetMonsterId() == monsterId)
			{
				return true;
			}
		}
		return false;
	}

	public int GetPhantomIndex(int uniqueId)
	{
		int num = PhantomItemIncrId.Length;
		for (int i = 0; i < num; i++)
		{
			if (PhantomItemIncrId[i] == uniqueId)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetIndexPhantomId(int index)
	{
		if (PhantomItemIncrId.Length <= index)
		{
			return 0;
		}
		return PhantomItemIncrId[index];
	}

	public int GetSumEquipLevel()
	{
		int num = 0;
		int[] phantomItemIncrId = PhantomItemIncrId;
		foreach (int uniqueId in phantomItemIncrId)
		{
			PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(uniqueId);
			if (phantomItemDataByUniqueId != null)
			{
				num += phantomItemDataByUniqueId.GetPhantomLevel();
			}
		}
		return num;
	}

	public int GetAverageEquipLevel()
	{
		int num = PhantomItemIncrId.Length;
		if (num <= 0)
		{
			return 0;
		}
		return GetSumEquipLevel() / num;
	}

	public EEquipType GetPhantomOperationState(int index, int uniqueId)
	{
		int num = PhantomItemIncrId[index];
		if (num == 0)
		{
			return EEquipType.Equip;
		}
		if (num == uniqueId)
		{
			return EEquipType.UnEquip;
		}
		return EEquipType.Replace;
	}

	public int GetCombinationActiveNum(List<int> monsterIdList)
	{
		int num = 0;
		List<int> list = new List<int>();
		foreach (int monsterId in monsterIdList)
		{
			foreach (int incrId in GetIncrIdList())
			{
				PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(incrId);
				if (phantomItemDataByUniqueId != null && monsterId == phantomItemDataByUniqueId.GetMonsterId() && !list.Contains(monsterId))
				{
					list.Add(monsterId);
					num++;
				}
			}
		}
		return monsterIdList.Count - num;
	}

	public List<AttrListScrollData> GetPropDetailAttributeList()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionMainViewExtraAttribute");
		List<AttrListScrollData> propShowAttributeList = GetPropShowAttributeList();
		int count = propShowAttributeList.Count;
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		bool flag = false;
		foreach (int item in intArrayConfig)
		{
			flag = false;
			for (int i = 0; i < count; i++)
			{
				if (propShowAttributeList[i].Id == item)
				{
					list.Add(propShowAttributeList[i]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item);
				PropertyIndex value = propertyIndexInfo.Value;
				list.Add(new RoleAttrListScrollData(item, 0.0, 0.0, value.Priority, isRatio: false, CommonComponentDefine.EAttributeType.PhantomType));
			}
		}
		return list;
	}

	public List<AttrListScrollData> GetPropShowAttributeList()
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		RolePhantomPropInfo? prop = Prop;
		if (((prop != null) ? prop.BaseProp : null) != null)
		{
			foreach (ArrayIntInt item in Prop.BaseProp)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		RolePhantomPropInfo? prop2 = Prop;
		if (((prop2 != null) ? prop2.AddProp : null) != null)
		{
			foreach (ArrayIntInt item2 in Prop.AddProp)
			{
				dictionary2[item2.Key] = item2.Value;
				if (!dictionary.ContainsKey(item2.Key))
				{
					dictionary[item2.Key] = 0;
				}
			}
		}
		List<int> list2 = new List<int>(dictionary.Keys);
		int count = list2.Count;
		for (int i = 0; i < count; i++)
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(list2[i]);
			if (!dictionary2.TryGetValue(list2[i], out var value))
			{
				value = 0;
			}
			int id = list2[i];
			double baseValue = dictionary[list2[i]];
			double addValue = value;
			PropertyIndex value2 = propertyIndexInfo.Value;
			list.Add(new RoleAttrListScrollData(id, baseValue, addValue, value2.Priority, isRatio: false, CommonComponentDefine.EAttributeType.PhantomType));
		}
		return list;
	}

	public bool CheckHasEmpty()
	{
		if (PhantomItemIncrId == null)
		{
			return false;
		}
		return Array.FindIndex(PhantomItemIncrId, (int x) => x == 0) >= 0;
	}

	public int GetEquippedNum()
	{
		if (PhantomItemIncrId == null)
		{
			return 0;
		}
		int num = 0;
		int[] phantomItemIncrId = PhantomItemIncrId;
		for (int i = 0; i < phantomItemIncrId.Length; i++)
		{
			if (phantomItemIncrId[i] > 0)
			{
				num++;
			}
		}
		return num;
	}
}
