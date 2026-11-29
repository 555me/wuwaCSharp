using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventUltraSkillInteract : LevelEventBase
{
	public LevelEventUltraSkillInteract(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (context.Type != EGeneralContextType.Entity || !(context is EntityContext entityContext))
		{
			FinishExecute(value: false);
			return;
		}
		Entity val = EntitySystem.Instance.Get(entityContext.EntityId.GetValueOrDefault());
		if (val == null || !((ObjectBase)val).Valid)
		{
			FinishExecute(value: false);
			return;
		}
		EventSystem.Instance.Emit(EEventName.UltraSkillInteract, ((ObjectBase)val).Id);
		FinishExecute(value: true);
	}
}
