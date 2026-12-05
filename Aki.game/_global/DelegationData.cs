using System.Collections.Generic;
using Aki.Config;

public class DelegationData
{
	public readonly int Id;

	private int BestEvaluateLevelInternal;

	public readonly bool IsVisible;

	public int BestEvaluateLevel => BestEvaluateLevelInternal;

	public DelegationData(int id, int bestEvaluateLevel, bool isVisible)
	{
		Id = id;
		BestEvaluateLevelInternal = bestEvaluateLevel;
		IsVisible = isVisible;
	}

	public List<IItemData> GetConsumeList()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<IItemData> list = new List<IItemData>();
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(Id);
		foreach (DicIntInt item in delegationConfig.ConsumeIter())
		{
			DicIntInt current = item;
			list.Add(new ItemData
			{
				ItemId = current.Key,
				Count = current.Value
			});
		}
		return list;
	}

	public List<int> GetRecommendList()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(Id);
		foreach (DicIntInt item in delegationConfig.CapacityMapIter())
		{
			DicIntInt current = item;
			list.Add(current.Key);
		}
		return list;
	}

	public string GetLockText()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(Id);
		return ConfigMultiTextLang.GetLocalTextNew(LevelGeneralCommons.GetConditionGroupHintText(delegationConfig.UnlockCondition), (string)null);
	}

	public bool HasBestEvaluate()
	{
		return BestEvaluateLevelInternal > 0;
	}

	public void SetBestEvaluateLevel(int value)
	{
		if (BestEvaluateLevelInternal <= value)
		{
			BestEvaluateLevelInternal = value;
		}
	}

	public int GetNotEnoughConsumeItemId()
	{
		foreach (IItemData consume in GetConsumeList())
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(consume.ItemId) < consume.Count)
			{
				return consume.ItemId;
			}
		}
		return -1;
	}
}
