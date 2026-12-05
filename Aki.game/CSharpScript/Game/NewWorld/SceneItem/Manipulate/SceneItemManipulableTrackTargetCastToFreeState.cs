using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableTrackTargetCastToFreeState : SceneItemManipulableCastState, IStaticVariableResetter
{
	private const string PROFILE_KEY = "[SceneItemManipulableTrackTargetCastToFreeState.OnEnter]";

	private const float MAX_DISTANCE = 5000f;

	private const float SPHERE_TRACE_RADIUS = 1f;

	private static UTraceSphereElement? _sphereTrace;

	private Vector? StartCameraLocation;

	private Vector? MoveStartLocation;

	private Vector? MoveEndLocation;

	private Vector? MoveDirection;

	private float? TotalDistance;

	private bool IsPastEnd;

	private float MoveSpeed;

	public SceneItemManipulableTrackTargetCastToFreeState(SceneItemManipulatableComponent sceneItem, Nullable cameraShake, UKuroForceFeedbackEffect? gamepadShake)
		: base(sceneItem, cameraShake, gamepadShake)
	{
	}

	static SceneItemManipulableTrackTargetCastToFreeState()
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

	public void SetStartCameraLocation(Vector inStartCameraLocation)
	{
		StartCameraLocation = inStartCameraLocation;
	}

	protected override void OnEnter()
	{
		base.OnEnter();
		if (StartCameraLocation != null)
		{
			IsPastEnd = false;
			MoveStartLocation = Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocationProxy);
			IThrowMotion motionConfig = SceneItem.Config.ThrowCfg.MotionConfig;
			IThrowMotionTrackTarget val = (IThrowMotionTrackTarget)(object)((motionConfig is IThrowMotionTrackTarget) ? motionConfig : null);
			MoveSpeed = val.Velocity;
			TotalDistance = 5000f;
			Vector val2 = Vector.Create(0.0, 0.0, 0.0);
			CameraController.Instance.MainModel.CameraRotator.Vector(val2);
			if (_sphereTrace == null)
			{
				InitTraceInfo();
			}
			Vector val3 = Vector.Create((IVector)(object)StartCameraLocation);
			val3.AdditionEqual(val2.MultiplyEqual(5000.0));
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)_sphereTrace, (IVector)(object)StartCameraLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)_sphereTrace, (IVector)(object)val3);
			bool flag = TraceElementCommon.Instance.SphereTrace(_sphereTrace, "[SceneItemManipulableTrackTargetCastToFreeState.OnEnter]");
			MoveEndLocation = Vector.Create((IVector)(object)val3);
			if (flag && ((UTraceBaseElement)_sphereTrace).HitResult.bBlockingHit)
			{
				TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)_sphereTrace).HitResult, 0, (IVector)(object)MoveEndLocation);
				TotalDistance = (float)Vector.Dist(MoveStartLocation, MoveEndLocation);
			}
			MoveDirection = Vector.Create((IVector)(object)MoveEndLocation);
			MoveDirection.SubtractionEqual(MoveStartLocation);
			MoveDirection.Normalize(9.99999993922529E-09);
			if (NeedNotifyServer)
			{
				LevelGamePlayController.Instance.ManipulatableBeCastOrDrop2Server(((ObjectBase)((EntityComponent)SceneItem).Entity).Id, (EControlState)1);
			}
			if (EnterCallback != null)
			{
				EnterCallback();
			}
			SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.Kinematic;
		}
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
		_sphereTrace.Radius = 1f;
		((UTraceBaseElement)_sphereTrace).DrawTime = 5f;
	}

	protected override void OnExit()
	{
		base.OnExit();
		StartCameraLocation = null;
	}

	protected override void OnTick(float delta)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create((IVector)(object)Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocationProxy));
		Vector val2 = Vector.Create((IVector)(object)MoveDirection);
		val.AdditionEqual(val2.MultiplyEqual((double)(MoveSpeed * delta)));
		if (!IsPastEnd)
		{
			SceneItem.ActorComp.SetActorLocation(val.ToUeVector(false), "[SceneItemManipulableTrackTargetCastToFreeState.UpdateLocation]");
		}
		TotalDistance -= MoveSpeed * delta;
		if (!IsPastEnd && TotalDistance <= 0f)
		{
			if (SceneItem?.CurrentState != this)
			{
				return;
			}
			IsPastEnd = true;
			SceneItem.TryEnableTick();
			SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.DynamicWaitSleep;
			val2 = Vector.Create((IVector)(object)MoveDirection);
			SceneItem.ActorComp.GetPrimitiveComponent().SetPhysicsLinearVelocity(val2.MultiplyEqual((double)MoveSpeed).ToUeVectorOld(), false, default(FName));
		}
		if (SceneItem.ManipulateBaseConfig.随速度调整朝向 && !AfterHit)
		{
			FVectorDouble val3 = Vector.Create((IVector)(object)MoveDirection.ToUeVector(false)).ToUeVector(false);
			FVectorDouble actorLocation = SceneItem.ActorComp.ActorLocation;
			FVectorDouble actorLocation2 = SceneItem.ActorComp.ActorLocation;
			FVectorDouble val4 = (ref actorLocation2) + (ref val3);
			FRotator value = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref val4);
			SceneItem.ActorComp.SetActorRotation(value, "[ManipulableCastState.UpdateRotationAccordingToVelocity]", sweep: false);
		}
	}

	public override bool IsNoLockCasting()
	{
		return true;
	}
}
