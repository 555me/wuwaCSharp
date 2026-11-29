using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSendGameplayEventToPlayer : LevelEventBase
{
	public LevelEventSendGameplayEventToPlayer(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		ActionSendGameplayEvent actionSendGameplayEvent = inParams as ActionSendGameplayEvent;
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		CharacterAbilityComponent component = ((EntityComponent)baseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterAbilityComponent>();
		if (component != null && actionSendGameplayEvent.Tag.HasValue)
		{
			component.SendGameplayEventToActor(actionSendGameplayEvent.Tag.Value);
		}
		if (!actionSendGameplayEvent.Both || context.Type != EGeneralContextType.Entity)
		{
			return;
		}
		EntityContext entityContext = context as EntityContext;
		Entity val = EntitySystem.Instance.Get(entityContext.EntityId.Value);
		if (val != null && ((ObjectBase)val).Valid)
		{
			CharacterAbilityComponent component2 = val.GetComponent<CharacterAbilityComponent>();
			if (component2 != null && ((EntityComponent)component2).Valid)
			{
				component2.SendGameplayEventToActor(actionSendGameplayEvent.Tag.Value);
			}
		}
	}
}
