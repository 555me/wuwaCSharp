namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollGrabInfiniteRewardData : IDollGrabInfiniteRewardData
{
	public required int DropId { get; set; }

	public required int CurrentScore { get; set; }

	public required int CurrentAccumulatedScore { get; set; }

	public required int TargetAccumulatedScore { get; set; }

	public required int HighestScore { get; set; }

	public required bool IsFinalReward { get; set; }

	public required bool IsFirstGetReward { get; set; }
}
