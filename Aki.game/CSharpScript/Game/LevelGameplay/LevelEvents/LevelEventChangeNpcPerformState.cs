using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventChangeNpcPerformState(int id) : LevelEventBase(id)
{
	private string State = "";

	private int EntityId;

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ChangeNpcPerformState val = (ChangeNpcPerformState)(object)((inParams is ChangeNpcPerformState) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventChangeNpcPerformState失败，参数错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		State = val.State;
		EntityId = val.EntityId;
		EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val.EntityId);
		if (entityByPbDataId != null)
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			if (((entity != null) ? new bool?(((Entity)entity).IsInit) : ((bool?)null)) == true)
			{
				ExecuteWhenEntitiesReady();
				return;
			}
		}
		CreateWaitEntityTask(val.EntityId);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(EntityId);
		if (entityByPbDataId != null)
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			if (((entity != null) ? new bool?(((Entity)entity).IsInit) : ((bool?)null)) == true)
			{
				((Entity)entityByPbDataId.Entity).GetComponent<CommonNpcPerformComponent>().PerformGroupController.SwitchPerformState(State);
				FinishExecute(value: true);
				return;
			}
		}
		Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventChangeNpcPerformState失败，实体没有Activate", default(ReadOnlySpan<(string, object)>));
	}

	protected override void OnReset()
	{
		State = "";
		EntityId = 0;
	}
}
