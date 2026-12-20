using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowChangeEntityGravityAction : LevelFlowActionBase
{
	private int EntityId;

	private Vector? Gravity;

	public LevelFlowChangeEntityGravityAction Init(int entityId, Vector gravity)
	{
		EntityId = entityId;
		Gravity = gravity;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, $"EntityId: {EntityId} not found", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		CreatureDataComponent component = ((Entity)entityById.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, $"EntityId: {EntityId} not found CreatureDataComponent", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
		}
		else
		{
			if ((int)component.GetEntityType() == 10)
			{
				((Entity)entityById.Entity).GetComponent<VehicleGravityComponent>()?.SetGravityDirectForVehicle(0, (IVector)(object)Gravity);
			}
			else
			{
				((Entity)entityById.Entity).GetComponent<BaseGravityComponent>()?.SetGravityByPriority(0, (IVector)(object)Gravity, clearGround: true, -1f, withoutRotate: true);
			}
			FinishExecute(isSuccess: true);
		}
	}
}
