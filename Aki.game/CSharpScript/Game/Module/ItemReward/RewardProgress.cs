namespace CSharpScript.Game.Module.ItemReward;

public class RewardProgress : IRewardProgress
{
	public int FromProgress { get; set; }

	public int ToProgress { get; set; }

	public int MaxProgress { get; set; }
}
