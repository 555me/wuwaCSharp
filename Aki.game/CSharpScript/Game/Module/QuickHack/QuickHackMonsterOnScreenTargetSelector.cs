using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackMonsterOnScreenTargetSelector : QuickHackBaseOnScreenTargetSelector
{
	protected override void OnInit()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		EntityTypeQuery = (EEntityTypeQuery)192;
		TargetHackType = EQuickHackTargetType.EnemyMonster;
	}

	protected override bool CheckEntityValid(EntityHandle entityHandle)
	{
		if (!entityHandle.IsInit)
		{
			return false;
		}
		WorldEntity entity = entityHandle.Entity;
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component.GetRemoveState())
		{
			return false;
		}
		if (!((Entity)entity).Active)
		{
			return false;
		}
		BaseTagComponent component2 = ((Entity)entity).GetComponent<BaseTagComponent>();
		if (component2 != null && component2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身"]))
		{
			return false;
		}
		if (CampUtils.GetCampRelationship(component.GetEntityCamp(), ECamp.Player) != ERelation.Enemy)
		{
			return false;
		}
		BaseDeathComponent component3 = ((Entity)entity).GetComponent<BaseDeathComponent>();
		if (component3 != null && component3.IsDead())
		{
			return false;
		}
		if (((Entity)entity).GetComponent<BaseActorComponent>() == null)
		{
			return false;
		}
		return true;
	}

	protected override bool CheckEntityRendered(EntityHandle entityHandle)
	{
		AActor? owner = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().Owner;
		if (owner == null)
		{
			return false;
		}
		return owner.WasRecentlyRenderedOnScreen(0.2f);
	}

	protected override FVectorDouble GetEntityLocation(EntityHandle entityHandle)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().ActorLocation;
	}
}
