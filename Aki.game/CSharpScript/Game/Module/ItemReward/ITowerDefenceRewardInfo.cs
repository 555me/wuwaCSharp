namespace CSharpScript.Game.Module.ItemReward;

public interface ITowerDefenceRewardInfo : IRewardInfo
{
	bool IsSuccess { get; set; }

	int Score { get; set; }

	int RecordScore { get; set; }
}
