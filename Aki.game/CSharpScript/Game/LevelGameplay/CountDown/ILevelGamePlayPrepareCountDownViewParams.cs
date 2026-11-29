using System;

namespace CSharpScript.Game.LevelGamePlay.CountDown;

public interface ILevelGamePlayPrepareCountDownViewParams
{
	int CountDownNum { get; set; }

	string? TidText { get; set; }

	Nullable UiStyle { get; set; }
}
