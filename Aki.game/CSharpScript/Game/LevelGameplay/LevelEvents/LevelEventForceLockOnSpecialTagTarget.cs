using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventForceLockOnSpecialTagTarget : LevelEventBase
{
	public LevelEventForceLockOnSpecialTagTarget(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		SetForceLock val = (SetForceLock)(object)((inParams is SetForceLock) ? inParams : null);
		if (val != null)
		{
			_ = val.EntityId;
			CharacterLockOnComponent component = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterLockOnComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				Log.Instance.Error((ELogModule)33, (ELogAuthor)23, "LevelEventForceLockOnSpecialTagTarget 获取不到玩家lockon组件", default(ReadOnlySpan<(string, object)>));
				return;
			}
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val.EntityId);
			LockOnInfo lockOnInfo = new LockOnInfo();
			lockOnInfo.EntityHandle = entityByPbDataId;
			component.ForceLookAt(lockOnInfo, val.IsLocked);
		}
	}
}
