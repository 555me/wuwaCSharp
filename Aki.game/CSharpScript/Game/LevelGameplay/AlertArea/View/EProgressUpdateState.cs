namespace CSharpScript.Game.LevelGamePlay.AlertArea.View;

internal enum EProgressUpdateState
{
	Idle,
	Increase,
	WaitDecreaseReset,
	WaitDecreaseRestart,
	DecreaseProgress,
	DecreaseHold,
	DecreaseBuffer
}
