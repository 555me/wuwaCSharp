namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public interface IDollGrabInfiniteRewardData
{
	int DropId { get; set; }

	int CurrentScore { get; set; }

	int CurrentAccumulatedScore { get; set; }

	int TargetAccumulatedScore { get; set; }

	int HighestScore { get; set; }

	bool IsFinalReward { get; set; }

	bool IsFirstGetReward { get; set; }
}
