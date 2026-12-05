using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.PathLine;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulatableCastProjectileState(SceneItemManipulatableComponent SceneItem, Nullable CameraShake, UKuroForceFeedbackEffect? GamepadShake) : SceneItemManipulableCastState(SceneItem, CameraShake, GamepadShake)
{
	private USplineComponent? SplineComponent;

	private AActor? SplineActor;

	private USplineComponent? AfterPortalSplineComponent;

	private AActor? AfterPortalSplineActor;

	private float MoveSpeed;

	private float Distance;

	private Vector LastLocation = Vector.Create();

	private Vector CurrentDirection = Vector.Create();

	private bool IsAfterPortal;

	protected override void OnEnter()
	{
		base.OnEnter();
		GeneratePredictProjectilePoints();
		MoveSpeed = SceneItem.ManipulateBaseConfig.抛物瞄准模式初速度;
		Distance = 0f;
		LastLocation = Vector.Create((IVector)(object)SceneItem.LastHoldingLocation);
		IsAfterPortal = false;
		if (NeedNotifyServer)
		{
			LevelGamePlayController.Instance.ManipulatableBeCastOrDrop2Server(((ObjectBase)((EntityComponent)SceneItem).Entity).Id, (EControlState)1);
		}
		if (EnterCallback != null)
		{
			EnterCallback();
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		float num = MoveSpeed * delta;
		Distance += num;
		FVectorDouble value = (IsAfterPortal ? AfterPortalSplineComponent.D_GetLocationAtDistanceAlongSpline(Distance, (ESplineCoordinateSpace)1) : SplineComponent.D_GetLocationAtDistanceAlongSpline(Distance, (ESplineCoordinateSpace)1));
		SceneItem.ActorComp.SetActorLocation(value);
		if (!IsAfterPortal && Distance >= SplineComponent.GetSplineLength())
		{
			if (AfterPortalSplineComponent == null)
			{
				SceneItem.CastFreeState.NeedNotifyServer = false;
				SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.BeCastingFree, "CastProjectileState over spline and no afterPortal");
			}
			else
			{
				IsAfterPortal = true;
				SceneItem.ActorComp.SetActorLocation(AfterPortalSplineComponent.D_GetLocationAtDistanceAlongSpline(0f, (ESplineCoordinateSpace)1), "[SceneItemManipulatableCastProjectileState] OnTeleport", sweep: false);
				Distance = 0f;
			}
		}
		else if (IsAfterPortal && Distance >= AfterPortalSplineComponent.GetSplineLength())
		{
			SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.Reset, "CastProjectileState over spline");
		}
		SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.DynamicWaitSleep;
		CurrentDirection = Vector.Create();
		SceneItem.ActorComp.ActorLocationProxy.Subtraction(LastLocation, CurrentDirection);
		CurrentDirection.Normalize(9.99999993922529E-09);
		LastLocation = Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocation);
	}

	protected override void OnExit()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		base.OnExit();
		SceneItem.ActorComp.GetPrimitiveComponent().SetPhysicsLinearVelocity(CurrentDirection.MultiplyEqual((double)MoveSpeed).ToUeVectorOld(), false, default(FName));
		AActor? splineActor = SplineActor;
		if (splineActor != null && ((UnrealObject)splineActor).IsValid())
		{
			ActorSystem.Instance.Put("SceneItemManipulatableCastProjectileState.OnExit1", SplineActor, (TClearFunction)null);
			SplineActor = null;
			SplineComponent = null;
		}
		AActor? afterPortalSplineActor = AfterPortalSplineActor;
		if (afterPortalSplineActor != null && ((UnrealObject)afterPortalSplineActor).IsValid())
		{
			ActorSystem.Instance.Put("SceneItemManipulatableCastProjectileState.OnExit2", AfterPortalSplineActor, (TClearFunction)null);
			AfterPortalSplineActor = null;
			AfterPortalSplineComponent = null;
		}
	}

	private void GeneratePredictProjectilePoints()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = SceneItem.LastHoldingLocation.ToUeVector(false);
		TArray<FVectorDouble> projectilePath = ManipulaterModel.Instance.GetProjectilePath();
		TArray<FVectorDouble> afterPortalProjectilePath = ManipulaterModel.Instance.GetAfterPortalProjectilePath();
		Vector val2 = Vector.Create((IVector)(object)projectilePath.Get(projectilePath.Num() - 1));
		val2.SubtractionEqual(Vector.Create((IVector)(object)projectilePath.Get(projectilePath.Num() - 2)));
		val2.Normalize(9.99999993922529E-09);
		if (afterPortalProjectilePath.Num() <= 0)
		{
			Vector val3 = Vector.Create((IVector)(object)projectilePath.Get(projectilePath.Num() - 1));
			val3.AdditionEqual(val2.MultiplyEqual((double)(SceneItem.ManipulateBaseConfig.抛物瞄准射线检测半径 * 2f)));
			projectilePath.Add(val3.ToUeVector(false));
		}
		else
		{
			Vector val4 = Vector.Create((IVector)(object)afterPortalProjectilePath.Get(afterPortalProjectilePath.Num() - 1));
			val4.AdditionEqual(val2.MultiplyEqual((double)(SceneItem.ManipulateBaseConfig.抛物瞄准射线检测半径 * 2f)));
			afterPortalProjectilePath.Add(val4.ToUeVector(false));
		}
		SplineActor = ActorSystem.Instance.Get(BP_BasePathLine_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		SplineActor.D_K2_SetActorLocation(val, false, ref WorldGlobal.SweepHitResult, true);
		UActorComponent componentByClass = SplineActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()));
		SplineComponent = (USplineComponent?)(object)((componentByClass is USplineComponent) ? componentByClass : null);
		SplineComponent.D_SetSplinePoints(ref projectilePath, (ESplineCoordinateSpace)0, true);
		if (afterPortalProjectilePath.Num() > 0)
		{
			AfterPortalSplineActor = ActorSystem.Instance.Get(BP_BasePathLine_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
			Nullable afterPortalStartPosition = ManipulaterModel.Instance.GetAfterPortalStartPosition();
			if (afterPortalStartPosition.HasValue)
			{
				AfterPortalSplineActor.D_K2_SetActorLocation(afterPortalStartPosition.Value, false, ref WorldGlobal.SweepHitResult, true);
			}
			UActorComponent componentByClass2 = AfterPortalSplineActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()));
			AfterPortalSplineComponent = (USplineComponent?)(object)((componentByClass2 is USplineComponent) ? componentByClass2 : null);
			AfterPortalSplineComponent.D_SetSplinePoints(ref afterPortalProjectilePath, (ESplineCoordinateSpace)0, true);
		}
	}

	public override bool IsNoLockCasting()
	{
		return true;
	}
}
