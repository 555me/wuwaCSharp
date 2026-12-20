using System;

namespace Aki.Game.Module.AberrantWeather;

public readonly record struct SeasonCycleInfo(int SeasonId, int? NextSeasonId, double DurationSeconds, double RemainingSeconds)
{
	public double Progress
	{
		get
		{
			if (!(DurationSeconds > 0.0))
			{
				return 0.0;
			}
			return Math.Clamp(1.0 - RemainingSeconds / DurationSeconds, 0.0, 1.0);
		}
	}
}
