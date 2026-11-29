using UnrealEngine;

public class BulletLogicController<T, TParam> : BulletLogicControllerBase where T : UKuroBpDataAsset
{
	protected T LogicController;

	protected BulletLogicController(T logicController, Entity bullet)
		: base(bullet)
	{
		LogicController = logicController;
	}

	public override void BulletLogicActionFromBase(object? param = null)
	{
		BulletLogicAction((param is TParam val) ? val : default(TParam));
	}

	public virtual void BulletLogicAction(TParam? param = default(TParam?))
	{
	}

	public override void BulletLogicActionOnHitObstaclesFromBase(object? param = null)
	{
		BulletLogicActionOnHitObstacles((param is TParam val) ? val : default(TParam));
	}

	public virtual void BulletLogicActionOnHitObstacles(TParam? param = default(TParam?))
	{
	}
}
