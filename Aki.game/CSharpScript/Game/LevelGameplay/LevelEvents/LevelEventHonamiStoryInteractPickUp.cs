using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventHonamiStoryInteractPickUp : LevelEventBase
{
	public LevelEventHonamiStoryInteractPickUp(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (!(context is EntityContext entityContext))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)59, "[LevelEventHonamiStoryInteractPickUp] 上下文不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Entity val = EntitySystem.Instance.Get(entityContext.EntityId.Value);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)59, "[LevelEventHonamiStoryInteractPickUp] 实体不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CreatureDataComponent creatureDataComponent = val.CheckGetComponent<CreatureDataComponent>();
		if (creatureDataComponent.HonamiStoryItemInfo == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)59, "[LevelEventHonamiStoryInteractPickUp] 非HonamiStoryItem", default(ReadOnlySpan<(string, object)>));
		}
		else if (HonamiStoryModel.Instance.GetBackPackData(2) != null && !HonamiStoryModel.Instance.IsPickUpViewOpened())
		{
			val.CheckGetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: false, "HonamiStoryPickUp");
			HonamiStoryItemDataBase itemDataBase = HonamiStoryModel.Instance.CreateHonamiStoryItemData(creatureDataComponent.HonamiStoryItemInfo);
			HonamiStoryModel.Instance.TryPickUp(itemDataBase, val);
		}
	}
}
