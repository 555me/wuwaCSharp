using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.QuickHack;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventQuickHackCameraControl : LevelEventBase
{
	public LevelEventQuickHackCameraControl(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		OpenQuickHackSystem val = (OpenQuickHackSystem)(object)((inParams is OpenQuickHackSystem) ? inParams : null);
		if (val == null)
		{
			return;
		}
		if (val.CameraConfig == null || val.Entities == null)
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity != null && getCurrentEntity.Valid)
			{
				QuickHackController.Instance.CloseQuickHack();
				QuickHackController.Instance.OpenQuickHack(val.DeviceId, getCurrentEntity.Id);
			}
		}
		else if (context is EntityContext entityContext)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityContext.EntityId.GetValueOrDefault());
			if (entityById == null || !entityById.Valid)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)49, "QuickHackCameraControl 实体不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityContext.EntityId)));
			}
			else
			{
				QuickHackController.Instance.OpenQuickHackCameraControl(((Entity)entityById.Entity).GetComponent<CreatureDataComponent>().GetPbDataId(), val);
			}
		}
	}
}
