using System;
using UnrealEngine;

public class CodeAnimNotifyFoxTurnToTarget : CodeAnimNotifyBase
{
	public const string EventName = "Fox.TurnToTarget";

	private readonly Vector TmpDir = Vector.Create();

	private readonly Quat StartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat ResultQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator ResultRotator = Rotator.Create();

	private float TotalDuration;

	private float ElapsedTime;

	private CharacterActorComponent? ActorComp;

	private readonly IAnimalJumpSkill SpecialSkill;

	public CodeAnimNotifyFoxTurnToTarget(IAnimalJumpSkill specialSkill)
	{
		SpecialSkill = specialSkill;
	}

	public override void OnNotifyBegin(float totalDuration, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		if (!SpecialSkill.HasJumpTarget)
		{
			return;
		}
		CharacterActorComponent component = ownerEntity.GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			CharacterMoveComponent component2 = ownerEntity.GetComponent<CharacterMoveComponent>();
			if (component2 != null)
			{
				ActorComp = component;
				TotalDuration = totalDuration;
				ElapsedTime = 0f;
				Vector actorLocationProxy = component.ActorLocationProxy;
				Vector jumpTarget = SpecialSkill.JumpTarget;
				Vector tmpDir = TmpDir;
				tmpDir.Set(jumpTarget.X - actorLocationProxy.X, jumpTarget.Y - actorLocationProxy.Y, jumpTarget.Z - actorLocationProxy.Z);
				Vector gravityDirect = component2.GravityDirect;
				double num = tmpDir.X * gravityDirect.X + tmpDir.Y * gravityDirect.Y + tmpDir.Z * gravityDirect.Z;
				tmpDir.Set(tmpDir.X - num * gravityDirect.X, tmpDir.Y - num * gravityDirect.Y, tmpDir.Z - num * gravityDirect.Z);
				tmpDir.Normalize(9.99999993922529E-09);
				Vector gravityUp = component2.GravityUp;
				MathUtils.Instance.LookRotationUpFirst(tmpDir, gravityUp, (object)TargetQuat);
				Rotator actorRotationProxy = component.ActorRotationProxy;
				Rotator.Create(actorRotationProxy.Pitch, actorRotationProxy.Yaw, actorRotationProxy.Roll).Quaternion(StartQuat);
				Rotator val = Rotator.Create();
				TargetQuat.Rotator(val);
			}
		}
	}

	public override void OnNotifyTick(float delta, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && !(TotalDuration <= 0f))
		{
			ElapsedTime = Math.Min(ElapsedTime + delta, TotalDuration);
			float num = ElapsedTime / TotalDuration;
			Quat.Slerp(StartQuat, TargetQuat, num, ResultQuat);
			ResultQuat.Rotator(ResultRotator);
			ActorComp.SetActorRotation(ResultRotator.ToUeRotator(), "CodeAnimNotifyFoxTurnToTarget", sweep: false);
		}
	}

	public override void OnNotifyEnd(FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		ActorComp = null;
	}
}
