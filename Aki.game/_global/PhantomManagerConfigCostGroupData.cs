using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class PhantomManagerConfigCostGroupData
{
	public Dictionary<int, EPhantomManagerConfigState> MainPropMap = new Dictionary<int, EPhantomManagerConfigState>();

	public Dictionary<int, EPhantomManagerConfigState> CachePropMap = new Dictionary<int, EPhantomManagerConfigState>();

	public int FetterId;

	public int Cost;

	public PhantomManagerConfigCostGroupData(int fetterId, int cost)
	{
		FetterId = fetterId;
		Cost = cost;
	}

	public void UpdateMainProp(IEnumerable<PhBaPlanAttr> attrList)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected I4, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhBaPlanAttr attr in attrList)
		{
			hashSet.Add(attr.AttrId);
			MainPropMap[attr.AttrId] = (EPhantomManagerConfigState)attr.Deal;
		}
		foreach (int key in MainPropMap.Keys)
		{
			if (!hashSet.Contains(key))
			{
				MainPropMap.Remove(key);
			}
		}
	}

	public void CacheShareProp(IEnumerable<PhBaPlanAttr> attrList)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected I4, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhBaPlanAttr attr in attrList)
		{
			hashSet.Add(attr.AttrId);
			CachePropMap[attr.AttrId] = (EPhantomManagerConfigState)attr.Deal;
		}
		foreach (int key in MainPropMap.Keys)
		{
			if (!hashSet.Contains(key))
			{
				CachePropMap[key] = EPhantomManagerConfigState.Default;
			}
		}
	}

	public void SetPropState(int mainProp, EPhantomManagerConfigState state, bool isCache)
	{
		if (isCache)
		{
			CachePropMap[mainProp] = state;
		}
		else
		{
			MainPropMap[mainProp] = state;
		}
	}

	public void DoCacheDataUpdate(bool apply)
	{
		if (apply)
		{
			foreach (KeyValuePair<int, EPhantomManagerConfigState> item in CachePropMap)
			{
				MainPropMap[item.Key] = item.Value;
			}
		}
		CachePropMap.Clear();
	}

	public (bool, List<PhBaPlanAttr>) GetCacheProtoData()
	{
		List<PhBaPlanAttr> list = new List<PhBaPlanAttr>();
		bool item = false;
		foreach (KeyValuePair<int, EPhantomManagerConfigState> item2 in MainPropMap)
		{
			if (!CachePropMap.ContainsKey(item2.Key) && item2.Value != EPhantomManagerConfigState.Default)
			{
				PhBaPlanAttr val = PhBaPlanAttr.Create();
				val.AttrId = item2.Key;
				val.Deal = (PhBaPlanAttrDeal)item2.Value;
				list.Add(val);
			}
		}
		foreach (KeyValuePair<int, EPhantomManagerConfigState> item3 in CachePropMap)
		{
			if ((!MainPropMap.ContainsKey(item3.Key) && item3.Value != EPhantomManagerConfigState.Default) || (MainPropMap.ContainsKey(item3.Key) && MainPropMap[item3.Key] != item3.Value))
			{
				item = true;
			}
			PhBaPlanAttr val2 = PhBaPlanAttr.Create();
			val2.AttrId = item3.Key;
			val2.Deal = (PhBaPlanAttrDeal)item3.Value;
			list.Add(val2);
		}
		return (item, list);
	}

	public void ResetConfig()
	{
		CachePropMap.Clear();
		foreach (KeyValuePair<int, EPhantomManagerConfigState> item in MainPropMap)
		{
			if (item.Value != EPhantomManagerConfigState.Default)
			{
				CachePropMap[item.Key] = EPhantomManagerConfigState.Default;
			}
		}
	}

	public EPhantomManagerConfigState GetPropCurrentState(int id)
	{
		if (!CachePropMap.TryGetValue(id, out var value))
		{
			return MainPropMap.GetValueOrDefault(id, EPhantomManagerConfigState.Default);
		}
		return value;
	}

	public bool GetRecommendDirty(PhantomManagePlanV2 config)
	{
		foreach (int item in config.DiscardGroupIter())
		{
			if (GetPropCurrentState(item) != EPhantomManagerConfigState.Discard)
			{
				return true;
			}
		}
		foreach (int item2 in config.LockGroupIter())
		{
			if (GetPropCurrentState(item2) != EPhantomManagerConfigState.Lock)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, EPhantomManagerConfigState> item3 in MainPropMap)
		{
			if (!config.GetDiscardGroupBytes().Contains(item3.Key) && !NoLinq.Contains<int>(config.GetLockGroupBytes(), item3.Key) && item3.Value != EPhantomManagerConfigState.Default)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, EPhantomManagerConfigState> item4 in CachePropMap)
		{
			if (!config.GetDiscardGroupBytes().Contains(item4.Key) && !NoLinq.Contains<int>(config.GetLockGroupBytes(), item4.Key) && item4.Value != EPhantomManagerConfigState.Default)
			{
				return true;
			}
		}
		return false;
	}

	public bool CacheRecommend(PhantomManagePlanV2 config)
	{
		CachePropMap.Clear();
		foreach (KeyValuePair<int, EPhantomManagerConfigState> item in MainPropMap)
		{
			if (!config.GetDiscardGroupBytes().Contains(item.Key) && !NoLinq.Contains<int>(config.GetLockGroupBytes(), item.Key) && item.Value != EPhantomManagerConfigState.Default)
			{
				CachePropMap[item.Key] = EPhantomManagerConfigState.Default;
			}
		}
		foreach (int item2 in config.DiscardGroupIter())
		{
			if (!MainPropMap.ContainsKey(item2) || MainPropMap[item2] != EPhantomManagerConfigState.Discard)
			{
				CachePropMap[item2] = EPhantomManagerConfigState.Discard;
			}
		}
		foreach (int item3 in config.LockGroupIter())
		{
			if (!MainPropMap.ContainsKey(item3) || MainPropMap[item3] != EPhantomManagerConfigState.Lock)
			{
				CachePropMap[item3] = EPhantomManagerConfigState.Lock;
			}
		}
		return CachePropMap.Count > 0;
	}

	public List<PhantomDiscardPlanPlanLogData> GetLogReport()
	{
		PhantomDiscardPlanPlanLogData phantomDiscardPlanPlanLogData = new PhantomDiscardPlanPlanLogData();
		PhantomDiscardPlanPlanLogData phantomDiscardPlanPlanLogData2 = new PhantomDiscardPlanPlanLogData();
		phantomDiscardPlanPlanLogData.i_cost = Cost;
		phantomDiscardPlanPlanLogData.i_type = 1;
		phantomDiscardPlanPlanLogData2.i_cost = Cost;
		phantomDiscardPlanPlanLogData2.i_type = 0;
		foreach (KeyValuePair<int, EPhantomManagerConfigState> item in MainPropMap)
		{
			if (item.Value == EPhantomManagerConfigState.Lock)
			{
				phantomDiscardPlanPlanLogData.s_setting.Add(item.Key);
			}
			else if (item.Value == EPhantomManagerConfigState.Discard)
			{
				phantomDiscardPlanPlanLogData2.s_setting.Add(item.Key);
			}
		}
		List<PhantomDiscardPlanPlanLogData> list = new List<PhantomDiscardPlanPlanLogData>();
		if (phantomDiscardPlanPlanLogData.s_setting.Count > 0)
		{
			list.Add(phantomDiscardPlanPlanLogData);
		}
		if (phantomDiscardPlanPlanLogData2.s_setting.Count > 0)
		{
			list.Add(phantomDiscardPlanPlanLogData2);
		}
		return list;
	}
}
