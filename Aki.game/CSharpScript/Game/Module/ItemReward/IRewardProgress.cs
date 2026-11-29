namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardProgress
{
	int FromProgress { get; set; }

	int ToProgress { get; set; }

	int MaxProgress { get; set; }
}
