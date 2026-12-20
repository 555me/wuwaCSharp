internal readonly record struct DiceGameTipsRule(bool ShowTypeIcon, bool ShowOwnedCount, bool ShowUniqueItem, bool ShowSuitProgress, EDiceGameTipsCoreLevelMode CoreLevelMode, bool ShowLockedSource, bool ShowPathLink, bool PathLinkDiceOnly)
{
	internal static DiceGameTipsRule Resolve(EDiceGameTipsSource source)
	{
		switch (source)
		{
		case EDiceGameTipsSource.Collection:
			return new DiceGameTipsRule(ShowTypeIcon: false, ShowOwnedCount: true, ShowUniqueItem: true, ShowSuitProgress: false, EDiceGameTipsCoreLevelMode.AllWithEffective, ShowLockedSource: true, ShowPathLink: true, PathLinkDiceOnly: true);
		case EDiceGameTipsSource.Assembly:
			return new DiceGameTipsRule(ShowTypeIcon: false, ShowOwnedCount: false, ShowUniqueItem: false, ShowSuitProgress: true, EDiceGameTipsCoreLevelMode.EffectiveOnly, ShowLockedSource: false, ShowPathLink: false, PathLinkDiceOnly: false);
		case EDiceGameTipsSource.QuickBuild:
		case EDiceGameTipsSource.Opponent:
			return new DiceGameTipsRule(ShowTypeIcon: false, ShowOwnedCount: false, ShowUniqueItem: false, ShowSuitProgress: true, EDiceGameTipsCoreLevelMode.EffectiveOnly, ShowLockedSource: false, ShowPathLink: true, PathLinkDiceOnly: false);
		case EDiceGameTipsSource.Battle:
			return new DiceGameTipsRule(ShowTypeIcon: false, ShowOwnedCount: false, ShowUniqueItem: false, ShowSuitProgress: true, EDiceGameTipsCoreLevelMode.EffectiveOnly, ShowLockedSource: false, ShowPathLink: false, PathLinkDiceOnly: false);
		default:
			return new DiceGameTipsRule(ShowTypeIcon: false, ShowOwnedCount: false, ShowUniqueItem: false, ShowSuitProgress: false, EDiceGameTipsCoreLevelMode.AllInactive, ShowLockedSource: false, ShowPathLink: false, PathLinkDiceOnly: false);
		}
	}
}
