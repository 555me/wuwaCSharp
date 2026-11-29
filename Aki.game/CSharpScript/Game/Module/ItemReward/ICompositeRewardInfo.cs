namespace CSharpScript.Game.Module.ItemReward;

public interface ICompositeRewardInfo : IRewardInfo
{
	new ERewardInfoType Type { get; set; }

	int Id { get; set; }

	bool IsSuccess { get; set; }

	string? Title { get; set; }

	string? ContinueText { get; set; }

	string? TitleIconPath { get; set; }

	bool IsProgressVisible { get; set; }

	string ProgressBarTitle { get; set; }

	int ProgressBarAnimationTime { get; set; }

	bool IsItemVisible { get; set; }
}
