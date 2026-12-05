using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventDestroySelf : LevelEventBase
{
	public LevelEventDestroySelf(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (!(context is TriggerContext triggerContext))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)66, "此LevelEvent只能配置在Trigger中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(triggerContext.TriggerEntityId.Value);
		if (entityById != null)
		{
			LevelGeneralCommons.ChangeToDestroyState(CreatureModel.Instance.GetPbDataIdByEntity(entityById));
		}
	}
}
