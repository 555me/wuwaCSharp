using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventRemoveBuffFromCreature : LevelEventBase
{
	private RemoveBuffFromEntity? EventParam;

	private List<int>? EntityIds;

	public LevelEventRemoveBuffFromCreature(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		RemoveBuffFromEntity val = (RemoveBuffFromEntity)(object)((inParams is RemoveBuffFromEntity) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)34, "参数类型错误", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		EventParam = val;
		EntityIds = new List<int>();
		if (val.EntityId.HasValue)
		{
			EntityIds.Add(val.EntityId.Value);
		}
		List<int> entityIds = val.EntityIds;
		if (entityIds != null && entityIds.Count > 0)
		{
			foreach (int entityId in val.EntityIds)
			{
				EntityIds.Add(entityId);
			}
		}
		CreateWaitEntityTask(EntityIds);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		foreach (int entityId in EntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null || !entityByPbDataId.IsInit)
			{
				continue;
			}
			CharacterBuffComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterBuffComponent>();
			foreach (long buffId in EventParam.BuffIds)
			{
				component.RemoveBuff(buffId, -1, "LevelEventRemoveBuffFromCreature");
			}
		}
		FinishExecute(value: true);
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		RemoveBuffFromEntity val = (RemoveBuffFromEntity)(object)((inParams is RemoveBuffFromEntity) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)34, "执行行为时:参数类型错误", new ReadOnlySpan<(string, object)>(("EventType", (object)Type)));
			FinishExecute(value: false);
			return;
		}
		EventParam = val;
		EntityIds = new List<int>();
		if (val.EntityId.HasValue)
		{
			EntityIds.Add(val.EntityId.Value);
		}
		List<int> entityIds = val.EntityIds;
		if (entityIds != null && entityIds.Count > 0)
		{
			foreach (int entityId in val.EntityIds)
			{
				EntityIds.Add(entityId);
			}
		}
		ExecuteWhenEntitiesReady();
	}
}
