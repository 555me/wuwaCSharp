using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSendAiEvent : LevelEventBase
{
	public LevelEventSendAiEvent(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		SendAiEvent val = (SendAiEvent)(object)((inParams is SendAiEvent) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(context is EntityContext entityContext))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "上下文不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EAiEventType eventType = val.EventType;
		switch ((int)eventType)
		{
		case 0:
		case 3:
			OnPetRandomAction(entityContext.EntityId.Value);
			break;
		case 1:
			OnPetStandUp(entityContext.EntityId.Value);
			break;
		case 2:
			OnPetSitDown(entityContext.EntityId.Value);
			break;
		}
	}

	private void OnPetStandUp(int entityId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null || !entityById.Valid)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "对象Entity不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (((Entity)entityById.Entity).GetComponent<CharacterAiComponent>() == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "Entity不合法，缺少CharacterAiComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseTagComponent component = ((Entity)entityById.Entity).GetComponent<BaseTagComponent>();
		bool num = component?.HasTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.坐下"]) ?? false;
		bool flag = component?.HasTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下"]) ?? false;
		RemoveAiEventTag(component);
		if (num)
		{
			component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.站起"]);
		}
		else if (flag)
		{
			component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下起身"]);
		}
		else
		{
			component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.站起"]);
		}
		component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.交互"]);
	}

	private void OnPetSitDown(int entityId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null || !entityById.Valid)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "对象Entity不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (((Entity)entityById.Entity).GetComponent<CharacterAiComponent>() == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "Entity不合法，缺少CharacterAiComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseTagComponent component = ((Entity)entityById.Entity).GetComponent<BaseTagComponent>();
		RemoveAiEventTag(component);
		if (new Random().NextDouble() < 0.5)
		{
			component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.坐下"]);
		}
		else
		{
			component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下"]);
		}
		component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.交互"]);
	}

	private void OnPetRandomAction(int entityId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null || !entityById.Valid)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "对象Entity不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (((Entity)entityById.Entity).GetComponent<CharacterAiComponent>() == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "Entity不合法，缺少CharacterAiComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseTagComponent component = ((Entity)entityById.Entity).GetComponent<BaseTagComponent>();
		RemoveAiEventTag(component);
		component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.随机表演"]);
		component?.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.交互"]);
	}

	private void RemoveAiEventTag(BaseTagComponent? gameplayTagComponent)
	{
		if (gameplayTagComponent != null && ((EntityComponent)gameplayTagComponent).Valid)
		{
			gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.随机表演"]);
			gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.坐下"]);
			gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下"]);
			gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.站起"]);
			gameplayTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.趴下起身"]);
		}
	}
}
