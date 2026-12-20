using System;

namespace CSharpScript.Game.LevelFlow.Condition;

public class LevelFlowSphereRangeCondition : LevelFlowConditionBase
{
	private float RadiusSquared;

	private Vector Center = Vector.ZeroVectorProxy;

	private BaseActorComponent? TargetActorComponent;

	public LevelFlowSphereRangeCondition Init(float radius, Vector center)
	{
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Invalid BaseCharacter", default(ReadOnlySpan<(string, object)>));
			return this;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(Global.BaseCharacter.EntityId);
		if (entityById == null || !entityById.Valid)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Invalid EntityId", new ReadOnlySpan<(string, object)>(("targetEntityId", (object)Global.BaseCharacter.EntityId)));
			return this;
		}
		TargetActorComponent = ((Entity)entityById.Entity).CheckGetComponent<BaseActorComponent>();
		if (TargetActorComponent == null)
		{
			return this;
		}
		RadiusSquared = radius * radius;
		Center = center;
		return this;
	}

	protected override void OnTick(float delta)
	{
		if (TargetActorComponent == null || !((EntityComponent)TargetActorComponent).Valid)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "TargetActorComponent is invalid", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
		}
		else if (Vector.DistSquared(TargetActorComponent.ActorLocationProxy, Center) <= (double)RadiusSquared)
		{
			FinishExecute(isSuccess: true);
		}
	}
}
