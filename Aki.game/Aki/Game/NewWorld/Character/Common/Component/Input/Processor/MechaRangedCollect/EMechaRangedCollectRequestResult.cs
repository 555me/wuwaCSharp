namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;

public enum EMechaRangedCollectRequestResult
{
	RejectedNoSession,
	RejectedSessionClosing,
	AcceptedPending,
	Executed,
	AlreadyExecuted,
	ExecutionFailed
}
