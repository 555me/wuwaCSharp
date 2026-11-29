using CSharpScript.Core.Common;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

[EnumExtensions]
public enum EPianoGameplayQteState
{
	Idle,
	ShowKey,
	Judge,
	JudgeFail,
	JudgeSuccess,
	WaitRecover,
	Recover
}
