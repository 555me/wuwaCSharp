using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSpawnEffectV2 : LevelEventBase
{
	public LevelEventSpawnEffectV2(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		PlayEffect2 val = (PlayEffect2)(object)((inParams is PlayEffect2) ? inParams : null);
		if (val != null)
		{
			SpawnEffectImplementation.Instance.SpawnEffect(val, context);
		}
	}
}
