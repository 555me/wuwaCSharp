namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public enum ENpcSequencePerformExitReason
{
	None,
	NaturalEnd,
	Remove,
	SequenceChanged,
	ActorInvalid,
	PlayerError,
	PrepareFailed,
	PrepareCancelled,
	ForceExit,
	WorldExit
}
