using System.Collections.Generic;
using UnrealEngine;

public class CodeSkill_Common_AirAttack(SpecialSkillBase specialSkill) : CodeSkillBase(specialSkill)
{
	private enum EAirAttackPhase
	{
		None,
		Rise,
		AirAttack,
		LandAttack
	}

	private const int RISE_MONTAGE_INDEX = 0;

	private const int AIR_ATTACK_MONTAGE_INDEX = 1;

	private const int LAND_ATTACK_MONTAGE_INDEX = 2;

	private const float SLAM_DOWN_SPEED = -5000f;

	private const float MAX_BLOCK_TIME = 1f;

	private EAirAttackPhase Phase;

	private bool LandAttack;

	private float BlockTime;

	private bool LandCheckDone;

	private readonly Vector SlamVelocity = Vector.Create();

	public override void OnBegin(Skill skill)
	{
		Phase = EAirAttackPhase.None;
		LandAttack = false;
		BlockTime = 0f;
		LandCheckDone = false;
		Phase = EAirAttackPhase.Rise;
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			OnRiseMontageEnd(skill, isInterrupted);
		}, (bool isInterrupted) =>
		{
			OnRiseMontageBlendOut(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (Phase != EAirAttackPhase.AirAttack)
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
		CharacterActorComponent component = Entity.GetComponent<CharacterActorComponent>();
		if (component != null)
		{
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
		Entity.GetComponent<CharacterMoveComponent>()?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
	}

	private void OnRiseMontageBlendOut(Skill skill, bool isInterrupted)
	{
		if (Phase == EAirAttackPhase.Rise)
		{
			if (isInterrupted)
			{
				EndSelf(skill);
			}
			else
			{
				StartAirAttackMontage(skill);
			}
		}
	}

	private void OnRiseMontageEnd(Skill skill, bool isInterrupted)
	{
		if (Phase == EAirAttackPhase.Rise)
		{
			if (isInterrupted)
			{
				EndSelf(skill);
			}
			else
			{
				StartAirAttackMontage(skill);
			}
		}
	}

	private void StartAirAttackMontage(Skill skill)
	{
		Phase = EAirAttackPhase.AirAttack;
		if (!SkillComp.PlaySkillMontage(1, "", 0f, (bool isInterrupted) =>
		{
			OnAirMontageDone(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
		}
		else
		{
			ApplySlamDownVelocity();
		}
	}

	private void OnAirMontageDone(Skill skill, bool isInterrupted)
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

	private void StartLandAttackMontage(Skill skill)
	{
		Phase = EAirAttackPhase.LandAttack;
		if (!SkillComp.PlaySkillMontage(2, "", 0f, (bool isInterrupted) =>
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

	private void ApplySlamDownVelocity()
	{
		CharacterMoveComponent component = Entity.GetComponent<CharacterMoveComponent>();
		if (component != null)
		{
			SlamVelocity.DeepCopy(component.GravityUp);
			SlamVelocity.MultiplyEqual(-5000.0);
			component.SetForceSpeed((IVector)(object)SlamVelocity);
		}
	}
}
