using System;
using UnrealEngine;

public class SpecialSkillShachong : SpecialSkillBase
{
	private const float LOADINGRANGE = 10000f;

	private AActor? ActorStreamingSource;

	private CharacterActorComponent? ActorComp;

	private CharacterAbilityComponent? AbilityComp;

	private int TagId;

	public SpecialSkillShachong(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName("Grid_Navigation");
		if (dynamicFName.HasValue)
		{
			ActorStreamingSource = GameModeModel.CreateIndependentStreamingSource(new FName[1] { dynamicFName.Value }, 10000f, (EStreamingSourcePriority)0);
		}
		ActorComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterActorComponent>();
		Nullable dynamicFName2 = FNameUtil.GetDynamicFName("Root");
		AActor? actorStreamingSource = ActorStreamingSource;
		if (actorStreamingSource != null && ((UnrealObject)actorStreamingSource).IsValid() && ActorComp != null && dynamicFName2.HasValue)
		{
			ActorStreamingSource.D_K2_SetActorLocation(ActorComp.GetSocketLocation(dynamicFName2.Value), false, ref WorldGlobal.SweepHitResult, true);
		}
		AbilityComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterAbilityComponent>();
		TagId = GameplayTagUtils.GetTagIdByName("怪物.ML1WeiZuoShenWangMd00601.功能标签.变招点");
		AbilityComp?.AddGameplayEventListener(TagId, OnEvent);
	}

	private void OnEvent(int tagId, FGameplayEventData payload)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return;
		}
		AActor? actorStreamingSource = ActorStreamingSource;
		if (actorStreamingSource != null && ((UnrealObject)actorStreamingSource).IsValid())
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName("Root");
			if (dynamicFName.HasValue)
			{
				ActorStreamingSource.D_K2_SetActorLocation(ActorComp.GetSocketLocation(dynamicFName.Value), false, ref WorldGlobal.SweepHitResult, true);
			}
		}
	}

	public override void OnEnd()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AActor? actorStreamingSource = ActorStreamingSource;
		if (actorStreamingSource != null && ((UnrealObject)actorStreamingSource).IsValid())
		{
			UActorComponent componentByClass = ActorStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
			UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.DisableStreamingSource();
			}
			ActorSystem.Instance.Put("SpecialSkillShachong.OnEnd", ActorStreamingSource, (TClearFunction)null);
			ActorStreamingSource = null;
		}
		ActorComp = null;
		AbilityComp?.RemoveGameplayEventListener(TagId, OnEvent);
		AbilityComp = null;
	}
}
