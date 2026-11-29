using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpProgressData
{
	public int Score;

	public List<int> Level = new List<int>();

	private int MaxScoreByLevel;

	public int CurrentScore => Math.Min(Score, MaxScoreByLevel);

	public int NextScore
	{
		get
		{
			foreach (int item in Level)
			{
				if (item > CurrentScore)
				{
					return item;
				}
			}
			if (Level.Count <= 0)
			{
				return 0;
			}
			return Level[Level.Count - 1];
		}
	}

	public void Reset()
	{
		Score = 0;
		Level.Clear();
	}

	public void PushLevel(int level)
	{
		Level.Add(level);
	}

	public void SortLevel()
	{
		Level.Sort((int a, int b) => a - b);
		if (Level.Count > 0)
		{
			MaxScoreByLevel = Level[Level.Count - 1];
		}
	}

	public void SetScore(int score)
	{
		Score = score;
	}
}
