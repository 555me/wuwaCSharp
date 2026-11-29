using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventLockEntity : LevelEventBase
{
	private LockEntity? Config;

	public LevelEventLockEntity(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (context.Type != EGeneralContextType.Entity || !(context as EntityContext).ClientExecuteActions)
		{
			FinishExecute(value: true);
			return;
		}
		Config = (LockEntity?)(object)((inParams is LockEntity) ? inParams : null);
		CreateWaitEntityTask(Config.EntityIds);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		foreach (int entityId in Config.EntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId != null && entityByPbDataId.IsInit)
			{
				((Entity)entityByPbDataId.Entity).GetComponent<LevelTagComponent>()?.AddServerTagByIdLocal(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.锁定"], "LevelEventLockEntity");
			}
		}
		FinishExecute(value: true);
	}

	protected override void OnReset()
	{
		Config = null;
	}
}
