using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventInteractFan : LevelEventBase
{
	public LevelEventInteractFan(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams is ActionInteractFan { EntityId: var entityId })
		{
			SceneItemFanComponent component = EntitySystem.Instance.GetComponent<SceneItemFanComponent>(entityId);
			if (component != null)
			{
				component.ExecuteInteract();
				FinishExecute(value: true);
			}
		}
	}
}
