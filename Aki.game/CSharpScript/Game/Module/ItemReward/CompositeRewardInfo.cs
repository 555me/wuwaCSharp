namespace CSharpScript.Game.Module.ItemReward;

public class CompositeRewardInfo : RewardInfo, ICompositeRewardInfo, IRewardInfo
{
	public new ERewardInfoType Type { get; set; } = ERewardInfoType.Composite;

	public int Id { get; set; }

	public bool IsSuccess { get; set; }

	public string? Title { get; set; }

	public string? ContinueText { get; set; }

	public string? TitleIconPath { get; set; }

	public bool IsProgressVisible { get; set; }

	public string ProgressBarTitle { get; set; }

	public int ProgressBarAnimationTime { get; set; }

	public bool IsItemVisible { get; set; }
}
