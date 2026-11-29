using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowAddBuffAction : LevelFlowActionBase
{
	private int EntityId;

	private List<long> BuffIds = new List<long>();

	public LevelFlowAddBuffAction Init(int entityId, List<long> buffIds)
	{
		EntityId = entityId;
		BuffIds = buffIds;
		return this;
	}

	protected override void OnExecute()
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		WorldEntity entity = entityById.Entity;
		if (entity == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "未找到实体", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
		}
		else if (((Entity)entity).GetComponent<CharacterBuffComponent>() == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "实体没有BuffComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
		}
		else
		{
			LevelFlowController.Instance.LevelFlowAddBuffRequest(BuffIds);
			FinishExecute(isSuccess: true);
		}
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("BuffIds", string.Join(",", BuffIds));
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
