using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetTeleControl : LevelEventBase
{
	public LevelEventSetTeleControl(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SetTeleControl val = (SetTeleControl)(object)((inParams is SetTeleControl) ? inParams : null);
		if ((int)val.Config.Type != 0)
		{
			FinishExecute(value: true);
			return;
		}
		EntityHandle? entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(val.Config.EntityId);
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemManipulatableComponent>() : null);
		}
		SceneItemManipulatableComponent sceneItemManipulatableComponent = (SceneItemManipulatableComponent)obj;
		if (entityHandle == null || !entityHandle.Valid || sceneItemManipulatableComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventSetTeleControl] 找不到对应的实体组件", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else if (sceneItemManipulatableComponent.GetState() == SceneItemManipulatableComponent.EManipulatableState.BeDropping)
		{
			FinishExecute(value: true);
		}
		else if (sceneItemManipulatableComponent.GetState() != SceneItemManipulatableComponent.EManipulatableState.Reset)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventSetTeleControl] 被控物不处于Reset状态", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else
		{
			sceneItemManipulatableComponent.SetState(SceneItemManipulatableComponent.EManipulatableState.BeDropping, "LevelEventSetTeleControl Execute");
			FinishExecute(value: true);
		}
	}
}
