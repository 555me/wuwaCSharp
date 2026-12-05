using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.SceneActorRef;

public class LevelEventModifyActorMaterialParamBySplineProgress : LevelEventBase
{
	public LevelEventModifyActorMaterialParamBySplineProgress(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		EntityHandle? entityHandle = LevelGamePlayUtils.GetEntityHandle(null, context);
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<SceneItemReferenceComponent>() : null);
		}
		((SceneItemReferenceComponent)obj)?.HandleModifyActorMaterialParamBySplineProgress((ModifyActorMaterialParamBySplineProgress)inParams);
	}
}
