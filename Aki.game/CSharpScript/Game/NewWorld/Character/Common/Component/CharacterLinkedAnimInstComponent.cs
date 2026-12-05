using System;
using AkiClient.Game.Aki.Character.BaseCharacter.GameplayABP;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterLinkedAnimInstComponent : EntityComponent
{
	public CharacterActorComponent? ActorComp;

	public CharacterAnimationComponent? AnimComp;

	protected EGameplayABPType CurrentActivate;

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(BaseTagComponent),
		typeof(CharacterAnimationComponent)
	};

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		return true;
	}

	public virtual bool SyncLinkGameplayAnimBlueprint(EGameplayABPType gameplayType)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentActivate == gameplayType)
		{
			return false;
		}
		CurrentActivate = gameplayType;
		string gameplayABPAssetPath = GetGameplayABPAssetPath(gameplayType);
		if (gameplayABPAssetPath == "")
		{
			return false;
		}
		UClass val = ResourceSystem.Instance.Load<UClass>(gameplayABPAssetPath, "js_undefined");
		CharacterAnimationComponent? animComp = AnimComp;
		object obj;
		if (animComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter? actor = animComp.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		USkeletalMeshComponent val2 = (USkeletalMeshComponent)obj;
		if (val2 != null)
		{
			val2.LinkAnimGraphByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY, TSubclassOf<UAnimInstance>.op_Implicit(val));
		}
		if (val2 == null)
		{
			return false;
		}
		return ((UnrealObject)val2).IsValid();
	}

	protected string GetGameplayABPAssetPath(EGameplayABPType gameplayABPType)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (gameplayABPType == EGameplayABPType.None)
		{
			return "";
		}
		UDataTable dtGameplayAbpConfig = ActorComp.Actor.DtGameplayAbpConfig;
		if (dtGameplayAbpConfig == null)
		{
			return "";
		}
		foreach (SGameplayABPAssetConfig item in DataTableUtil.GetDataTableAllRowFromTable<SGameplayABPAssetConfig>(dtGameplayAbpConfig))
		{
			if (item.Type == TEnumAsByte<EGameplayABPType>.op_Implicit(gameplayABPType))
			{
				TSoftClassPtr<UKuroAnimInstance> animInstance = item.AnimInstance;
				return ((animInstance != null) ? ((FSoftObjectPtr)animInstance).ToAssetPathName() : null) ?? "";
			}
		}
		return "";
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterLinkedAnimInstComponent characterLinkedAnimInstComponent = (CharacterLinkedAnimInstComponent)(object)componentTemplate;
		if (characterLinkedAnimInstComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterLinkedAnimInstComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		CurrentActivate = characterLinkedAnimInstComponent.CurrentActivate;
		return true;
	}
}
