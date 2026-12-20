using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnableAi : LevelEventBase
{
	public LevelEventEnableAi(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		EnableAI val = (EnableAI)(object)((inParams is EnableAI) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		if (val.EntityIds == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "LevelEventEnableAi行为执行失败：配置的实体Id列表为空", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		foreach (int entityId in val.EntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "LevelEventEnableAi行为执行时找不到实体", new ReadOnlySpan<(string, object)>(("实体Id", (object)entityId)));
				continue;
			}
			BaseMoveComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<BaseMoveComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "LevelEventEnableAi行为执行时,实体不存在CharacterMoveComponent", new ReadOnlySpan<(string, object)>(("实体Id", (object)entityId)));
			}
			else
			{
				component.StopMove(!val.IsEnable, "LevelEventEnableAi.ExecuteNew");
			}
		}
	}
}
