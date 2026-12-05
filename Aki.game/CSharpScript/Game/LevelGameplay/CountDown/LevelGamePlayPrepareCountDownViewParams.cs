using System;

namespace CSharpScript.Game.LevelGamePlay.CountDown;

public class LevelGamePlayPrepareCountDownViewParams : ILevelGamePlayPrepareCountDownViewParams
{
	public int CountDownNum { get; set; }

	public string? TidText { get; set; }

	public Nullable UiStyle { get; set; }
}
