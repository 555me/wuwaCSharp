namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public abstract class EntityMoveAction : GameplayAction
{
	protected IMoveConfig? Config;

	protected EntityHandle? MoveEntityHandle;

	protected Vector? TargetLocation;

	protected Rotator? TargetRotator;

	protected override bool NeedTickInner => true;

	public void Init(EntityHandle moveEntity, IMoveConfig config, Vector targetLocation, Rotator targetRotator)
	{
		MoveEntityHandle = moveEntity;
		Config = config;
		TargetLocation = targetLocation;
		TargetRotator = targetRotator;
	}

	protected BaseActorComponent? GetMoveActorComp()
	{
		if (MoveEntityHandle == null || !MoveEntityHandle.IsInit)
		{
			return null;
		}
		return ((Entity)MoveEntityHandle.Entity).GetComponent<BaseActorComponent>();
	}
}
