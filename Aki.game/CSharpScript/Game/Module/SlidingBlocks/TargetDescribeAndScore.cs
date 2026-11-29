namespace CSharpScript.Game.Module.SlidingBlocks;

public class TargetDescribeAndScore : ITargetDescribeAndScore
{
	public required string DescribeTextKey { get; set; }

	public required int RewardId { get; set; }

	public required int Score { get; set; }
}
