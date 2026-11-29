using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreConfirmButtonData : IRewardExploreConfirmButton
{
	public string ButtonTextId { get; set; }

	public string? TopTextId { get; set; }

	public string? DescriptionTextId { get; set; }

	public List<object>? DescriptionArgs { get; set; }

	public int? TimeDown { get; set; }

	public bool IsTimeDownCloseView { get; set; }

	public Action? OnTimeDownOnCallback { get; set; }

	public bool IsClickedCloseView { get; set; }

	public Action<int>? OnClickedCallback { get; set; }

	public int? ClickCd { get; set; }
}
