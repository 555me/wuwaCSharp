internal enum DiceGameActionAbortReason
{
	None,
	UnknownAction,
	GenerationStale,
	RuntimeMissing,
	UnknownActionType,
	MissingData,
	TypeMismatch,
	UnknownDataCase,
	ReducerFailed,
	PlaybackTimeout,
	PlaybackError,
	Cancelled
}
