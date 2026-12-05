using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSendClientEvent : LevelEventBase
{
	public LevelEventSendClientEvent(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		SendClientEvent val = (SendClientEvent)(object)((inParams is SendClientEvent) ? inParams : null);
		EClientEventTarget type = val.Target.Type;
		int entityId = 0;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IClientEventTarget target = val.Target;
				IClientUiEvent val2 = (IClientUiEvent)(object)((target is IClientUiEvent) ? target : null);
				EClientEventUiType type2 = val2.Ui.Type;
				if ((int)type2 != 0)
				{
					if ((int)type2 == 1)
					{
						IClientEventUi ui = val2.Ui;
						IClientEventUiFlyingFlower val3 = (IClientEventUiFlyingFlower)(object)((ui is IClientEventUiFlyingFlower) ? ui : null);
						if (val3 != null)
						{
							IClientEventFlyingFlowerUpdateSubtitle eventType = val3.EventType;
							EventSystem.Instance.Emit<IClientEventFlyingFlowerUpdateSubtitle>(EEventName.OnFlyingFlowerUpdateSubtitle, eventType);
						}
					}
				}
				else
				{
					IClientEventUi ui2 = val2.Ui;
					IClientEventUiPlayPiano val4 = (IClientEventUiPlayPiano)(object)((ui2 is IClientEventUiPlayPiano) ? ui2 : null);
					if (val4 != null)
					{
						IClientEventPianoEvent eventType2 = val4.EventType;
						IClientEventPianoUpdateSubtitle p = (IClientEventPianoUpdateSubtitle)(object)((eventType2 is IClientEventPianoUpdateSubtitle) ? eventType2 : null);
						EventSystem.Instance.Emit<IClientEventPianoUpdateSubtitle>(EEventName.OnPianoGameplayUpdateSubtitle, p);
					}
				}
				return;
			}
		}
		else
		{
			switch (context.Type)
			{
			case EGeneralContextType.Entity:
				if (!(context is EntityContext entityContext) || !entityContext.EntityId.HasValue)
				{
					return;
				}
				entityId = entityContext.EntityId.Value;
				break;
			case EGeneralContextType.Trigger:
				if (!(context is TriggerContext triggerContext) || !triggerContext.TriggerEntityId.HasValue)
				{
					return;
				}
				entityId = triggerContext.TriggerEntityId.Value;
				break;
			}
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById != null && entityById.Valid && entityById.Entity != null)
		{
			EventSystem.Instance.EmitWithTarget<FGameplayTag>(entityById.Entity, EEventName.CheckClientEvent, GameplayTagUtils.GetGameplayTagByName(val.EventName).Value);
		}
	}
}
