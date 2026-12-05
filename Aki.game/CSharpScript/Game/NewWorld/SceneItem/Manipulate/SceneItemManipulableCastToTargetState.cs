using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableCastToTargetState(SceneItemManipulatableComponent sceneItem, Nullable cameraShake, UKuroForceFeedbackEffect? gamepadShake) : SceneItemManipulableCastState(sceneItem, cameraShake, gamepadShake)
{
	private Entity? TargetInternal;

	private readonly Vector PrevLocation = Vector.Create();

	public void SetTarget(Entity newValue)
	{
		TargetInternal = newValue;
	}

	public override void SetEnterCallback(Action callback)
	{
		EnterCallback = callback;
	}

	protected override void OnEnter()
	{
		Entity? targetInternal = TargetInternal;
		if (targetInternal == null || !((ObjectBase)targetInternal).Valid)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)32, "被控物没有进入CastToTarget时,没有设置目标", default(ReadOnlySpan<(string, object)>));
			return;
		}
		base.OnEnter();
		SceneItem.IsCanBeHeld = false;
		BaseActorComponent component = TargetInternal.GetComponent<BaseActorComponent>();
		SceneItem.TargetActorComponent = component;
		SceneItem.TargetOutletComponent = null;
		if (NeedNotifyServer)
		{
			LevelGamePlayController.Instance.ManipulatableBeCastOrDrop2Server(((ObjectBase)((EntityComponent)SceneItem).Entity).Id, (EControlState)3);
		}
		StartCast();
		CalcDirection();
		if (EnterCallback != null)
		{
			EnterCallback();
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Timer += delta;
		float num = MathUtils.Instance.Clamp(Timer / CastDuration, 0f, 1f);
		if (SceneItem.CastCurve != null)
		{
			num = SceneItem.CastCurve.GetFloatValue(num);
		}
		Vector prevLocation = PrevLocation;
		FVectorDouble actorLocation = SceneItem.ActorComp.ActorLocation;
		prevLocation.DeepCopy(ref actorLocation);
		UpdateLocation(num);
		UpdateRotation();
		UpdateRotationAccordingToVelocity();
		CheckFinish();
	}

	protected override void OnExit()
	{
		base.OnExit();
		TargetInternal = null;
	}

	protected void UpdateRotation()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		IThrowMotion motionConfig = SceneItem.Config.ThrowCfg.MotionConfig;
		if ((int)motionConfig.Type == 0)
		{
			num = ((IProjectileMotion)((motionConfig is IProjectileMotion) ? motionConfig : null)).AngularVelocity;
		}
		float num2 = num * Timer;
		FRotator value = UKismetMathLibrary.RotatorFromAxisAndAngle(CastRotAxis.ToUeVectorOld(), num2);
		SceneItem.ActorComp.SetActorRotation(value, "[SceneItemManipulableCastToTargetState.UpdateLocation]", HitCallback != null);
	}

	protected override void UpdateRotationAccordingToVelocity()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (SceneItem.ManipulateBaseConfig.随速度调整朝向 && !AfterHit)
		{
			Vector val = Vector.Create();
			SceneItem.ActorComp.ActorLocationProxy.Subtraction(PrevLocation, val);
			val.Normalize(9.99999993922529E-09);
			FVectorDouble actorLocation = SceneItem.ActorComp.ActorLocation;
			FVectorDouble actorLocation2 = SceneItem.ActorComp.ActorLocation;
			FVectorDouble val2 = val.ToUeVector(false);
			FVectorDouble val3 = (ref actorLocation2) + (ref val2);
			FRotator value = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref val3);
			SceneItem.ActorComp.SetActorRotation(value, "[ManipulableCastState.UpdateRotationAccordingToVelocity]", sweep: false);
		}
	}

	private void CheckFinish()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (!(Timer >= CastDuration) || !(CastDuration > 0f))
		{
			return;
		}
		SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.DynamicWaitSleep;
		Vector val = Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocation);
		val.SubtractionEqual(PrevLocation);
		val.Normalize(9.99999993922529E-09);
		IThrowMotion motionConfig = SceneItem.Config.ThrowCfg.MotionConfig;
		if ((int)motionConfig.Type != 4)
		{
			IProjectileMotion val2 = (IProjectileMotion)(object)((motionConfig is IProjectileMotion) ? motionConfig : null);
			if (val2 != null)
			{
				val.MultiplyEqual((double)val2.Velocity);
			}
			else
			{
				ICircumnutation val3 = (ICircumnutation)(object)((motionConfig is ICircumnutation) ? motionConfig : null);
				if (val3 != null)
				{
					val.MultiplyEqual((double)val3.Velocity);
				}
				else
				{
					IThrowMotionTrackTarget val4 = (IThrowMotionTrackTarget)(object)((motionConfig is IThrowMotionTrackTarget) ? motionConfig : null);
					if (val4 != null)
					{
						val.MultiplyEqual((double)val4.Velocity);
					}
					else
					{
						IThrowMotionLevitate val5 = (IThrowMotionLevitate)(object)((motionConfig is IThrowMotionLevitate) ? motionConfig : null);
						if (val5 != null)
						{
							val.MultiplyEqual((double)val5.Velocity);
						}
					}
				}
			}
		}
		SceneItem.ActorComp.GetPrimitiveComponent().SetPhysicsLinearVelocity(val.ToUeVectorOld(), false, default(FName));
	}
}
