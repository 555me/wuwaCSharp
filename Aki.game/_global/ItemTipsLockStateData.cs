using System;

public class ItemTipsLockStateData : IItemTipsLockStateData
{
	public bool? IsShowLockIcon { get; set; }

	public bool? IsShowHelpButton { get; set; }

	public string? TipsTextKey { get; set; }

	public string[]? TipsTextParams { get; set; }

	public Action? HelpBtnCallback { get; set; }
}
