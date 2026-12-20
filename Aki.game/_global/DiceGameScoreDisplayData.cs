using System;
using System.Collections.Generic;

internal sealed class DiceGameScoreDisplayData
{
	internal int Score { get; }

	internal IReadOnlyList<int> Faces { get; }

	internal IReadOnlyList<string> SourceIcons { get; }

	internal DiceGameScoreDisplayStyle DisplayStyle { get; }

	internal DiceGameScoreDisplayData(int score, IReadOnlyList<int> faces, IReadOnlyList<string>? sourceIcons = null, DiceGameScoreDisplayStyle displayStyle = DiceGameScoreDisplayStyle.History)
	{
		Score = score;
		DisplayStyle = displayStyle;
		Faces = new List<int>(faces);
		if (sourceIcons == null)
		{
			SourceIcons = Array.Empty<string>();
		}
		else
		{
			SourceIcons = new List<string>(sourceIcons);
		}
	}
}
