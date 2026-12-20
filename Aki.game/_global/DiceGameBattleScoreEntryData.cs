using System;
using System.Collections.Generic;

internal sealed class DiceGameBattleScoreEntryData
{
	internal int Score { get; }

	internal IReadOnlyList<int> Faces { get; }

	internal IReadOnlyList<DiceGameScoreSourceData> FaceSources { get; }

	internal string? WeatherIcon { get; }

	internal string? BadgeIcon { get; }

	internal bool IsCoreBadge { get; }

	internal DiceGameScoreDisplayStyle DisplayStyle { get; }

	internal DiceGameBattleScoreEntryData(int score, IReadOnlyList<int> faces, string? weatherIcon, string? badgeIcon, bool isCoreBadge, DiceGameScoreDisplayStyle displayStyle)
	{
		Score = score;
		Faces = faces;
		WeatherIcon = weatherIcon;
		BadgeIcon = badgeIcon;
		IsCoreBadge = isCoreBadge;
		DisplayStyle = displayStyle;
		if (faces.Count == 0)
		{
			FaceSources = Array.Empty<DiceGameScoreSourceData>();
			return;
		}
		DiceGameScoreSourceData[] array = new DiceGameScoreSourceData[faces.Count];
		for (int i = 0; i < faces.Count; i++)
		{
			array[i] = new DiceGameScoreSourceData(faces[i], displayStyle);
		}
		FaceSources = array;
	}
}
