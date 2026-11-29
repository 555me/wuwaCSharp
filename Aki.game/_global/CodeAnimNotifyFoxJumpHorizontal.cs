using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class CodeAnimNotifyFoxJumpHorizontal : CodeAnimNotifyBase
{
	public const string EventName = "Fox.JumpHorizontal";

	private const float PEAK_HEIGHT = 15f;

	private const float MS_PER_SECOND = 1000f;

	private const float FIX_LOCATION_TOLERANCE = 5f;

	private const float DEBUG_SPHERE_RADIUS = 5f;

	private readonly Vector TmpOffset = Vector.Create();

	private float StartX;

	private float StartY;

	private float StartZ;

	private float TargetX;

	private float TargetY;

	private float TargetZ;

	private float Gravity;

	private float InitialVz;

	private float TotalFlightTime;

	private float Elapsed;

	private bool Landed;

	private CharacterMoveComponent? MoveComp;

	private CharacterActorComponent? ActorComp;

	private readonly IAnimalJumpSkill SpecialSkill;

	public CodeAnimNotifyFoxJumpHorizontal(IAnimalJumpSkill specialSkill)
	{
		SpecialSkill = specialSkill;
	}

	private void DoLand()
	{
		Landed = true;
		SpecialSkill.DoJumpLand();
	}

	public override void OnNotifyBegin(float totalDuration, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		if (!SpecialSkill.HasJumpTarget || SpecialSkill.JumpTarget.IsNearlyZero(9.999999747378752E-05))
		{
			return;
		}
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		CharacterActorComponent component = ownerEntity.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return;
		}
		MoveComp = ownerEntity.GetComponent<CharacterMoveComponent>();
		if (MoveComp == null)
		{
			return;
		}
		ActorComp = component;
		UCharacterMovementComponent characterMovement = MoveComp.CharacterMovement;
		if (characterMovement != null)
		{
			Vector actorLocationProxy = component.ActorLocationProxy;
			Vector jumpTarget = SpecialSkill.JumpTarget;
			StartX = (float)actorLocationProxy.X;
			StartY = (float)actorLocationProxy.Y;
			StartZ = (float)actorLocationProxy.Z;
			TargetX = (float)jumpTarget.X;
			TargetY = (float)jumpTarget.Y;
			TargetZ = SpecialSkill.TraceJumpGroundZ(jumpTarget) + component.ScaledHalfHeight + 5f;
			float num = (Gravity = 0f - ((UMovementComponent)characterMovement).GetGravityZ());
			float num2 = 15f;
			InitialVz = (float)Math.Sqrt(2f * num * num2);
			float num3 = (float)Math.Sqrt(2f * num2 / num);
			float num4 = (float)actorLocationProxy.Z + num2 - TargetZ;
			if (num4 <= 0f)
			{
				TotalFlightTime = num3;
			}
			else
			{
				float num5 = (float)Math.Sqrt(2f * num4 / num);
				TotalFlightTime = num3 + num5;
			}
			Elapsed = 0f;
			Landed = false;
			SpecialSkill.PrepareJumpMovement();
		}
	}

	public override void OnNotifyTick(float delta, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp == null || ActorComp == null || Landed)
		{
			return;
		}
		Elapsed += delta;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		bool flag = default;
		if (payload.BoolValues.TryGetValue("Debug", ref flag) & flag)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, ActorComp.ActorLocation, 5f, 5, (Nullable)ColorUtils.LinearCyan, 10f, 0f);
		}
		if (Elapsed >= TotalFlightTime)
		{
			TmpOffset.Set((double)TargetX - actorLocationProxy.X, (double)TargetY - actorLocationProxy.Y, (double)TargetZ - actorLocationProxy.Z);
			MoveComp.MoveCharacter(TmpOffset, delta);
			DoLand();
			return;
		}
		float elapsed = Elapsed;
		float num = elapsed / TotalFlightTime;
		float num2 = StartX + (TargetX - StartX) * num;
		float num3 = StartY + (TargetY - StartY) * num;
		float num4 = StartZ + InitialVz * elapsed - 0.5f * Gravity * elapsed * elapsed;
		TmpOffset.Set((double)num2 - actorLocationProxy.X, (double)num3 - actorLocationProxy.Y, (double)num4 - actorLocationProxy.Z);
		MoveComp.MoveCharacter(TmpOffset, delta);
		if ((float)ActorComp.ActorLocationProxy.Z - TargetZ <= 5f)
		{
			DoLand();
		}
	}

	public override void OnNotifyEnd(FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		if (MoveComp != null && ActorComp != null && !Landed)
		{
			Vector actorLocationProxy = ActorComp.ActorLocationProxy;
			TmpOffset.Set((double)TargetX - actorLocationProxy.X, (double)TargetY - actorLocationProxy.Y, (double)TargetZ - actorLocationProxy.Z);
			MoveComp.MoveCharacter(TmpOffset, 0f);
			DoLand();
		}
		MoveComp = null;
		ActorComp = null;
	}
}
