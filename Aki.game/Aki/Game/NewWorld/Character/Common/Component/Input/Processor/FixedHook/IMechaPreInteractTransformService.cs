namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public interface IMechaPreInteractTransformService
{
	bool IsTransformSessionPending(long sessionToken);

	bool TryGetPendingSessionToken(out long sessionToken);

	EMechaPreInteractHandoffResult NotifyMechaReady(long sessionToken, int sourceCharacterEntityId, int mechaEntityId);

	void NotifyTransformAborted(long sessionToken);
}
