using Aki.Config;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoLimitedTimeRewardItemData : KurotatoRewardItemData
{
	public KurotatoLimitedTimeRewardItemData(int rewardId, int current, int target, int status)
		: base(rewardId, current, target, status)
	{
		LimitConfig = KurotatoConfig.Instance.GetLimitRewardConfigById(rewardId);
	}

	public int GetTabId()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		KurotatoLimitAward value = LimitConfig.Value;
		return value.TabId;
	}
}
