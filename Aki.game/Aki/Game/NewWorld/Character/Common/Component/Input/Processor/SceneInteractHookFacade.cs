using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public static class SceneInteractHookFacade
{
	public static bool IsPreInteractTransformPending(long sessionToken, int sourceCharacterEntityId)
	{
		return SceneInteractSessionHostResolver.ResolveForOwner(EntitySystem.Instance.Get(sourceCharacterEntityId))?.FindService<IMechaPreInteractTransformService>(sourceCharacterEntityId)?.IsTransformSessionPending(sessionToken) == true;
	}

	public static bool TryGetPreInteractTransformToken(int sourceCharacterEntityId, out long sessionToken)
	{
		sessionToken = 0L;
		return SceneInteractSessionHostResolver.ResolveForOwner(EntitySystem.Instance.Get(sourceCharacterEntityId))?.FindService<IMechaPreInteractTransformService>(sourceCharacterEntityId)?.TryGetPendingSessionToken(out sessionToken) == true;
	}

	public static EMechaPreInteractHandoffResult NotifyMechaReadyForInteractHandoff(long sessionToken, int sourceCharacterEntityId, int mechaEntityId)
	{
		return SceneInteractSessionHostResolver.ResolveForOwner(EntitySystem.Instance.Get(sourceCharacterEntityId))?.FindService<IMechaPreInteractTransformService>(sourceCharacterEntityId)?.NotifyMechaReady(sessionToken, sourceCharacterEntityId, mechaEntityId) ?? EMechaPreInteractHandoffResult.RejectedNoSession;
	}

	public static void NotifyPreInteractTransformAborted(long sessionToken, int sourceCharacterEntityId)
	{
		SceneInteractSessionHostResolver.ResolveForOwner(EntitySystem.Instance.Get(sourceCharacterEntityId))?.FindService<IMechaPreInteractTransformService>(sourceCharacterEntityId)?.NotifyTransformAborted(sessionToken);
	}
}
