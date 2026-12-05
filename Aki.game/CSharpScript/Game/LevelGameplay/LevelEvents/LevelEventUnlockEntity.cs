using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventUnlockEntity : LevelEventBase
{
	public LevelEventUnlockEntity(int id)
		: base(id)
	{
	}

	public override void ExecuteAction(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (context.Type != EGeneralContextType.Entity || !(context is EntityContext { ClientExecuteActions: not false }))
		{
			FinishExecute(value: true);
			return;
		}
		foreach (int entityId in ((UnlockEntity)((inParams is UnlockEntity) ? inParams : null)).EntityIds)
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			object obj;
			if (entityByPbDataId == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<LevelTagComponent>() : null);
			}
			LevelTagComponent levelTagComponent = (LevelTagComponent)obj;
			if (levelTagComponent == null)
			{
				Log.Instance.Warn((ELogModule)112, (ELogAuthor)32, "找不对对应的实体", new ReadOnlySpan<(string, object)>(("pbDataId", (object)entityId)));
			}
			else
			{
				levelTagComponent.RemoveServerTagByIdLocal(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.锁定"], "LevelEventUnlockEntity");
			}
		}
	}
}
