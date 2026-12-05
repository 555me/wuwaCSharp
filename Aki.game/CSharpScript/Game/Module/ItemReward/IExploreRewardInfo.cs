using System;

namespace CSharpScript.Game.Module.ItemReward;

public interface IExploreRewardInfo : IRewardInfo
{
	new ERewardInfoType Type { get; set; }

	bool IsSuccess { get; set; }

	string? Title { get; set; }

	string? TitleHexColor { get; set; }

	string? TitleIconPath { get; set; }

	string? TitleIconHexColor { get; set; }

	bool IsRecordVisible { get; set; }

	bool IsItemVisible { get; set; }

	bool IsExploreProgressVisible { get; set; }

	string? ExploreBarTipsTextId { get; set; }

	bool IsDescription { get; set; }

	string? Description { get; set; }

	bool? IsShowOnlineChallengePlayer { get; set; }

	string? Tip { get; set; }

	bool? IsRewardMultiLine { get; set; }

	Action? OnCloseCallback { get; set; }

	bool? IsBagFull { get; set; }
}
