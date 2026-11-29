using System;

namespace CSharpScript.Game.Module.ItemReward;

public class CommonRewardInfo : RewardInfo, ICommonRewardInfo, IRewardInfo
{
	public new ERewardInfoType Type { get; set; } = ERewardInfoType.Common;

	public string? Title { get; set; }

	public string? ContinueText { get; set; }

	public bool IsItemVisible { get; set; }

	public Action? OnCloseCallback { get; set; }

	public string? LeftBtnTextId { get; set; }

	public string? RightBtnTextId { get; set; }

	public Action? LeftAction { get; set; }

	public Action? RightAction { get; set; }

	public bool? DisableMaskClose { get; set; }

	public bool? TipsCanSkip { get; set; }
}
