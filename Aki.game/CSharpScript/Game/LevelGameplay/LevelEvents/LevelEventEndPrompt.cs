using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.GenericPrompt;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEndPrompt : LevelEventBase
{
	public LevelEventEndPrompt(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		EndCommonTip val = (EndCommonTip)(object)((inParams is EndCommonTip) ? inParams : null);
		if (val != null)
		{
			GenericPromptController.CancelPromptByPromptKey(val.Token);
		}
	}
}
