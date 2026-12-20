using System;

namespace Aki.Game.Module.WantedCriminal;

public readonly record struct WantedProgressInfo
{
	public int Current { get; init; }

	public int Total { get; init; }

	public float Ratio
	{
		get
		{
			if (Total <= 0)
			{
				return 0f;
			}
			return Math.Clamp((float)Current / (float)Total, 0f, 1f);
		}
	}

	public bool IsCompleted
	{
		get
		{
			if (Total > 0)
			{
				return Current >= Total;
			}
			return false;
		}
	}
}
