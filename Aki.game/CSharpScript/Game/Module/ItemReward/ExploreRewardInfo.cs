using System;

namespace CSharpScript.Game.Module.ItemReward;

public class ExploreRewardInfo : RewardInfo, IExploreRewardInfo, IRewardInfo
{
	public new ERewardInfoType Type { get; set; } = ERewardInfoType.Explore;

	public bool IsSuccess { get; set; }

	public string? Title { get; set; }

	public string? TitleHexColor { get; set; }

	public string? TitleIconPath { get; set; }

	public string? TitleIconHexColor { get; set; }

	public bool IsRecordVisible { get; set; }

	public bool IsItemVisible { get; set; }

	public bool IsExploreProgressVisible { get; set; }

	public string? ExploreBarTipsTextId { get; set; }

	public bool IsDescription { get; set; }

	public string? Description { get; set; }

	public bool? IsShowOnlineChallengePlayer { get; set; }

	public string? Tip { get; set; }

	public bool? IsRewardMultiLine { get; set; }

	public Action? OnCloseCallback { get; set; }

	public bool? IsBagFull { get; set; }
}
