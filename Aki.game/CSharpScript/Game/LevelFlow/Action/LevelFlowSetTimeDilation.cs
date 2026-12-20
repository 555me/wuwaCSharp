using System;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowSetTimeDilation : LevelFlowActionBase
{
	private int EntityId;

	private float TimeDilation = 1f;

	public LevelFlowSetTimeDilation Init(int entityId, float timeDilation)
	{
		EntityId = entityId;
		TimeDilation = timeDilation;
		return this;
	}

	protected override void OnExecute()
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById != null && entityById.Valid)
		{
			WorldEntity? entity = entityById.Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				((Entity)entityById.Entity).SetTimeDilation(TimeDilation);
				FinishExecute(isSuccess: true);
				return;
			}
		}
		Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "LevelFlowSetTimeDilation 实体不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
		FinishExecute(isSuccess: false);
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("TimeDilation", TimeDilation);
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
