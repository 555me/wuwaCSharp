using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnableEntityLookAt : LevelEventBase
{
	public LevelEventEnableEntityLookAt(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventEnableEntityLookAt 参数配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EnableEntityLookAt param = (EnableEntityLookAt)(object)((inParams is EnableEntityLookAt) ? inParams : null);
		AiModel.Instance?.EnableEntityLookAt(param);
	}
}
