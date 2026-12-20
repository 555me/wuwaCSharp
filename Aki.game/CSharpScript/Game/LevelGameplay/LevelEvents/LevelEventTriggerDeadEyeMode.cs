using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTriggerDeadEyeMode : LevelEventBase
{
	public LevelEventTriggerDeadEyeMode(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		TriggerDeadeyeMode val = (TriggerDeadeyeMode)(object)((inParams is TriggerDeadeyeMode) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventTriggerDeadEyeMode失败，参数错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventTriggerDeadEyeMode失败，CurrentEntity为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharacterDriveVehicleComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterDriveVehicleComponent>();
		if (component == null || !component.IsDriver)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventTriggerDeadEyeMode失败，不在驾驶状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (context.Type != EGeneralContextType.Trigger || !(context is TriggerContext triggerContext) || !triggerContext.TriggerEntityId.HasValue)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventTriggerDeadEyeMode失败，上下文参数不对", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Entity val2 = EntitySystem.Instance.Get(triggerContext.TriggerEntityId.Value);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventTriggerDeadEyeMode失败，触发器实体不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CreatureDataComponent component2 = val2.GetComponent<CreatureDataComponent>();
		DeadEyeModeController.Instance.EnterDeadEyeJumpPlatform(val, component2.GetCreatureDataId());
	}
}
