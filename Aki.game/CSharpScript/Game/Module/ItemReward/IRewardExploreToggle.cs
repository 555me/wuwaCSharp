using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardExploreToggle
{
	string DescriptionTextId { get; set; }

	Action<EToggleState>? OnToggleClick { get; set; }

	bool DefaultOn { get; set; }
}
