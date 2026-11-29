using System;

public interface IItemTipsLockStateData
{
	bool? IsShowLockIcon { get; }

	bool? IsShowHelpButton { get; }

	string? TipsTextKey { get; }

	string[]? TipsTextParams { get; }

	Action? HelpBtnCallback { get; }
}
