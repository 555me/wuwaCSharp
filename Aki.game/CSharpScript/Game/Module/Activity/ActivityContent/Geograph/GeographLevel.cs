using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographLevel
{
	public int Id;

	public long UnlockTime;

	public int GuessCount;

	public int BestScore;

	public int UsedHintBits;

	public bool PhotoCompleted;

	public bool Rewarded;

	public int UnlockedHintCount;

	public long PhotoTime;

	public List<GeographPoint> RecentGuesses = new List<GeographPoint>();

	public GeographAnswer? Answer;

	public GeographMapLocation? MapLocation;

	public List<GeographHint> UsedHints = new List<GeographHint>();

	public bool IsGuessCompleted
	{
		get
		{
			if (Answer != null)
			{
				return Answer.MapMarkId != 0;
			}
			return false;
		}
	}

	public GeographPoint? LastGuess
	{
		get
		{
			if (RecentGuesses.Count <= 0)
			{
				return null;
			}
			return RecentGuesses[RecentGuesses.Count - 1];
		}
	}

	public GeographPoint? BestRecentGuess
	{
		get
		{
			GeographPoint val = null;
			foreach (GeographPoint recentGuess in RecentGuesses)
			{
				if (val == null || recentGuess.Score > val.Score)
				{
					val = recentGuess;
				}
			}
			return val;
		}
	}

	public bool IsHintUsed(int stage)
	{
		if (stage < 1 || stage > 31)
		{
			return false;
		}
		return (UsedHintBits & (1 << stage - 1)) != 0;
	}

	public GeographHint? GetUsedHint(int stage)
	{
		foreach (GeographHint usedHint in UsedHints)
		{
			if (usedHint.Stage == stage)
			{
				return usedHint;
			}
		}
		return null;
	}
}
