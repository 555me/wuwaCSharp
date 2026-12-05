using System.Collections.Generic;
using Aki.Protocol;

public class RoleTowerRankInfoCache
{
	public readonly List<RoleTowerRankData> FriendList = new List<RoleTowerRankData>();

	public RoleTowerRankData? SelfServer;

	public long RewardSettleTime;

	public long NextRefreshTime;

	public bool CanGetServerReward;

	public readonly List<RewardItem> PreviewRewards = new List<RewardItem>();
}
