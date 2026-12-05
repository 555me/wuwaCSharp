using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventDestroyDynamicEntities : LevelEventBase
{
	private int CurVisionEntityCount;

	private bool IsCheckingVisionDestroy;

	public LevelEventDestroyDynamicEntities(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((IDestroyDynamicEntitiesType)((DestroyDynamicEntities)((inParams is DestroyDynamicEntities) ? inParams : null)).DestroyEntitiesConfig).Type != 0)
		{
			return;
		}
		CurVisionEntityCount = 0;
		IsCheckingVisionDestroy = true;
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
		{
			Entity entity = (Entity)(object)teamEntity.Entity;
			if (!(!entity) && !(!(EntityComponent)(object)((entity != null) ? entity.GetComponent<CharacterVisionComponent>() : null)))
			{
				CurVisionEntityCount++;
				EventSystem.Instance.EmitWithTarget<Action>(entity, EEventName.VisionSummonEndByAction, () =>
				{
					CurVisionEntityCount--;
					CheckVisionDestroyFinish();
				});
			}
		}
		IsCheckingVisionDestroy = false;
		CheckVisionDestroyFinish();
	}

	private void CheckVisionDestroyFinish()
	{
		if (!IsCheckingVisionDestroy && CurVisionEntityCount <= 0)
		{
			CurVisionEntityCount = 0;
			FinishExecute(value: true);
		}
	}
}
