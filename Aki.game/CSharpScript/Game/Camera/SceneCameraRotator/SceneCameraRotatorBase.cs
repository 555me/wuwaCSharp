using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Camera.SceneCameraRotator;

public abstract class SceneCameraRotatorBase
{
	protected SceneSubCamera? SubCamera;

	protected FightCameraLogicComponent? FightCameraLogicComp;

	protected float DeltaTime;

	protected bool IsNormalGravity = true;

	protected readonly Vector GravityUp = Vector.Create(0.0, 0.0, 1.0);

	protected readonly Rotator StartRotator = Rotator.Create();

	protected readonly Quat StartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Rotator WorkingRotator = Rotator.Create();

	protected readonly Quat WorkingQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Rotator ScratchRotator = Rotator.Create();

	protected readonly Quat ScratchQuat1 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat ScratchQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Vector ScratchVector1 = Vector.Create();

	protected readonly Vector ScratchVector2 = Vector.Create();

	protected readonly Vector ScratchVector3 = Vector.Create();

	public abstract bool IsValid();

	public abstract void ComputeExpectRotation();

	public abstract void ApplyRotationLimit();

	public abstract void ApplyRotationToCameraActor();

	public virtual void OnActivate()
	{
	}

	public virtual void OnDeactivate()
	{
	}

	public virtual void OnTick(SceneSubCamera? subCamera, FightCameraLogicComponent? fightCameraLogicComp, float deltaTime)
	{
		PrepareFrame(subCamera, fightCameraLogicComp, deltaTime);
		ComputeExpectRotation();
		ApplyRotationLimit();
		ApplyRotationToCameraActor();
	}

	public virtual void PrepareFrame(SceneSubCamera? subCamera, FightCameraLogicComponent? fightCameraLogicComp, float deltaTime)
	{
		SubCamera = subCamera;
		FightCameraLogicComp = fightCameraLogicComp;
		DeltaTime = deltaTime;
		if (subCamera != null && fightCameraLogicComp != null)
		{
			IsNormalGravity = fightCameraLogicComp.IsInNormalGravityMode();
			StartRotator.DeepCopy(subCamera.StartRotation);
			StartRotator.Quaternion(StartQuat);
			GravityUp.DeepCopy((Vector)(IsNormalGravity ? ((object)Vector.UpVectorProxy) : ((object)fightCameraLogicComp.GravityUp)));
		}
	}

	protected void ClearCameraGravityRoll()
	{
		WorkingQuat.RotateVector(Vector.ForwardVectorProxy, ScratchVector1);
		MathUtils.Instance.LookRotationForwardFirst(ScratchVector1, GravityUp, (object)WorkingQuat);
	}

	protected float ClampAngleByStartRotator(float angle, float startAngle, float minLimit, float maxLimit)
	{
		float num = MathUtils.Instance.WrapAngle(angle - startAngle);
		float num2 = MathUtils.Instance.Clamp(num, minLimit, maxLimit);
		return MathUtils.Instance.WrapAngle(num2 + startAngle);
	}

	protected void ApplyRotatorInputLimits(SceneFixInputData fixInput, Rotator startRot)
	{
		WorkingRotator.Pitch = ClampAngleByStartRotator(WorkingRotator.Pitch, startRot.Pitch, fixInput.PitchLimitMin, fixInput.PitchLimitMax);
		WorkingRotator.Yaw = ClampAngleByStartRotator(WorkingRotator.Yaw, startRot.Yaw, fixInput.YawLimitMin, fixInput.YawLimitMax);
	}

	protected void FixCameraPitchInSpecialGravity(float pitchMin, float pitchMax)
	{
		StartQuat.RotateVector(Vector.ForwardVectorProxy, ScratchVector1);
		float num = (float)Math.Asin(MathUtils.Instance.Clamp((float)ScratchVector1.DotProduct(GravityUp), -1f, 1f)) * 57.29578f;
		WorkingQuat.RotateVector(Vector.ForwardVectorProxy, ScratchVector2);
		float num2 = (float)Math.Asin(MathUtils.Instance.Clamp((float)ScratchVector2.DotProduct(GravityUp), -1f, 1f)) * 57.29578f;
		float num3 = MathUtils.Instance.WrapAngle(num2 - num);
		float num4 = MathUtils.Instance.Clamp(num3, pitchMin, pitchMax);
		if ((double)Math.Abs(num4 - num3) > 0.0001)
		{
			float num5 = num4 - num3;
			ScratchRotator.Set(num5, 0f, 0f);
			ScratchRotator.Quaternion(ScratchQuat1);
			WorkingQuat.Multiply(ScratchQuat1, ScratchQuat2);
			WorkingQuat.DeepCopy(ScratchQuat2);
		}
	}

	protected void FixCameraYawInSpecialGravity(float yawMin, float yawMax)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		StartQuat.RotateVector(Vector.ForwardVectorProxy, ScratchVector1);
		float num = (float)ScratchVector1.DotProduct(GravityUp);
		GravityUp.Multiply((double)num, ScratchVector3);
		ScratchVector1.SubtractionEqual(ScratchVector3);
		ScratchVector1.Normalize(9.99999993922529E-09);
		WorkingQuat.RotateVector(Vector.ForwardVectorProxy, ScratchVector2);
		float num2 = (float)ScratchVector2.DotProduct(GravityUp);
		GravityUp.Multiply((double)num2, ScratchVector3);
		ScratchVector2.SubtractionEqual(ScratchVector3);
		ScratchVector2.Normalize(9.99999993922529E-09);
		float num3 = (float)MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(ScratchVector1), Vector.op_Implicit(ScratchVector2));
		ScratchVector1.CrossProduct(ScratchVector2, ScratchVector3);
		float num4 = ((ScratchVector3.DotProduct(GravityUp) >= 0.0) ? 1f : (-1f));
		float num5 = num3 * num4;
		float num6 = MathUtils.Instance.Clamp(num5, yawMin, yawMax);
		if ((double)Math.Abs(num6 - num5) > 0.0001)
		{
			float num7 = num6 - num5;
			Quat.ConstructorByAxisAngle(GravityUp, num7 * ((float)Math.PI / 180f), ScratchQuat1);
			ScratchQuat1.Multiply(WorkingQuat, ScratchQuat2);
			WorkingQuat.DeepCopy(ScratchQuat2);
		}
	}

	protected void WriteCameraRotation()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		BP_CineCamera_C bP_CineCamera_C = SubCamera?.Camera;
		if (bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid())
		{
			((AActor)bP_CineCamera_C).K2_SetActorRotation(WorkingRotator.ToUeRotator(), false);
		}
	}
}
