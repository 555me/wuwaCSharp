namespace CSharpScript.Game.Module.SlidingBlocks;

public interface ITargetDescribeAndScore
{
	string DescribeTextKey { get; set; }

	int RewardId { get; set; }

	int Score { get; set; }
}
