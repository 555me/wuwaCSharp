using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPickupDropItem : LevelEventBase
{
	public LevelEventPickupDropItem(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (!(inParams is ActionPickupDropItem { EntityId: var entityId }))
		{
			FinishExecute(value: false);
			return;
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			FinishExecute(value: false);
			return;
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		if (!RewardController.Instance.PickUpFightDrop(component.GetCreatureDataId(), component.GetPbDataId(), OnResponse))
		{
			FinishExecute(value: false);
		}
	}

	private void OnResponse(bool isSuccess)
	{
		FinishExecute(isSuccess);
	}
}
