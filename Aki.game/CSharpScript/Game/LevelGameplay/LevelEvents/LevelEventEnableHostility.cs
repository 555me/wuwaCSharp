using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnableHostility : LevelEventBase
{
	private List<int>? EntityIds;

	private bool IsEnable;

	public LevelEventEnableHostility(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		EnableHostility val = (EnableHostility)(object)((inParams is EnableHostility) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)34, "参数不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		IsEnable = val.IsEnable;
		EntityIds = val.EntityIds;
		foreach (int entityId in EntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null || !entityByPbDataId.Valid)
			{
				Log.Instance.Info((ELogModule)119, (ELogAuthor)34, "实体不存在 可能已被销毁", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else if (!IsEnable)
			{
				((Entity)entityByPbDataId.Entity).GetComponent<CharacterAiComponent>()?.SetAiTickLock(isLock: true);
				((Entity)entityByPbDataId.Entity).GetComponent<CharacterAiComponent>()?.SetAiHateConfig("10");
			}
			else
			{
				((Entity)entityByPbDataId.Entity).GetComponent<CharacterAiComponent>()?.SetAiHateConfig("");
				((Entity)entityByPbDataId.Entity).GetComponent<CharacterAiComponent>()?.SetAiTickLock(isLock: false);
			}
		}
		FinishExecute(value: true);
	}
}
