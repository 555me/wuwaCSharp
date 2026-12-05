namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class GameplayEntityRollbackCapture<TEntity>(TEntity entity) : ActorWorldRollbackCapture<TEntity>(entity) where TEntity : WuWaGoGameplayEntityBase
{
	private readonly EGameplayEntityState State = entity.State;

	private readonly int StandGridId = entity.StandGridId;

	protected TEntity Entity => Unit;

	public override void Restore()
	{
		Entity.SetStateSilently(State);
		Entity.SetStandGridId(StandGridId);
		RestoreActorWorldTransform();
	}
}
