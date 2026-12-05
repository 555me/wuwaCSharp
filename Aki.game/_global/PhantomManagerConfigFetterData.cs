using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class PhantomManagerConfigFetterData
{
	protected readonly Dictionary<int, PhantomManagerConfigCostGroupData> CostMap = new Dictionary<int, PhantomManagerConfigCostGroupData>();

	public int FetterId;

	public PhantomManagerConfigFetterData(int fetterId)
	{
		FetterId = fetterId;
	}

	public void UpdateMainPropMap(IEnumerable<PhBaOneCostPlan> mainPropData)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhBaOneCostPlan mainPropDatum in mainPropData)
		{
			hashSet.Add((int)mainPropDatum.CostType);
			TryInitCost((int)mainPropDatum.CostType);
			CostMap[(int)mainPropDatum.CostType].UpdateMainProp((IEnumerable<PhBaPlanAttr>)mainPropDatum.AttrList);
		}
		foreach (KeyValuePair<int, PhantomManagerConfigCostGroupData> item in CostMap)
		{
			if (!hashSet.Contains(item.Key))
			{
				item.Value.UpdateMainProp(new List<PhBaPlanAttr>());
			}
		}
	}

	public void CacheSharePropMap(IEnumerable<PhBaOneCostPlan> propData)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhBaOneCostPlan propDatum in propData)
		{
			hashSet.Add((int)propDatum.CostType);
			TryInitCost((int)propDatum.CostType);
			CostMap[(int)propDatum.CostType].CacheShareProp((IEnumerable<PhBaPlanAttr>)propDatum.AttrList);
		}
		foreach (KeyValuePair<int, PhantomManagerConfigCostGroupData> item in CostMap)
		{
			if (!hashSet.Contains(item.Key))
			{
				item.Value.CacheShareProp(new List<PhBaPlanAttr>());
			}
		}
	}

	public void TryInitCost(int cost)
	{
		if (!CostMap.ContainsKey(cost))
		{
			CostMap[cost] = new PhantomManagerConfigCostGroupData(FetterId, cost);
		}
	}

	public EPhantomManagerConfigState GetPropCurrentState(IPhantomManagerConfigNewSettingDetailInfo data)
	{
		if (!CostMap.TryGetValue(data.Cost, out PhantomManagerConfigCostGroupData value))
		{
			return EPhantomManagerConfigState.Default;
		}
		return value.GetPropCurrentState(data.MainPropId);
	}

	public void SetPropState(IPhantomManagerConfigNewSettingDetailInfo data, EPhantomManagerConfigState state, bool isCache)
	{
		TryInitCost(data.Cost);
		CostMap[data.Cost].SetPropState(data.MainPropId, state, isCache);
	}

	public void DoCacheDataUpdate(bool apply)
	{
		foreach (KeyValuePair<int, PhantomManagerConfigCostGroupData> item in CostMap)
		{
			item.Value.DoCacheDataUpdate(apply);
		}
	}

	public (bool, PhBaOneSuitPlan) GetCacheProtoData()
	{
		PhBaOneSuitPlan val = PhBaOneSuitPlan.Create();
		val.SuitId = FetterId;
		bool flag = false;
		foreach (KeyValuePair<int, PhantomManagerConfigCostGroupData> item3 in CostMap)
		{
			PhBaOneCostPlan val2 = PhBaOneCostPlan.Create();
			val2.CostType = (PhBaCostType)item3.Key;
			(bool, List<PhBaPlanAttr>) cacheProtoData = item3.Value.GetCacheProtoData();
			bool item = cacheProtoData.Item1;
			List<PhBaPlanAttr> item2 = cacheProtoData.Item2;
			flag |= item;
			if (item2.Count != 0)
			{
				val2.AttrList.Add((IEnumerable<PhBaPlanAttr>)item2);
				val.OneCostList.Add(val2);
			}
		}
		return (flag, val);
	}

	public void ResetFetterConfig()
	{
		foreach (KeyValuePair<int, PhantomManagerConfigCostGroupData> item in CostMap)
		{
			item.Value.ResetConfig();
		}
	}

	public bool GetEditFetterConfigRecommendDirty()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomManagePlanV2> phantomManagerPlanByFetterId = PhantomBattleConfig.Instance.GetPhantomManagerPlanByFetterId(FetterId);
		if (CostMap.Count != phantomManagerPlanByFetterId.Count)
		{
			return true;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhantomManagePlanV2 item in phantomManagerPlanByFetterId)
		{
			PhantomManagePlanV2 current = item;
			if (!CostMap.ContainsKey(current.Cost))
			{
				return true;
			}
			hashSet.Add(current.Cost);
			if (CostMap[current.Cost].GetRecommendDirty(current))
			{
				return true;
			}
		}
		foreach (int key in CostMap.Keys)
		{
			if (!hashSet.Contains(key))
			{
				return true;
			}
		}
		return false;
	}

	public bool SetFetterConfigRecommend()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomManagePlanV2> phantomManagerPlanByFetterId = PhantomBattleConfig.Instance.GetPhantomManagerPlanByFetterId(FetterId);
		bool flag = false;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhantomManagePlanV2 item in phantomManagerPlanByFetterId)
		{
			PhantomManagePlanV2 current = item;
			if (!CostMap.ContainsKey(current.Cost))
			{
				CostMap[current.Cost] = new PhantomManagerConfigCostGroupData(FetterId, current.Cost);
			}
			hashSet.Add(current.Cost);
			flag = CostMap[current.Cost].CacheRecommend(current) | flag;
		}
		foreach (int key in CostMap.Keys)
		{
			if (!hashSet.Contains(key))
			{
				CostMap.Remove(key);
			}
		}
		return flag;
	}

	public List<PhantomDiscardPlanPlanLogData>? GetLogReport()
	{
		if (CostMap.Count == 0)
		{
			return null;
		}
		List<PhantomDiscardPlanPlanLogData> list = new List<PhantomDiscardPlanPlanLogData>();
		foreach (KeyValuePair<int, PhantomManagerConfigCostGroupData> item in CostMap)
		{
			list.AddRange(item.Value.GetLogReport());
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}
}
