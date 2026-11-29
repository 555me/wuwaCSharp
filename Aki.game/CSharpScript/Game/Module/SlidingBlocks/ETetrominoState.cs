namespace CSharpScript.Game.Module.SlidingBlocks;

public enum ETetrominoState
{
	Init,
	Aiming,
	WaitFallingEvent,
	InitFallData,
	Falling,
	PlayLockEffect,
	Lock
}
