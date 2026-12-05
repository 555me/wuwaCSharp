using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventInteractGravityFlip : LevelEventBase
{
	public LevelEventInteractGravityFlip(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams is ActionInteractGravityFlip { EntityId: var entityId })
		{
			SceneItemGravityFlipComponent component = EntitySystem.Instance.GetComponent<SceneItemGravityFlipComponent>(entityId);
			if (component != null)
			{
				component.ExecuteInteract();
				FinishExecute(value: true);
			}
		}
	}
}
