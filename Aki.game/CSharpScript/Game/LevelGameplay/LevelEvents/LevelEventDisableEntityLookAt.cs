using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventDisableEntityLookAt : LevelEventBase
{
	public LevelEventDisableEntityLookAt(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventDisableEntityLookAt 参数配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DisableEntityLookAt val = (DisableEntityLookAt)(object)((inParams is DisableEntityLookAt) ? inParams : null);
		AiModel.Instance?.DisableEntityLookAt(val.Key);
	}
}
