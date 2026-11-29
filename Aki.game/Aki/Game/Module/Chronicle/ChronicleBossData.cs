using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Marks;
using CSharpScript.Game.Module.Reward;

namespace Aki.Game.Module.Chronicle;

public class ChronicleBossData
{
	public int BossId;

	public int ZoneId;

	public int MapMarkId;

	public int BossNumber;

	public string LocationName = "";

	public bool IsEmpty;

	public bool IsLocated => ChronicleModel.Instance.IsBossUnlocked(MapMarkId);

	public bool IsFirstClearClaimed
	{
		get
		{
			if (MapMarkId > 0)
			{
				return MarkItemDataUtil.IsCommonGamePlayMarkComplete(MapMarkId);
			}
			return false;
		}
	}

	public Nullable GetEnemyConfig()
	{
		return ChronicleConfig.Instance.GetEnemyById(BossId);
	}

	public Nullable GetMapMarkConfig()
	{
		if (MapMarkId <= 0)
		{
			return null;
		}
		return MapConfig.Instance.GetConfigMark(MapMarkId);
	}

	public List<TItem> GetRewardList()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapMarkConfig = GetMapMarkConfig();
		if (!mapMarkConfig.HasValue)
		{
			return new List<TItem>();
		}
		MapMark value;
		int num;
		if (!IsFirstClearClaimed)
		{
			value = mapMarkConfig.Value;
			num = value.FirstReward;
		}
		else
		{
			value = mapMarkConfig.Value;
			num = value.Reward;
		}
		int num2 = num;
		if (num2 == 0)
		{
			value = mapMarkConfig.Value;
			num2 = value.Reward;
		}
		return GetPreviewItemList(num2);
	}

	private List<TItem> GetPreviewItemList(int rewardId)
	{
		if (rewardId == 0)
		{
			return new List<TItem>();
		}
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(rewardId);
		if (exchangeRewardPreviewRewardList.Count > 0)
		{
			return exchangeRewardPreviewRewardList;
		}
		return RewardConfig.Instance.GetDropPackagePreviewItemList(rewardId);
	}
}
