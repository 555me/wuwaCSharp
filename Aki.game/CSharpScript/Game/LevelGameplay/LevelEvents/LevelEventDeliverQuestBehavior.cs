using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.ItemDeliver;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventDeliverQuestBehavior : LevelEventBase
{
	public LevelEventDeliverQuestBehavior(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (inParams is ActionDeliverQuestBehavior actionDeliverQuestBehavior)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(actionDeliverQuestBehavior.EntityId);
			string npcName = "";
			if (entityByPbDataId != null)
			{
				npcName = ((Entity)entityByPbDataId.Entity).GetComponent<PawnInfoManageComponent>()?.PawnName ?? "";
			}
			ItemDeliverController.Instance.OpenItemDeliverViewByHandInItem(actionDeliverQuestBehavior.Items, npcName, null, actionDeliverQuestBehavior.DescText);
		}
	}
}
