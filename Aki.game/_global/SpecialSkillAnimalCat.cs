using UnrealEngine;

public class SpecialSkillAnimalCat : SpecialSkillBase, IAnimalJumpSkill
{
	private CharacterActorComponent? ActorComp;

	private readonly AnimalJumpMovement JumpMovement = new AnimalJumpMovement();

	public bool HasJumpTarget { get; private set; }

	public Vector JumpTarget { get; } = Vector.Create();

	public SpecialSkillAnimalCat(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		base.OnStart();
		ActorComp = GetOwnerEntity().GetComponent<CharacterActorComponent>();
		RegisterCodeAnimNotify("Fox.JumpHeight", new CodeAnimNotifyFoxJumpHeight(this));
		RegisterCodeAnimNotify("Fox.JumpCurve", new CodeAnimNotifyFoxJumpCurve(this));
		RegisterCodeAnimNotify("Fox.JumpHorizontal", new CodeAnimNotifyFoxJumpHorizontal(this));
		RegisterCodeAnimNotify("Fox.TurnToTarget", new CodeAnimNotifyFoxTurnToTarget(this));
		RegisterCodeFunction(CodeFunctionAnimalFoxSetJumpTarget.FunctionName, new CodeFunctionAnimalFoxSetJumpTarget(this));
	}

	public override void OnEnd()
	{
		RestoreJumpMovement();
		ClearJumpTarget();
		base.OnEnd();
	}

	public void SetJumpTarget(IVector vec)
	{
		JumpTarget.DeepCopy(vec);
		HasJumpTarget = true;
	}

	public void ClearJumpTarget()
	{
		JumpTarget.Reset();
		HasJumpTarget = false;
	}

	public float TraceJumpGroundZ(Vector endPos)
	{
		return JumpMovement.TraceJumpGroundZ(ActorComp, endPos, "[CatJump] TraceGroundZ failed, no ground detected");
	}

	public void PrepareJumpMovement()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent actorComp = ActorComp;
		UCharacterMovementComponent val = actorComp?.MoveComp?.CharacterMovement;
		if (actorComp != null && val != null && !JumpMovement.Prepared)
		{
			JumpMovement.SavedGravityScale = val.GravityScale;
			((ACharacter)actorComp.Actor).SetAnimRootMotionTranslationScale(0f);
			val.GravityScale = 0f;
			JumpMovement.Prepared = true;
			if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1) || val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2))
			{
				val.SetMovementMode((EMovementMode)3, (byte)0);
			}
		}
	}

	public void RestoreJumpMovement()
	{
		CharacterActorComponent actorComp = ActorComp;
		if (actorComp != null && JumpMovement.Prepared)
		{
			((ACharacter)actorComp.Actor).SetAnimRootMotionTranslationScale(1f);
			UCharacterMovementComponent val = actorComp.MoveComp?.CharacterMovement;
			if (val != null)
			{
				val.GravityScale = JumpMovement.SavedGravityScale;
			}
			JumpMovement.Prepared = false;
		}
	}

	public void DoJumpLand()
	{
		RestoreJumpMovement();
		ClearJumpTarget();
		UCharacterMovementComponent val = ActorComp?.MoveComp?.CharacterMovement;
		if (val != null)
		{
			val.SetMovementMode((EMovementMode)1, (byte)0);
		}
	}
}
