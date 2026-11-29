namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal enum ETetrisDragCancelReason
{
	Explicit,
	MissingPointerPosition,
	InvalidPointerPosition,
	InvalidHandShape,
	GameplayUnavailable,
	InputControllerUnavailable,
	InputOwnershipLost,
	ApplicationInactive,
	InputModeChanged,
	ViewHidden,
	ViewDestroyed,
	SourceDestroyed
}
