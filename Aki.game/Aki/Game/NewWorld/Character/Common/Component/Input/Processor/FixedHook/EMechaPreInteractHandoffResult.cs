namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public enum EMechaPreInteractHandoffResult
{
	Accepted,
	RejectedNoSession,
	RejectedTokenMismatch,
	RejectedSourceOwnerMismatch,
	RejectedNewOwnerInvalid,
	RejectedTargetInvalid
}
