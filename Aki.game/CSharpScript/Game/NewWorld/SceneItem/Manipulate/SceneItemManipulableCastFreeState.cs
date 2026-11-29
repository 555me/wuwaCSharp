using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableCastFreeState(SceneItemManipulatableComponent SceneItem, Nullable CameraShake, UKuroForceFeedbackEffect? GamepadShake) : SceneItemManipulableCastState(SceneItem, CameraShake, GamepadShake)
{
	private FVector Forward = new FVector();

	public void SetForward(FVector newValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Forward = newValue;
	}

	protected override void OnEnter()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		base.OnEnter();
		float num = 1f;
		float num2 = 0f;
		IThrowMotion motionConfig = SceneItem.Config.ThrowCfg.MotionConfig;
		if ((int)motionConfig.Type == 0)
		{
			IThrowMotion obj = ((motionConfig is IProjectileMotion) ? motionConfig : null);
			num = ((IProjectileMotion)obj).Velocity;
			num2 = ((IProjectileMotion)obj).AngularVelocity;
		}
		SceneItem.IsCanBeHeld = false;
		if (NeedResetPhysicsMode)
		{
			SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.DynamicWaitSleep;
		}
		if (NeedNotifyServer)
		{
			LevelGamePlayController.Instance.ManipulatableBeCastOrDrop2Server(((ObjectBase)((EntityComponent)SceneItem).Entity).Id, (EControlState)1);
		}
		Vector val = Vector.Create((IVector)(object)UKismetMathLibrary.RandomUnitVector());
		UPrimitiveComponent primitiveComponent = SceneItem.ActorComp.GetPrimitiveComponent();
		primitiveComponent.SetPhysicsLinearVelocity((ref Forward) * num, false, default(FName));
		FVectorDouble val2 = val.ToUeVector(false);
		FVectorDouble val3 = (ref val2) * (double)num2;
		primitiveComponent.SetPhysicsAngularVelocityInDegrees(FVectorDouble.op_Implicit(ref val3), false, default(FName));
		SceneItem.TargetActorComponent = null;
		SceneItem.TargetOutletComponent = null;
		if (EnterCallback != null)
		{
			EnterCallback();
		}
	}

	protected override void OnTick(float delta)
	{
		UpdateRotationAccordingToVelocity();
	}

	protected override void OnChangeMoveController(bool isAutonomous)
	{
		if (isAutonomous)
		{
			if (SceneItem != null)
			{
				SceneItemActorComponent actorComp = SceneItem.ActorComp;
				if (actorComp != null)
				{
					actorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.DynamicWaitSleep;
				}
			}
		}
		else
		{
			OnExit();
		}
	}

	public override bool IsNoLockCasting()
	{
		return true;
	}
}
