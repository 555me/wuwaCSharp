using System;

public class ActivityRewardData : IActivityRewardData
{
	public int? Id { get; set; }

	public string NameText { get; set; }

	public string? NameTextId { get; set; }

	public string[]? NameTextArgs { get; set; }

	public TItem[]? RewardList { get; set; }

	public EActivityRewardState RewardState { get; set; }

	public string? RewardButtonTextId { get; set; }

	public string? RewardButtonText { get; set; }

	public bool? RewardButtonRedDot { get; set; }

	public Action? ClickFunction { get; set; }

	public bool? ClickFunctionAndCloseSelf { get; set; }

	public string? ProgressText { get; set; }
}
