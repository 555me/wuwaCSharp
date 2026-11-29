using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreToggleData : IRewardExploreToggle
{
	public string DescriptionTextId { get; set; }

	public Action<EToggleState>? OnToggleClick { get; set; }

	public bool DefaultOn { get; set; }
}
