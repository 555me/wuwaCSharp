using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.MingSu;

public class DarkCoastDeliveryLevelData
{
	public readonly int Id;

	public readonly DarkCoastDelivery Config;

	private readonly int DropId;

	public readonly int Goal;

	private bool DefeatedGuard;

	private bool ReceivedGuardReward;

	private bool IsUnLock;

	private bool IsReceiveReward;

	private List<TItem>? RewardItems;

	public DarkCoastDeliveryLevelData(DarkCoastDelivery config, int goal, int dropId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		Id = config.Id;
		Goal = goal;
		DropId = dropId;
	}

	private void InitRewardItems()
	{
		RewardItems = RewardConfig.Instance.GetDropPackagePreviewItemList(DropId);
	}

	public void SetDefeatedGuardState(bool state)
	{
		DefeatedGuard = state;
	}

	public void SetReceivedGuardRewardState(bool state)
	{
		ReceivedGuardReward = state;
	}

	public void SetIsUnLockState(int level)
	{
		IsUnLock = Id <= level;
	}

	public bool GetIsUnLock()
	{
		return IsUnLock;
	}

	public void SetReceiveRewardState(bool state)
	{
		IsReceiveReward = state;
	}

	public MingSuDefine.EDarkCoastDeliveryLevelDataState GetDarkCoastDeliveryGuardState()
	{
		if (ReceivedGuardReward)
		{
			return MingSuDefine.EDarkCoastDeliveryLevelDataState.Received;
		}
		if (DefeatedGuard)
		{
			return MingSuDefine.EDarkCoastDeliveryLevelDataState.Passed;
		}
		if (IsUnLock)
		{
			return MingSuDefine.EDarkCoastDeliveryLevelDataState.UnLock;
		}
		return MingSuDefine.EDarkCoastDeliveryLevelDataState.Lock;
	}

	public EActivityRewardState GetDarkCoastDeliveryRewardState()
	{
		if (IsReceiveReward)
		{
			return EActivityRewardState.Claimed;
		}
		if (IsUnLock)
		{
			return EActivityRewardState.Enable;
		}
		return EActivityRewardState.Disabled;
	}

	public List<TItem> GetRewardItems()
	{
		if (RewardItems == null)
		{
			InitRewardItems();
		}
		return RewardItems;
	}
}
