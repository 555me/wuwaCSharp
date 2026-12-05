using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using CSharpScript.Game.Render;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetWuYinQuState : LevelEventBase
{
	public LevelEventSetWuYinQuState(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SetWuYinQuState val = (SetWuYinQuState)(object)((inParams is SetWuYinQuState) ? inParams : null);
		if (val != null)
		{
			RenderModuleController.Instance.SetBattleState(val.WuYinQuName, (EWuYinQuState)val.State);
		}
	}
}
