using System.Collections.Generic;

internal sealed class DiceGameBattleScoreEntryData(int score, IReadOnlyList<int> faces, string? weatherIcon, string? badgeIcon, DiceGameScoreDisplayStyle displayStyle)
{
	internal int Score { get; } = score;

	internal IReadOnlyList<int> Faces { get; } = faces;

	internal string? WeatherIcon { get; } = weatherIcon;

	internal string? BadgeIcon { get; } = badgeIcon;

	internal DiceGameScoreDisplayStyle DisplayStyle { get; } = displayStyle;
}
