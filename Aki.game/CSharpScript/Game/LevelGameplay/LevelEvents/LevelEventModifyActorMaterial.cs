using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventModifyActorMaterial : LevelEventBase
{
	public LevelEventModifyActorMaterial(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ModifyActorMaterial val = (ModifyActorMaterial)(object)((inParams is ModifyActorMaterial) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)7, "参数类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(context is EntityContext entityContext))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)7, "此LevelEvent只能配置在SceneActorRefComponent中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Entity val2 = EntitySystem.Instance.Get(entityContext.EntityId.Value);
		if (val2 == null || !((ObjectBase)val2).Valid)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)34, "状态控制entity不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityContext.EntityId)));
		}
		else if (val2.GetComponent<SceneItemActorComponent>()?.Owner == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)34, "状态控制actor不存在", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			val2.GetComponent<SceneItemReferenceComponent>()?.HandleActorMaterial(val);
		}
	}
}
