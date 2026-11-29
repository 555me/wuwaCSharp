using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableBoomerangCastState : SceneItemManipulableCastState
{
	private readonly float Velocity;

	private readonly Vector? VelocityDirection;

	private readonly float RotateSpeed = 180f;

	private readonly Vector UpVector = Vector.Create();

	private readonly ICircumnutation? BoomerangConfig;

	private UCurveFloat? AngularVelocityCurve;

	private UCurveFloat? VelocityCurve;

	private float SimulationTimer;

	private readonly float LifeTime;

	private readonly float TimeStepLimit = 0.033f;

	private Vector PrevLoc = Vector.Create();

	private Vector LastLoc = Vector.Create();

	private float TempDelta;

	public SceneItemManipulableBoomerangCastState(SceneItemManipulatableComponent sceneItem, TSubclassOf<UCameraShakeBase> cameraShake, UKuroForceFeedbackEffect? gamepadShake)
		: base(sceneItem, cameraShake, gamepadShake)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		IThrowMotion motionConfig = SceneItem.Config.ThrowCfg.MotionConfig;
		BoomerangConfig = (ICircumnutation?)(object)((motionConfig is ICircumnutation) ? motionConfig : null);
		Velocity = BoomerangConfig.Velocity;
		RotateSpeed = BoomerangConfig.AngularVelocity;
		if (!StringUtils.IsEmpty(BoomerangConfig.AngularVelocityCurve))
		{
			ResourceSystem.Instance.LoadAsync<UCurveFloat>(BoomerangConfig.AngularVelocityCurve, (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
			{
				AngularVelocityCurve = result;
			}), 100, "js_undefined");
		}
		if (!StringUtils.IsEmpty(BoomerangConfig.VelocityCurve))
		{
			ResourceSystem.Instance.LoadAsync<UCurveFloat>(BoomerangConfig.VelocityCurve, (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
			{
				VelocityCurve = result;
			}), 100, "js_undefined");
		}
		VelocityDirection = Vector.Create();
		IThrowMotion motionConfig2 = SceneItem.Config.ThrowCfg.MotionConfig;
		IRenderTrajectoryConfig renderTrajectoryConfig = ((ICircumnutation)((motionConfig2 is ICircumnutation) ? motionConfig2 : null)).RenderTrajectoryConfig;
		LifeTime = ((renderTrajectoryConfig != null) ? new float?(renderTrajectoryConfig.Time) : ((float?)null)).GetValueOrDefault();
	}

	protected override void OnEnter()
	{
		base.OnEnter();
		SimulationTimer = 0f;
		PrevLoc.DeepCopy(LastLoc);
		if (HitCallback != null)
		{
			SceneItem.ActorComp.Owner.OnActorHit.Add(HitCallback);
		}
		SceneItem.ForceMoving = true;
	}

	public void SetVelocityDirection(Vector dire)
	{
		VelocityDirection.DeepCopy(dire);
	}

	protected override void OnTick(float delta)
	{
		TempDelta += delta;
		while (TempDelta > TimeStepLimit)
		{
			UpdateLocation(TimeStepLimit);
			TempDelta -= TimeStepLimit;
		}
		UpdateRotationAccordingToVelocity();
	}

	protected override void UpdateLocation(float delta)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SimulationTimer += delta;
		Vector slalomLocation = GetSlalomLocation(PrevLoc, VelocityDirection, UpVector, delta);
		SceneItem.ActorComp.SetActorLocation(slalomLocation.ToUeVector(false), "[ManipulableCastState.UpdateSlalomLocation]");
		PrevLoc = slalomLocation;
	}

	private Vector GetSlalomLocation(Vector startLoc, Vector velocityDirection, Vector upVector, float timeStep)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		float num = RotateSpeed * timeStep;
		UCurveFloat? angularVelocityCurve = AngularVelocityCurve;
		if (angularVelocityCurve != null && ((UnrealObject)angularVelocityCurve).IsValid())
		{
			num *= AngularVelocityCurve.GetFloatValue(SimulationTimer);
		}
		num *= (float)(((int)BoomerangConfig.Direction == 0) ? 1 : (-1));
		num = (float)Math.Floor(num * 100f) / 100f;
		velocityDirection.RotateAngleAxis((double)num, upVector, velocityDirection);
		Vector val = Vector.Create();
		velocityDirection.Multiply((double)(Velocity * timeStep), val);
		UCurveFloat? velocityCurve = VelocityCurve;
		if (velocityCurve != null && ((UnrealObject)velocityCurve).IsValid())
		{
			val.MultiplyEqual((double)VelocityCurve.GetFloatValue(SimulationTimer));
		}
		val.Set(Math.Floor(val.X * 100.0) / 100.0, Math.Floor(val.Y * 100.0) / 100.0, Math.Floor(val.Z * 100.0) / 100.0);
		startLoc.Addition(val, val);
		return val;
	}

	public List<Vector> GetCastPath(Vector targetDirection, float? time = null)
	{
		List<Vector> list = new List<Vector>();
		VelocityDirection.DeepCopy(targetDirection);
		LastLoc = Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocationProxy);
		Vector val = Vector.Create((IVector)(object)LastLoc);
		Vector val2 = Vector.Create((IVector)(object)Vector.UpVectorProxy);
		val2.CrossProduct(VelocityDirection, val2);
		val2.Normalize(9.99999993922529E-09);
		UpVector.DeepCopy(val2);
		VelocityDirection.CrossProduct(UpVector, UpVector);
		UpVector.Normalize(9.99999993922529E-09);
		SimulationTimer = 0f;
		list.Add(val);
		float num = time ?? LifeTime;
		for (float num2 = 0f; num2 < num; num2 += TimeStepLimit)
		{
			SimulationTimer += TimeStepLimit;
			Vector slalomLocation = GetSlalomLocation(val, targetDirection, UpVector, TimeStepLimit);
			val = slalomLocation;
			list.Add(slalomLocation);
		}
		return list;
	}

	public override bool IsNoLockCasting()
	{
		return true;
	}
}
