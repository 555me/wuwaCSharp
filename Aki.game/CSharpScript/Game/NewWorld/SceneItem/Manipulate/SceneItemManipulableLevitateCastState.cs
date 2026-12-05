using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableLevitateCastState : SceneItemManipulableCastState, IStaticVariableResetter
{
	private const float SPHERE_TRACE_RADIUS = 50f;

	private const string PROFILE_KEY = "[SceneItemManipulableLevitateCastState.GetTraceResult]";

	private readonly IThrowMotionLevitate? LevitateConfig;

	private static UTraceSphereElement? _sphereTrace;

	private readonly float Velocity;

	private readonly Vector? VelocityDirection;

	private UCurveFloat? VelocityCurve;

	private readonly float LifeTime;

	private readonly float TimeStepLimit = 0.033f;

	private float SimulationTimer;

	private Vector PrevLoc = Vector.Create();

	private float MaxDistance;

	private float TotalDistance;

	private readonly Vector MoveStartLocation = Vector.Create();

	private readonly Vector MoveEndLocation = Vector.Create();

	private readonly Vector MoveDirection = Vector.Create();

	static SceneItemManipulableLevitateCastState()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_sphereTrace = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_sphereTrace = null;
	}

	public SceneItemManipulableLevitateCastState(SceneItemManipulatableComponent sceneItem, TSubclassOf<UCameraShakeBase> cameraShake, UKuroForceFeedbackEffect? gamepadShake)
		: base(sceneItem, cameraShake, gamepadShake)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		LevitateConfig = (IThrowMotionLevitate)SceneItem.Config.ThrowCfg.MotionConfig;
		Velocity = LevitateConfig.Velocity;
		VelocityDirection = Vector.Create();
		IRenderTrajectoryConfig renderTrajectoryConfig = LevitateConfig.RenderTrajectoryConfig;
		float? num = ((renderTrajectoryConfig != null) ? new float?(renderTrajectoryConfig.Time) : ((float?)null));
		LifeTime = ((num.HasValue && num.GetValueOrDefault() != 0f) ? Math.Min(num.Value, LevitateConfig.MoveTime) : LevitateConfig.MoveTime);
		TotalDistance = Velocity * LifeTime;
		MaxDistance = TotalDistance;
		if (!StringUtils.IsEmpty(LevitateConfig.VelocityCurve))
		{
			ResourceSystem.Instance.LoadAsync<UCurveFloat>(LevitateConfig.VelocityCurve, (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
			{
				VelocityCurve = result;
				List<Vector> castPath = GetCastPath(ignoreTrace: true);
				MaxDistance = (float)Vector.Dist(castPath[0], castPath[castPath.Count - 1]);
			}), 100, "js_undefined");
		}
	}

	protected override void OnEnter()
	{
		base.OnEnter();
		SimulationTimer = 0f;
		PrevLoc.DeepCopy(MoveStartLocation);
		SceneItem.ActorComp.Owner.OnActorHit.Add((Action<AActor, AActor, FVector, FHitResult>)StopOnHit);
		SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.Kinematic;
		SceneItem.ForceMoving = true;
	}

	protected override void OnExit()
	{
		SceneItem.ActorComp.Owner.OnActorHit.Remove((Action<AActor, AActor, FVector, FHitResult>)StopOnHit);
		SceneItem.ForceMoving = false;
		RequestToLevitate();
	}

	private void RequestToLevitate()
	{
		BeControlledEntityHoverRequest val = BeControlledEntityHoverRequest.Create();
		val.EntityId = MathUtils.Instance.NumberToLong(SceneItem.ActorComp.CreatureData.GetCreatureDataId());
		Net.Instance.Call((ERequestMessageId)15955, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			BeControlledEntityHoverResponse val2 = (BeControlledEntityHoverResponse)msg;
			Nullable val3 = ((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
			if (!val3.HasValue || (int)val3.GetValueOrDefault() != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)27351);
			}
		}), 0);
	}

	public void SetVelocityDirection(Vector dire)
	{
		VelocityDirection.DeepCopy(dire);
	}

	protected override void OnTick(float delta)
	{
		UpdateLocation(delta);
		UpdateRotationAccordingToVelocity();
	}

	protected override void UpdateLocation(float delta)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		SimulationTimer += delta;
		SimulationTimer = Math.Min(SimulationTimer, LifeTime);
		Vector location = GetLocation(PrevLoc, delta);
		if (SceneItem.CurrentState == this)
		{
			SceneItem.ActorComp.SetActorLocation(location.ToUeVector(false), "[SceneItemManipulableLevitateCastState.UpdateLocation]");
			PrevLoc = location;
			if (location.Equals(MoveEndLocation, 9.999999747378752E-05) && SceneItem.CurrentState == this)
			{
				SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.Reset, "LevitateCastState Finish");
			}
			if (SimulationTimer >= LifeTime && SceneItem.CurrentState == this)
			{
				SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.Reset, "LevitateCastState OverTime");
			}
		}
	}

	private Vector GetLocation(Vector startLoc, float timeStep)
	{
		Vector val = Vector.Create();
		MoveDirection.Multiply((double)(Velocity * timeStep), val);
		UCurveFloat? velocityCurve = VelocityCurve;
		if (velocityCurve != null && ((UnrealObject)velocityCurve).IsValid())
		{
			val.MultiplyEqual((double)VelocityCurve.GetFloatValue(SimulationTimer));
		}
		val.Set((double)(MathF.Floor((float)val.X * 100f) / 100f), (double)(MathF.Floor((float)val.Y * 100f) / 100f), (double)(MathF.Floor((float)val.Z * 100f) / 100f));
		startLoc.Addition(val, val);
		if (Vector.Distance(val, MoveStartLocation) > (double)TotalDistance)
		{
			val = MoveEndLocation;
		}
		return val;
	}

	public List<Vector> GetCastPath(bool ignoreTrace = false)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!ignoreTrace)
		{
			GetTraceResult();
		}
		else
		{
			CameraController.Instance.MainModel.CameraRotator.Vector(MoveDirection);
			Vector moveStartLocation = MoveStartLocation;
			FVectorDouble actorLocation = SceneItem.ActorComp.ActorLocation;
			moveStartLocation.DeepCopy(ref actorLocation);
		}
		List<Vector> list = new List<Vector>();
		Vector val = Vector.Create((IVector)(object)MoveStartLocation);
		list.Add(val);
		float lifeTime = LifeTime;
		SimulationTimer = 0f;
		for (float num = 0f; num < lifeTime; num += TimeStepLimit)
		{
			SimulationTimer += TimeStepLimit;
			Vector location = GetLocation(val, TimeStepLimit);
			val = location;
			list.Add(location);
			if (location.Equals(MoveEndLocation, 9.999999747378752E-05))
			{
				break;
			}
		}
		return list;
	}

	private void InitTraceInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		_sphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)_sphereTrace).WorldContextObject = (UObject)(object)SceneItem.ActorComp.Owner;
		((UTraceBaseElement)_sphereTrace).bIsSingle = true;
		((UTraceBaseElement)_sphereTrace).bIgnoreSelf = true;
		TArray<TEnumAsByte<EObjectTypeQuery>> val = new TArray<TEnumAsByte<EObjectTypeQuery>>();
		val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStatic));
		val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.Pawn));
		val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.PawnMonster));
		val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.Destructible));
		((UTraceBaseElement)_sphereTrace).SetObjectTypesQuery(ref val);
		SceneItemManipulatableComponent? sceneItem = SceneItem;
		object obj;
		if (sceneItem == null)
		{
			obj = null;
		}
		else
		{
			TeleControl2? config = sceneItem.Config;
			obj = ((config != null) ? config.ThrowCfg.MotionConfig : null);
		}
		IThrowMotionLevitate val2 = (IThrowMotionLevitate)((obj is IThrowMotionLevitate) ? obj : null);
		UTraceSphereElement? sphereTrace = _sphereTrace;
		float? num = ((val2 != null) ? val2.RayRadius : ((float?)null));
		sphereTrace.Radius = ((num.HasValue && num.GetValueOrDefault() != 0f) ? val2.RayRadius.Value : 50f);
		((UTraceBaseElement)_sphereTrace).DrawTime = 5f;
	}

	private void GetTraceResult()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Vector moveStartLocation = MoveStartLocation;
		FVectorDouble actorLocation = SceneItem.ActorComp.ActorLocation;
		moveStartLocation.DeepCopy(ref actorLocation);
		Vector val = Vector.Create(0.0, 0.0, 0.0);
		CameraController.Instance.MainModel.CameraRotator.Vector(val);
		if (_sphereTrace == null)
		{
			InitTraceInfo();
		}
		Vector val2 = Vector.Create((IVector)(object)CameraController.Instance.MainModel.CameraLocation);
		Vector val3 = Vector.Create((IVector)(object)val2);
		val3.AdditionEqual(val.MultiplyEqual((double)MaxDistance));
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)_sphereTrace, (IVector)(object)val2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)_sphereTrace, (IVector)(object)val3);
		bool flag = TraceElementCommon.Instance.SphereTrace(_sphereTrace, "[SceneItemManipulableLevitateCastState.GetTraceResult]");
		MoveEndLocation.DeepCopy(val3);
		if (flag && ((UTraceBaseElement)_sphereTrace).HitResult.bBlockingHit)
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)_sphereTrace).HitResult, 0, (IVector)(object)MoveEndLocation);
		}
		TotalDistance = (float)Vector.Dist(MoveStartLocation, MoveEndLocation);
		MoveDirection.DeepCopy(MoveEndLocation);
		MoveDirection.SubtractionEqual(MoveStartLocation);
		MoveDirection.Normalize(9.99999993922529E-09);
	}

	private void StopOnHit(AActor? selfActor, AActor? otherActor, FVector vector, FHitResult hitResult)
	{
		SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.Reset, "LevitateCastState OnHit");
	}

	public override bool IsNoLockCasting()
	{
		return true;
	}
}
