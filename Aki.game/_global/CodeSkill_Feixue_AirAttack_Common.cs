using System.Collections.Generic;
using UnrealEngine;

public class CodeSkill_Feixue_AirAttack_Common : CodeSkillBase
{
	private enum EAirAttackPhase
	{
		None,
		Initial,
		SlopeAttack,
		VerticalAttack,
		LandAttack
	}

	private const int INITIAL_MONTAGE_INDEX = 0;

	private const int SLOPE_MONTAGE_INDEX = 1;

	private const int VERTICAL_MONTAGE_INDEX = 2;

	private const int LAND_ATTACK_MONTAGE_INDEX = 3;

	private const float MAX_BLOCK_TIME = 1f;

	private EAirAttackPhase Phase;

	private bool ReceivedNotify;

	private bool LandAttack;

	private float BlockTime;

	private bool LandCheckDone;

	private bool ListenersActive;

	private Skill? ActiveSkill;

	public CodeSkill_Feixue_AirAttack_Common(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		Phase = EAirAttackPhase.None;
		ReceivedNotify = false;
		LandAttack = false;
		BlockTime = 0f;
		LandCheckDone = false;
		ActiveSkill = skill;
		Phase = EAirAttackPhase.Initial;
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			OnInitialMontageEnd(skill);
		}, (bool isInterrupted) =>
		{
			OnInitialMontageEnd(skill);
		}))
		{
			EndSelf(skill);
		}
		else
		{
			RegisterFallAttackEventListeners();
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (Phase != EAirAttackPhase.SlopeAttack && Phase != EAirAttackPhase.VerticalAttack)
		{
			return;
		}
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		if (component.HasAllTag(new int[2]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.其他"]
		}))
		{
			UpdateBlockTime(skill);
		}
		else if (!LandCheckDone)
		{
			LandCheckDone = true;
			if (component.HasAnyTag((IEnumerable<int>)new int[1] { GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"] }))
			{
				LandAttack = true;
				StartLandAttackMontage(skill);
			}
			else
			{
				EndSelf(skill);
			}
		}
	}

	public override void OnEnd(Skill skill)
	{
		RemoveFallAttackEventListeners();
		ActiveSkill = null;
		CharacterActorComponent component = Entity.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return;
		}
		TsBaseCharacter actor = component.Actor;
		if (actor != null)
		{
			UCapsuleComponent capsuleComponent = ((ACharacter)actor).CapsuleComponent;
			if (capsuleComponent != null)
			{
				((UPrimitiveComponent)capsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)2);
			}
		}
	}

	private void OnInitialMontageEnd(Skill skill)
	{
		if (!ReceivedNotify)
		{
			EndSelf(skill);
		}
	}

	private void RegisterFallAttackEventListeners()
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		if (component != null)
		{
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.Common.下落攻击状态.斜向下落攻击"], OnSlopeAttackEvent);
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.Common.下落攻击状态.垂直下落攻击"], OnVerticalAttackEvent);
			ListenersActive = true;
		}
	}

	private void RemoveFallAttackEventListeners()
	{
		if (ListenersActive)
		{
			ListenersActive = false;
			BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
			component?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.Common.下落攻击状态.斜向下落攻击"], OnSlopeAttackEvent);
			component?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.Common.下落攻击状态.垂直下落攻击"], OnVerticalAttackEvent);
		}
	}

	private void OnSlopeAttackEvent(int tagId, FGameplayEventData payload)
	{
		OnFallAttackEventReceived(EAirAttackPhase.SlopeAttack, 1);
	}

	private void OnVerticalAttackEvent(int tagId, FGameplayEventData payload)
	{
		OnFallAttackEventReceived(EAirAttackPhase.VerticalAttack, 2);
	}

	private void OnFallAttackEventReceived(EAirAttackPhase phase, int montageIndex)
	{
		Skill skill = ActiveSkill;
		if (skill != null && !ReceivedNotify)
		{
			ReceivedNotify = true;
			RemoveFallAttackEventListeners();
			Phase = phase;
			if (!SkillComp.PlaySkillMontage(montageIndex, "", 0f, (bool isInterrupted) =>
			{
				OnFallMontageCompleted(skill, isInterrupted);
			}, (bool isInterrupted) =>
			{
				OnFallMontageBlendOut(skill);
			}))
			{
				EndSelf(skill);
			}
		}
	}

	private void OnFallMontageCompleted(Skill skill, bool isInterrupted)
	{
		if (!isInterrupted)
		{
			EndSelf(skill);
		}
		else if (!LandAttack)
		{
			EndSelf(skill);
		}
	}

	private void OnFallMontageBlendOut(Skill skill)
	{
		if (!LandAttack)
		{
			EndSelf(skill);
		}
	}

	private void StartLandAttackMontage(Skill skill)
	{
		Phase = EAirAttackPhase.LandAttack;
		if (!SkillComp.PlaySkillMontage(3, "", 0f, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}))
		{
			EndSelf(skill);
		}
	}

	private void UpdateBlockTime(Skill skill)
	{
		CharacterMoveComponent component = Entity.GetComponent<CharacterMoveComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = component.CharacterMovement;
			obj = ((characterMovement != null) ? characterMovement.Kuro_GetBlockActorWhenMove() : null);
		}
		if (obj is AStaticMeshActor)
		{
			BlockTime += Time.Instance.DeltaTimeSeconds;
			if (BlockTime > 1f)
			{
				EndSelf(skill);
			}
		}
		else
		{
			BlockTime = 0f;
		}
	}
}
