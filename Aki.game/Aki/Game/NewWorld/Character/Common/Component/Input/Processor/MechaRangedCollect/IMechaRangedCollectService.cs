namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;

public interface IMechaRangedCollectService
{
	EMechaRangedCollectRequestResult RequestExecute(long sessionToken);

	EMechaRangedCollectRequestResult NotifyEffectHitTarget(long sessionToken, int targetEntityId);

	void NotifyPresentationFinished(long sessionToken, int targetEntityId, string? reason = null);

	bool TryGetTargetSnapshot(out MechaRangedCollectTargetSnapshot snapshot);

	bool TryGetTargetSnapshot(long sessionToken, out MechaRangedCollectTargetSnapshot snapshot);
}
