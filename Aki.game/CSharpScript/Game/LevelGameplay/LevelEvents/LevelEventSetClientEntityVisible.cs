using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetClientEntityVisible : LevelEventBase
{
	public LevelEventSetClientEntityVisible(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		SetEntityClientVisible val = (SetEntityClientVisible)(object)((inParams is SetEntityClientVisible) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "参数类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (val.EntityIds == null || val.EntityIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "目标Entity未配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (int entityId in val.EntityIds)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(entityId)?.Entity;
			if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
			{
				Log.Instance.Warn((ELogModule)122, (ELogAuthor)32, "目标Entity不存在", new ReadOnlySpan<(string, object)>(("PbDataId", (object)entityId)));
			}
			else
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, val.Visible, "LevelEventSetClientEntityVisible", sync: true);
			}
		}
	}
}
