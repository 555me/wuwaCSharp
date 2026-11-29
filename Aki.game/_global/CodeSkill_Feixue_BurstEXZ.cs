using System.Collections.Generic;
using UnrealEngine;

public class CodeSkill_Feixue_BurstEXZ(SpecialSkillBase specialSkill) : CodeSkillBase(specialSkill)
{
	private enum EBurstExzPhase
	{
		None,
		GroundAttack,
		AirRise,
		AirAttack,
		LandAttack,
		LandGroundAttack
	}

	private const int GROUND_ATTACK_MONTAGE_INDEX = 0;

	private const int AIR_RISE_MONTAGE_INDEX = 1;

	private const int AIR_ATTACK_MONTAGE_INDEX = 2;

	private const int LAND_ATTACK_MONTAGE_INDEX = 3;

	private const int INTERRUPT_PRIORITY = 10;

	private const float SLAM_DOWN_SPEED = -5000f;

	private const float MAX_BLOCK_TIME = 1f;

	private EBurstExzPhase Phase;

	private bool LandAttack;

	private float BlockTime;

	private bool LandCheckDone;

	private readonly Vector SlamVelocity = Vector.Create();

	public override void OnBegin(Skill skill)
	{
		Phase = EBurstExzPhase.None;
		LandAttack = false;
		BlockTime = 0f;
		LandCheckDone = false;
		SkillComp.SetSkillPriority(skill.SkillId, 10);
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
		{
			StartGroundAttackMontage(skill, EBurstExzPhase.GroundAttack);
		}
		else
		{
			StartAirRiseMontage(skill);
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (Phase != EBurstExzPhase.AirAttack)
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

	private void StartGroundAttackMontage(Skill skill, EBurstExzPhase phase)
	{
		Phase = phase;
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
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

	private void StartAirRiseMontage(Skill skill)
	{
		Phase = EBurstExzPhase.AirRise;
		if (!SkillComp.PlaySkillMontage(1, "", 0f, (bool isInterrupted) =>
		{
			OnAirRiseMontageEnd(skill, isInterrupted);
		}, (bool isInterrupted) =>
		{
			OnAirRiseMontageBlendOut(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
		}
	}

	private void OnAirRiseMontageBlendOut(Skill skill, bool isInterrupted)
	{
		if (Phase == EBurstExzPhase.AirRise)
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

	private void OnAirRiseMontageEnd(Skill skill, bool isInterrupted)
	{
		if (Phase == EBurstExzPhase.AirRise)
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
		Phase = EBurstExzPhase.AirAttack;
		if (!SkillComp.PlaySkillMontage(2, "", 0f, (bool isInterrupted) =>
		{
			OnAirAttackMontageEnd(skill, isInterrupted);
		}, (bool isInterrupted) =>
		{
			OnAirAttackMontageBlendOut(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
		}
		else
		{
			ApplySlamDownVelocity();
		}
	}

	private void OnAirAttackMontageEnd(Skill skill, bool isInterrupted)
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

	private void OnAirAttackMontageBlendOut(Skill skill, bool isInterrupted)
	{
		if (!LandAttack)
		{
			EndSelf(skill);
		}
	}

	private void StartLandAttackMontage(Skill skill)
	{
		Phase = EBurstExzPhase.LandAttack;
		if (!SkillComp.PlaySkillMontage(3, "", 0f, (bool isInterrupted) =>
		{
			OnLandAttackMontageEnd(skill, isInterrupted);
		}, (bool isInterrupted) =>
		{
			OnLandAttackMontageBlendOut(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
		}
	}

	private void OnLandAttackMontageBlendOut(Skill skill, bool isInterrupted)
	{
		if (Phase == EBurstExzPhase.LandAttack)
		{
			if (isInterrupted)
			{
				EndSelf(skill);
			}
			else
			{
				StartGroundAttackMontage(skill, EBurstExzPhase.LandGroundAttack);
			}
		}
	}

	private void OnLandAttackMontageEnd(Skill skill, bool isInterrupted)
	{
		if (Phase == EBurstExzPhase.LandAttack)
		{
			if (isInterrupted)
			{
				EndSelf(skill);
			}
			else
			{
				StartGroundAttackMontage(skill, EBurstExzPhase.LandGroundAttack);
			}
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
