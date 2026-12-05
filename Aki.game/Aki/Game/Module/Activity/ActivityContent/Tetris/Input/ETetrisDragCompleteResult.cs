namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal enum ETetrisDragCompleteResult
{
	Ignored,
	Cancelled,
	OutsideBoard,
	Rotating,
	NoDropTarget,
	DropRequested,
	IsAnimating,
	GameOver
}
