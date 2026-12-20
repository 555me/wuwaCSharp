using System;
using CSharpScript.Game.Camera;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class MotorcyclePlatformRotationDriver : IClear
{
	private static readonly string LOG_CONTEXT = "MotorcyclePlatformRotationDriver";

	private const float PLATFORM_YAW_ALIGNED_EPSILON = 0.01f;

	private bool IsActive;

	private BaseActorComponent? PlatformActorComp;

	private BaseActorComponent? MotorActorComp;

	private float InitialMotorYawOffset;

	private double MotorLocalX;

	private double MotorLocalY;

	private float InitialMotorPitch;

	private float InitialMotorRoll;

	private float PlatformYawInterpSpeed;

	private readonly Vector TmpVector = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	public bool Begin(MotorcycleExploreComponent exploreComp, GrapplingHookPointComponent hook)
	{
		End();
		BaseActorComponent component = ((EntityComponent)hook).Entity.GetComponent<BaseActorComponent>();
		BaseActorComponent actorComponent = exploreComp.ActorComponent;
		if (component == null || actorComponent == null)
		{
			Log.Instance.Warn((ELogModule)246, (ELogAuthor)101, LOG_CONTEXT, new ReadOnlySpan<(string, object)>(("reason", (object)"初始化所需的关键引用缺失")));
			return false;
		}
		PlatformActorComp = component;
		MotorActorComp = actorComponent;
		PlatformYawInterpSpeed = hook.GetMotorEjectHookInterpSpeed();
		CaptureMotorAnchor();
		IsActive = true;
		Log.Instance.Info((ELogModule)246, (ELogAuthor)101, "[摩托弹射钩锁启动跟随相机]", new ReadOnlySpan<(string, object)>(("InterpSpeed", (object)PlatformYawInterpSpeed)));
		return true;
	}

	private void CaptureMotorAnchor()
	{
		if (PlatformActorComp != null && MotorActorComp != null)
		{
			Rotator actorRotationProxy = PlatformActorComp.ActorRotationProxy;
			Vector actorLocationProxy = PlatformActorComp.ActorLocationProxy;
			Rotator actorRotationProxy2 = MotorActorComp.ActorRotationProxy;
			Vector actorLocationProxy2 = MotorActorComp.ActorLocationProxy;
			InitialMotorYawOffset = Rotator.NormalizeAxis(actorRotationProxy2.Yaw - actorRotationProxy.Yaw);
			double num = actorLocationProxy2.X - actorLocationProxy.X;
			double num2 = actorLocationProxy2.Y - actorLocationProxy.Y;
			float num3 = actorRotationProxy.Yaw * ((float)Math.PI / 180f);
			double num4 = Math.Cos(num3);
			double num5 = Math.Sin(num3);
			MotorLocalX = num * num4 + num2 * num5;
			MotorLocalY = (0.0 - num) * num5 + num2 * num4;
			InitialMotorPitch = actorRotationProxy2.Pitch;
			InitialMotorRoll = actorRotationProxy2.Roll;
		}
	}

	public void Tick(float deltaMs)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (IsActive && PlatformActorComp != null && MotorActorComp != null)
		{
			CameraController.Instance.GetCameraRotation(TmpRotator);
			float yaw = TmpRotator.Yaw;
			float yaw2 = PlatformActorComp.ActorRotationProxy.Yaw;
			float targetYaw = Rotator.NormalizeAxis(yaw - InitialMotorYawOffset);
			float num = RInterpYawTo(yaw2, targetYaw, deltaMs);
			Rotator actorRotationProxy = PlatformActorComp.ActorRotationProxy;
			TmpRotator.Pitch = actorRotationProxy.Pitch;
			TmpRotator.Yaw = num;
			TmpRotator.Roll = actorRotationProxy.Roll;
			PlatformActorComp.SetActorRotation(TmpRotator.ToUeRotator(), LOG_CONTEXT, sweep: false);
			SyncMotorToPlatform(num);
		}
	}

	private float RInterpYawTo(float currentYaw, float targetYaw, float deltaMs)
	{
		float num = Rotator.NormalizeAxis(targetYaw - currentYaw);
		if (Math.Abs(num) < 0.01f)
		{
			return targetYaw;
		}
		float num2 = deltaMs / (float)TimeUtil.Instance.InverseMillisecond;
		double num3 = 1.0 - Math.Exp((0f - PlatformYawInterpSpeed) * num2);
		return Rotator.NormalizeAxis((float)((double)currentYaw + (double)num * num3));
	}

	private void SyncMotorToPlatform(float platformYaw)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformActorComp != null && MotorActorComp != null)
		{
			Vector actorLocationProxy = PlatformActorComp.ActorLocationProxy;
			Vector actorLocationProxy2 = MotorActorComp.ActorLocationProxy;
			float yaw = Rotator.NormalizeAxis(platformYaw + InitialMotorYawOffset);
			float num = platformYaw * ((float)Math.PI / 180f);
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			double num4 = actorLocationProxy.X + MotorLocalX * num2 - MotorLocalY * num3;
			double num5 = actorLocationProxy.Y + MotorLocalX * num3 + MotorLocalY * num2;
			TmpVector.Set(num4, num5, actorLocationProxy2.Z);
			TmpRotator.Pitch = InitialMotorPitch;
			TmpRotator.Yaw = yaw;
			TmpRotator.Roll = InitialMotorRoll;
			MotorActorComp.SetActorLocationAndRotation(TmpVector.ToUeVector(false), TmpRotator.ToUeRotator(), LOG_CONTEXT);
		}
	}

	public void End()
	{
		IsActive = false;
		PlatformActorComp = null;
		MotorActorComp = null;
	}

	public bool ClearObject()
	{
		End();
		return true;
	}
}
