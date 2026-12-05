using System;
using System.Collections.Generic;
using Aki.Config;

public class RoleResonanceData(int roleId) : RoleModuleDataBase(roleId)
{
	protected int ResonantChainGroupIndex;

	protected Dictionary<int, ResonanceDataInfo> ResonanceInfoMap = new Dictionary<int, ResonanceDataInfo>();

	protected HashSet<int> ResonanceLockSet = new HashSet<int>();

	public void SetResonance(ResonanceDataInfo resonance)
	{
		ResonanceInfoMap[resonance.ResonId] = resonance;
	}

	public ResonanceDataInfo? GetResonance(int id)
	{
		if (!ResonanceInfoMap.TryGetValue(id, out ResonanceDataInfo value))
		{
			return null;
		}
		return value;
	}

	public void SetResonanceLock(int resonanceId)
	{
		ResonanceLockSet.Add(resonanceId);
	}

	public void SetResonantChainGroupIndex(int index)
	{
		ResonantChainGroupIndex = index;
	}

	public int GetResonantChainGroupIndex()
	{
		return ResonantChainGroupIndex;
	}

	public bool CheckFrontResonanceOpen(int id, int groupId)
	{
		return true;
	}

	public bool IsEnoughResonanceActive(int resonanceId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleResonanceById = RoleResonanceConfig.Instance.GetRoleResonanceById(resonanceId);
		if (roleResonanceById.HasValue)
		{
			ResonantChain value = roleResonanceById.Value;
			int id = value.Id;
			value = roleResonanceById.Value;
			if (!CheckFrontResonanceOpen(id, value.GroupId))
			{
				return false;
			}
			if (1 == 0)
			{
				return false;
			}
			value = roleResonanceById.Value;
			foreach (DicIntInt item in value.ActivateConsumeIter())
			{
				DicIntInt current = item;
				if (InventoryModel.Instance.GetItemCountByConfigId(current.Key) < current.Value)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public int GetResonanceLevel()
	{
		int num = 0;
		using (Dictionary<int, ResonanceDataInfo>.ValueCollection.Enumerator enumerator = ResonanceInfoMap.Values.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.IsOpen)
			{
				num++;
			}
		}
		return num;
	}

	public int GetResonanceIncreaseLevel()
	{
		int num = 0;
		foreach (ResonanceDataInfo value in ResonanceInfoMap.Values)
		{
			if (value.IsOpen)
			{
				num += value.Increase;
				continue;
			}
			break;
		}
		return num;
	}

	public bool IsResonanceFullyUnLock()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		int resonanceId = roleConfig.ResonanceId;
		foreach (ResonantChain roleResonance in RoleResonanceConfig.Instance.GetRoleResonanceList(resonanceId))
		{
			ResonantChain current = roleResonance;
			ResonanceDataInfo? resonance = GetResonance(current.Id);
			if (resonance == null || !resonance.IsOpen)
			{
				return false;
			}
		}
		return true;
	}

	public void CopyFrom(RoleResonanceData data)
	{
		ResonantChainGroupIndex = data.ResonantChainGroupIndex;
		ResonanceInfoMap.Clear();
		foreach (KeyValuePair<int, ResonanceDataInfo> item in data.ResonanceInfoMap)
		{
			ResonanceDataInfo value = item.Value;
			ResonanceInfoMap[item.Key] = new ResonanceDataInfo(value.ResonId, value.IsOpen, value.Increase);
		}
		ResonanceLockSet.Clear();
		foreach (int item2 in data.ResonanceLockSet)
		{
			ResonanceLockSet.Add(item2);
		}
	}

	public void Clear()
	{
		ResonantChainGroupIndex = 0;
		ResonanceInfoMap.Clear();
		ResonanceLockSet.Clear();
	}
}
