using System;

public interface IActivityRewardData
{
	int? Id { get; set; }

	string NameText { get; set; }

	string? NameTextId { get; set; }

	string[]? NameTextArgs { get; set; }

	TItem[]? RewardList { get; set; }

	EActivityRewardState RewardState { get; set; }

	string? RewardButtonTextId { get; set; }

	string? RewardButtonText { get; set; }

	bool? RewardButtonRedDot { get; set; }

	Action? ClickFunction { get; set; }

	bool? ClickFunctionAndCloseSelf { get; set; }

	string? ProgressText { get; set; }
}
