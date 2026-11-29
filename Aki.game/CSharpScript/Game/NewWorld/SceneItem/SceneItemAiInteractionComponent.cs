using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemAiInteractionComponent : EntityComponent
{
	private const int AI_USED_COLD_DOWN = 2000;

	public bool? IsSearchByAi;

	public Entity? SearchEntity;

	public bool? IsUsingByAi;

	public double LastUsedTime = -2000.0;

	public int? EnableHandler;

	public AiWeaponMovementComponent? MoveComp;

	public Action? OnEntityDeadEvent;

	public override Type[] Dependencies => new Type[1] { typeof(SceneItemActorComponent) };

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		LastUsedTime = -2000.0;
		IsUsingByAi = false;
		ClearSearchInfo();
		OnEntityDeadEvent = OnEntityDead;
		if (!((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetVisible())
		{
			EnableHandler = ((EntityComponent)this).Entity.Disable("[SceneItemAiInteractionComponent.OnStart] visible为false");
		}
		else
		{
			EnableHandler = -1;
		}
		MoveComp = ((EntityComponent)this).Entity.GetComponent<AiWeaponMovementComponent>();
		AiInteractionItemQueryManager.Get().RegisterItem(((EntityComponent)this).Entity);
		return true;
	}

	protected override bool OnEnd()
	{
		AiInteractionItemQueryManager.Get().UnRegisterItem(((EntityComponent)this).Entity);
		return true;
	}

	private void ClearSearchInfo()
	{
		IsSearchByAi = false;
		SearchEntity = null;
	}

	public void OnEntityDead()
	{
		EventSystem.Instance.RemoveWithTarget(SearchEntity, EEventName.CharOnRoleDeadTargetSelf, OnEntityDeadEvent);
		ClearSearchInfo();
	}

	public void SetSearched(Entity searchEntity)
	{
		if (IsSearchByAi != true)
		{
			IsSearchByAi = true;
			SearchEntity = searchEntity;
			EventSystem.Instance.AddWithTarget(searchEntity, EEventName.CharOnRoleDeadTargetSelf, OnEntityDeadEvent);
		}
	}

	public void SetUnSearched()
	{
		if (IsSearchByAi == true)
		{
			OnEntityDead();
		}
	}

	public void OnLastUsed()
	{
		SetUnSearched();
		LastUsedTime = Time.Instance.WorldTime;
	}

	public bool CanBeUsed()
	{
		if (MoveComp != null)
		{
			return !MoveComp.EnableMovement.Value;
		}
		return Time.Instance.WorldTime - LastUsedTime > 2000.0;
	}

	public bool HiddenItem(bool bHidden)
	{
		if (bHidden != (EnableHandler != -1))
		{
			if (bHidden)
			{
				EnableHandler = ((EntityComponent)this).Entity.Disable("[SceneItemAiInteractionComponent.HiddenItem] bHidden为true");
			}
			else
			{
				((EntityComponent)this).Entity.Enable(EnableHandler.Value, "[SceneItemAiInteractionComponent.HiddenItem] bHidden为false");
				EnableHandler = -1;
			}
			return true;
		}
		return false;
	}

	public void ItemAttachEntity(Entity entity)
	{
	}

	public bool IsSearchByOther(int entityId)
	{
		if (IsSearchByAi == true)
		{
			return ((ObjectBase)SearchEntity).Id != entityId;
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemAiInteractionComponent sceneItemAiInteractionComponent = (SceneItemAiInteractionComponent)(object)componentTemplate;
		IsSearchByAi = sceneItemAiInteractionComponent.IsSearchByAi;
		if (sceneItemAiInteractionComponent.SearchEntity == null)
		{
			SearchEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SearchEntity), "SearchEntity"))
		{
			return false;
		}
		IsUsingByAi = sceneItemAiInteractionComponent.IsUsingByAi;
		LastUsedTime = sceneItemAiInteractionComponent.LastUsedTime;
		EnableHandler = sceneItemAiInteractionComponent.EnableHandler;
		if (sceneItemAiInteractionComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (sceneItemAiInteractionComponent.OnEntityDeadEvent == null)
		{
			OnEntityDeadEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnEntityDeadEvent), "OnEntityDeadEvent"))
		{
			return false;
		}
		return true;
	}
}
