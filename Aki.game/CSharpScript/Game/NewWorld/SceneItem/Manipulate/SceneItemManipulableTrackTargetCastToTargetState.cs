using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

internal class SceneItemManipulableTrackTargetCastToTargetState : SceneItemManipulableCastState
{
	private BaseActorComponent? TargetActor;

	private USkeletalMeshComponent? TargetSkeletalMesh;

	private Nullable TargetSocketName;

	private float? Speed;

	private UCurveFloat? SpeedCurve;

	private float? AngularSpeed;

	private UCurveFloat? AngularSpeedCurve;

	private Vector? CurrentDirection;

	public SceneItemManipulableTrackTargetCastToTargetState(SceneItemManipulatableComponent sceneItem, Nullable cameraShake, UKuroForceFeedbackEffect? gamepadShake)
		: base(sceneItem, cameraShake, gamepadShake)
	{
	}

	public void SetTargetActorWithPart(BaseActorComponent targetActor, CharacterPart? targetPart)
	{
		TargetActor = targetActor;
		if (targetPart != null)
		{
			CharacterActorComponent characterActorComponent = targetActor as CharacterActorComponent;
			TargetSkeletalMesh = ((characterActorComponent != null) ? ((ACharacter)characterActorComponent.Actor).Mesh : null);
			TargetSocketName = targetPart.PartSocketName;
		}
	}

	protected override void OnEnter()
	{
		base.OnEnter();
		if (TargetActor == null)
		{
			return;
		}
		IThrowMotion motionConfig = SceneItem.Config.ThrowCfg.MotionConfig;
		IThrowMotionTrackTarget val = (IThrowMotionTrackTarget)(object)((motionConfig is IThrowMotionTrackTarget) ? motionConfig : null);
		Speed = val.Velocity;
		if (!StringUtils.IsEmpty(val.VelocityCurve))
		{
			ResourceSystem.Instance.LoadAsync<UCurveFloat>(val.VelocityCurve, (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
			{
				SpeedCurve = result;
			}), 100, "js_undefined");
		}
		AngularSpeed = val.AngularVelocity;
		if (!StringUtils.IsEmpty(val.AngularVelocityCurve))
		{
			ResourceSystem.Instance.LoadAsync<UCurveFloat>(val.AngularVelocityCurve, (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
			{
				AngularSpeedCurve = result;
			}), 100, "js_undefined");
		}
		CurrentDirection = Vector.Create();
		if (val.VelocityOffset != null)
		{
			Rotator val2 = Rotator.Create(val.VelocityOffset.Y.GetValueOrDefault(), val.VelocityOffset.Z.GetValueOrDefault(), val.VelocityOffset.X.GetValueOrDefault());
			Rotator val3 = Rotator.Create((IRotator)(object)CameraController.Instance.MainModel.CameraRotator);
			MathUtils.Instance.ComposeRotator(val3, val2, (object)val3);
			val3.Vector(CurrentDirection);
		}
		else
		{
			CameraController.Instance.MainModel.CameraRotator.Vector(CurrentDirection);
		}
		CurrentDirection.Normalize(9.99999993922529E-09);
		if (NeedNotifyServer)
		{
			LevelGamePlayController.Instance.ManipulatableBeCastOrDrop2Server(((ObjectBase)((EntityComponent)SceneItem).Entity).Id, (EControlState)3);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		base.OnTick(delta);
		Timer += delta;
		float num = AngularSpeed.GetValueOrDefault();
		UCurveFloat? angularSpeedCurve = AngularSpeedCurve;
		if (angularSpeedCurve != null && ((UnrealObject)angularSpeedCurve).IsValid())
		{
			num *= AngularSpeedCurve.GetFloatValue(Timer);
		}
		float num2 = Speed.GetValueOrDefault();
		UCurveFloat? speedCurve = SpeedCurve;
		if (speedCurve != null && ((UnrealObject)speedCurve).IsValid())
		{
			num2 *= SpeedCurve.GetFloatValue(Timer);
		}
		CurrentDirection.Normalize(9.99999993922529E-09);
		Vector val = Vector.Create();
		if (TargetSocketName.HasValue)
		{
			FVectorDouble val2 = ((USceneComponent)TargetSkeletalMesh).D_GetSocketLocation(TargetSocketName.Value);
			val.DeepCopy(ref val2);
		}
		else
		{
			val.DeepCopy(TargetActor.ActorLocationProxy);
		}
		Vector val3 = Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocationProxy);
		Vector val4 = Vector.Create((IVector)(object)val);
		val4.SubtractionEqual(val3);
		val4.Normalize(9.99999993922529E-09);
		float num3 = (float)(Math.Acos(Vector.DotProduct(CurrentDirection, val4)) * 57.295780181884766);
		num3 = MathUtils.Instance.Clamp(num3, (0f - num) * delta, num * delta);
		Vector val5 = Vector.Create();
		Vector.CrossProduct(CurrentDirection, val4, val5);
		CurrentDirection.RotateAngleAxis((double)num3, val5, CurrentDirection);
		Vector val6 = Vector.Create((IVector)(object)val3);
		Vector val7 = Vector.Create((IVector)(object)CurrentDirection);
		val7.MultiplyEqual((double)(num2 * delta));
		val6.AdditionEqual(val7);
		SceneItem.ActorComp.SetActorLocation(val6.ToUeVector(false));
		if (SceneItem.ManipulateBaseConfig.随速度调整朝向 && !AfterHit)
		{
			FVectorDouble val2 = SceneItem.ActorComp.ActorLocation;
			FVectorDouble actorLocation = SceneItem.ActorComp.ActorLocation;
			FVectorDouble val8 = CurrentDirection.ToUeVector(false);
			FVectorDouble val9 = (ref actorLocation) + (ref val8);
			FRotator value = UKismetMathLibrary.D_FindLookAtRotation(ref val2, ref val9);
			SceneItem.ActorComp.SetActorRotation(value, "[ManipulableCastState.UpdateRotationAccordingToVelocity]", sweep: false);
		}
	}
}
