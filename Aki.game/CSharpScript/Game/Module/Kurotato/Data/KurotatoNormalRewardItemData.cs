namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoNormalRewardItemData : KurotatoRewardItemData
{
	public KurotatoNormalRewardItemData(int rewardId, int current, int target, int status)
		: base(rewardId, current, target, status)
	{
		NormalConfig = KurotatoConfig.Instance.GetNormalRewardConfigById(rewardId);
	}
}
