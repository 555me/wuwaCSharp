using System;
using UnrealEngine;

public class BulletMoveInfo : IStaticVariableResetter
{
	public Transform SocketTransform = Transform.Create();

	public Vector BulletSpeedDir = Vector.Create();

	public Vector UpdateDirVector = Vector.Create();

	public float BulletSpeedRatio;

	public float BulletSpeed;

	public Rotator GravityMoveRotator = Rotator.Create();

	public Vector GravityMoveForward = Vector.Create();

	public float BulletSpeedZ;

	public float BulletSpeed2D;

	public float Gravity;

	public Rotator BeginSpeedRotator = Rotator.Create();

	public Rotator TraceRotator = Rotator.Create();

	public Vector RoundCenterLastLocation = Vector.Create();

	public Vector RoundCenter = Vector.Create();

	public Vector RoundOnceAxis = Vector.Create();

	public bool IsOnBaseMovement;

	public Vector LastBaseMovementSpeed = Vector.Create();

	public Rotator FollowBoneBulletRotator = Rotator.Create();

	public Vector BaseAdditiveAccelerate = Vector.Create();

	public Vector AdditiveAccelerate = Vector.Create();

	public UCurveVector? AdditiveAccelerateCurve;

	public Vector V0 = Vector.Create();

	public double MinFollowHeight;

	public double SpeedFollowTarget = 1.0;

	public bool FollowTargetBottom = true;

	public Vector LocationFollowTarget = Vector.Create();

	public Vector ObstaclesOffset = Vector.Create();

	public Vector LastFramePosition = Vector.Create();

	[StaticVariableRuleIgnore]
	public static readonly Transform TempTransform1;

	public UTraceLineElement? AimedLineTraceElement;

	public static UTraceLineElement? StickGroundLineTrace;

	public static UTraceLineElement? StickWaterLineTrace;

	public static UTraceSphereElement? StickWaterSphereTrace;

	public bool ActorRotateParabola;

	public float AroundAngle;

	static BulletMoveInfo()
	{
		TempTransform1 = Transform.Create();
		StickGroundLineTrace = null;
		StickWaterLineTrace = null;
		StickWaterSphereTrace = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Clear()
	{
		SocketTransform.Reset();
		BulletSpeedDir.Reset();
		UpdateDirVector.Reset();
		BulletSpeedRatio = 0f;
		BulletSpeed = 0f;
		GravityMoveRotator.Reset();
		GravityMoveForward.Reset();
		BulletSpeedZ = 0f;
		BulletSpeed2D = 0f;
		Gravity = 0f;
		BeginSpeedRotator.Reset();
		TraceRotator.Reset();
		RoundCenterLastLocation.Reset();
		RoundCenter.Reset();
		RoundOnceAxis.Reset();
		IsOnBaseMovement = false;
		LastBaseMovementSpeed.Reset();
		Gravity = 0f;
		FollowBoneBulletRotator.Reset();
		BaseAdditiveAccelerate.Reset();
		AdditiveAccelerate.Reset();
		AdditiveAccelerateCurve = null;
		V0.Reset();
		MinFollowHeight = 0.0;
		SpeedFollowTarget = 0.0;
		FollowTargetBottom = true;
		ObstaclesOffset.Reset();
		LastFramePosition.Reset();
		BulletTraceElementPool.RecycleTraceLineElement(AimedLineTraceElement);
		AimedLineTraceElement = null;
		ActorRotateParabola = false;
		AroundAngle = 0f;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		StickGroundLineTrace = null;
		StickWaterLineTrace = null;
		StickWaterSphereTrace = null;
	}
}
