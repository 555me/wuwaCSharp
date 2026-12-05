using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolMapUnlockPanelParam : SolarSchoolMapPanelParam
{
	public IReadOnlyList<int> UnlockLocationIds { get; }

	public Action? OnUnlockStarted { get; }

	public Action<bool>? OnUnlockFinished { get; }

	public SolarSchoolMapUnlockPanelParam(IReadOnlyList<int> unlockLocationIds, Action? onUnlockStarted, Action<bool>? onUnlockFinished)
	{
		UnlockLocationIds = new List<int>(unlockLocationIds);
		OnUnlockStarted = onUnlockStarted;
		OnUnlockFinished = onUnlockFinished;
	}
}
