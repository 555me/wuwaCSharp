namespace CSharpScript.Game.Module.ItemReward;

public class TowerDefenceRewardInfo : RewardInfo, ITowerDefenceRewardInfo, IRewardInfo
{
	public bool IsSuccess { get; set; }

	public int Score { get; set; }

	public int RecordScore { get; set; }
}
