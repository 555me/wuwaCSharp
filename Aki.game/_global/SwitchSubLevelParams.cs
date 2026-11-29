using System;
using System.Collections.Generic;

public class SwitchSubLevelParams
{
	public required Dictionary<string, bool> LevelsWithVisible;

	public required IList<string> UnloadLevels;

	public EScreenEffectType ScreenEffect;

	public Vector? Location;

	public Rotator? Rotator;

	public Action<bool>? FinishCallback;

	public Action? BeforeWaitTeam;
}
