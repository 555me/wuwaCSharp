using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardExploreConfirmButton
{
	string ButtonTextId { get; set; }

	string? TopTextId { get; set; }

	string? DescriptionTextId { get; set; }

	List<object>? DescriptionArgs { get; set; }

	int? TimeDown { get; set; }

	bool IsTimeDownCloseView { get; set; }

	Action? OnTimeDownOnCallback { get; set; }

	bool IsClickedCloseView { get; set; }

	Action<int>? OnClickedCallback { get; set; }

	int? ClickCd { get; set; }
}
