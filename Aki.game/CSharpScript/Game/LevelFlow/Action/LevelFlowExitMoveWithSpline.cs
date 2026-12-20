using System;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowExitMoveWithSpline : LevelFlowActionBase
{
	private int EntityId;

	public LevelFlowExitMoveWithSpline Init(int entityId)
	{
		EntityId = entityId;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById == null || entityById.Entity == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "LevelFlowExitMoveWithSpline 实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		CreatureDataComponent component = ((Entity)entityById.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "LevelFlowExitMoveWithSpline 实体不存在CreatureDataComponent", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		if ((int)component.GetEntityType() != 10)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "LevelFlowExitMoveWithSpline 实体类型错误", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		VehicleMoveComponent component2 = ((Entity)entityById.Entity).GetComponent<VehicleMoveComponent>();
		if (component2 == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "LevelFlowExitMoveWithSpline 实体不存在VehicleMoveComponent", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
		}
		else
		{
			component2.StopMove();
			FinishExecute(isSuccess: true);
		}
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
