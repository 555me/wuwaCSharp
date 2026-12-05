using System;

namespace CSharpScript.Game.Module.ItemReward;

public interface ICommonRewardInfo : IRewardInfo
{
	new ERewardInfoType Type { get; set; }

	string? Title { get; set; }

	string? ContinueText { get; set; }

	bool IsItemVisible { get; set; }

	Action? OnCloseCallback { get; set; }

	string? LeftBtnTextId { get; set; }

	string? RightBtnTextId { get; set; }

	Action? LeftAction { get; set; }

	Action? RightAction { get; set; }

	bool? DisableMaskClose { get; set; }

	bool? TipsCanSkip { get; set; }
}
