using System.Collections.Generic;
using UnrealEngine;

public class CodeSkill_Feixue_SkillBurst02(SpecialSkillBase specialSkill) : CodeSkillBase(specialSkill)
{
	private enum ESkillBurst02Phase
	{
		None,
		Start,
		AirAttack,
		LandAttack
	}

	private const int START_MONTAGE_INDEX = 0;

	private const int AIR_ATTACK_MONTAGE_INDEX = 1;

	private const int LAND_ATTACK_MONTAGE_INDEX = 2;

	private const float SLAM_DOWN_SPEED = -3500f;

	private const float MAX_BLOCK_TIME = 1f;

	private ESkillBurst02Phase Phase;

	private bool LandAttack;

	private float BlockTime;

	private bool LandCheckDone;

	private readonly Vector SlamVelocity = Vector.Create();

	public override void OnBegin(Skill skill)
	{
		Phase = ESkillBurst02Phase.None;
		LandAttack = false;
		BlockTime = 0f;
		LandCheckDone = false;
		Phase = ESkillBurst02Phase.Start;
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			OnStartMontageEnd(skill, isInterrupted);
		}, (bool isInterrupted) =>
		{
			OnStartMontageBlendOut(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (Phase != ESkillBurst02Phase.AirAttack)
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

	private void OnStartMontageBlendOut(Skill skill, bool isInterrupted)
	{
		if (Phase == ESkillBurst02Phase.Start)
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

	private void OnStartMontageEnd(Skill skill, bool isInterrupted)
	{
		if (Phase == ESkillBurst02Phase.Start)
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
		Phase = ESkillBurst02Phase.AirAttack;
		if (!SkillComp.PlaySkillMontage(1, "", 0f, (bool isInterrupted) =>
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
		Phase = ESkillBurst02Phase.LandAttack;
		if (!SkillComp.PlaySkillMontage(2, "", 0f, (bool isInterrupted) =>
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

	private void ApplySlamDownVelocity()
	{
		CharacterMoveComponent component = Entity.GetComponent<CharacterMoveComponent>();
		if (component != null)
		{
			SlamVelocity.DeepCopy(component.GravityUp);
			SlamVelocity.MultiplyEqual(-3500.0);
			component.SetForceSpeed((IVector)(object)SlamVelocity);
		}
	}
}
