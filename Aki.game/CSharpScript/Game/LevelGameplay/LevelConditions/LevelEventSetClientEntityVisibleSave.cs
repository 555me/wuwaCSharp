using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelEventSetClientEntityVisibleSave : LevelEventBase
{
	public LevelEventSetClientEntityVisibleSave(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		SetEntityClientVisibleSave val = (SetEntityClientVisibleSave)(object)((inParams is SetEntityClientVisibleSave) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)32, "参数类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (context.Type != EGeneralContextType.Entity || !(context is EntityContext { ClientExecuteActions: not false }))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)27, "不是场景引用的帧事件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (val.EntityIds == null || val.EntityIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)32, "目标Entity未配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (int entityId in val.EntityIds)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(entityId)?.Entity;
			if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)32, "目标Entity不存在", new ReadOnlySpan<(string, object)>(("PbDataId", (object)entityId)));
			}
			else
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, val.Visible, "LevelEventSetClientEntityVisible");
			}
		}
	}
}
