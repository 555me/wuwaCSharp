using System;
using System.Collections.Generic;

public interface ILevelUpSuccessAttributeData
{
	string? Title { get; set; }

	string? AudioId { get; set; }

	ILevelInfo? LevelInfo { get; set; }

	List<IAttributeInfo> AttributeInfo { get; set; }

	bool? IsShowArrow { get; set; }

	string? ClickText { get; set; }

	Action? ClickFunction { get; set; }

	bool? WiderScrollView { get; set; }

	IStrengthUpgradeData? StrengthUpgradeData { get; set; }
}
