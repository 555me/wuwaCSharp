internal enum DiceGameActionDispatchError
{
	None,
	UnknownActionType,
	MissingData,
	TypeMismatch,
	UnknownDataCase,
	ReducerFailed,
	RuntimeMissing,
	PlaybackTimeout,
	PlaybackError,
	GenerationStale,
	Cancelled,
	EmptyActionList,
	MissingRollResult,
	MissingAttackResult,
	InvalidResponseShape
}
