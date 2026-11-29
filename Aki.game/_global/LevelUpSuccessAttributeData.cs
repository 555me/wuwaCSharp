using System;
using System.Collections.Generic;

public class LevelUpSuccessAttributeData : ILevelUpSuccessAttributeData
{
	public string? Title { get; set; }

	public string? AudioId { get; set; }

	public ILevelInfo? LevelInfo { get; set; }

	public List<IAttributeInfo> AttributeInfo { get; set; }

	public bool? IsShowArrow { get; set; }

	public string? ClickText { get; set; }

	public Action? ClickFunction { get; set; }

	public bool? WiderScrollView { get; set; }

	public IStrengthUpgradeData? StrengthUpgradeData { get; set; }
}
