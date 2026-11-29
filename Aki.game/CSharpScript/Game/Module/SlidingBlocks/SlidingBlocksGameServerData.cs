using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksGameServerData
{
	public string? MainTitleTextKey;

	public string? AchieveTextKey;

	public string? RewardTitleTextKey;

	public bool IsWin;

	public int HistoryScore;

	public List<TItem> RewardList = new List<TItem>();

	public int InstanceId;

	public int[] HistoryReceivedRewardIds = Array.Empty<int>();

	public void Init(int instanceId, int historyScore, int[] historyReceivedRewardIds)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		InstanceId = instanceId;
		HistoryReceivedRewardIds = historyReceivedRewardIds;
		HistoryScore = historyScore;
		Nullable config = ConfigAvoidBlockLevelByInstId.GetConfig(instanceId, true);
		if (config.HasValue)
		{
			AvoidBlockLevel value = config.Value;
			MainTitleTextKey = value.MainTitleText;
			value = config.Value;
			AchieveTextKey = value.AchieveText;
			value = config.Value;
			RewardTitleTextKey = value.RewardTitleText;
		}
	}

	public void Reset()
	{
		InstanceId = 0;
		MainTitleTextKey = null;
		RewardTitleTextKey = null;
		HistoryScore = 0;
	}
}
