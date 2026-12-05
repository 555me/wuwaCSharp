using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Npc.Logics;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventCloseWalkingOverlayMontage : LevelEventBase
{
	public LevelEventCloseWalkingOverlayMontage(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		CloseWalkingOverlayMontage val = (CloseWalkingOverlayMontage)(object)((inParams is CloseWalkingOverlayMontage) ? inParams : null);
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val.EntityId);
		if (entityByPbDataId?.Entity == null)
		{
			FinishExecute(value: true);
			return;
		}
		int infoId = PlayMontageUtils.Instance.EntityIsPlayingMontage(((ObjectBase)entityByPbDataId.Entity).Id);
		PlayMontageUtils.Instance.ClearAndEndMontage(infoId);
		FinishExecute(value: true);
	}
}
