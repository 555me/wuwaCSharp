using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public class MagneticDragModeStrategy : BaseDragModeStrategy
{
	private readonly List<SampleBufferEntry> SampleBuffer = new List<SampleBufferEntry>();

	private FVector2D BisectionTempScreenPos = new FVector2D();

	private FVector2D BisectionWidthScreenPosA = new FVector2D();

	private FVector2D BisectionWidthScreenPosB = new FVector2D();

	private float MagneticVelocity;

	private FVector2D CachedMouseScreenPos = new FVector2D();

	private bool HasInitialScreenPos;

	private TimerHandle? MagneticTimerHandle;

	private bool MagneticFallbackLogged;

	private float LastMagneticTargetDistance;

	private bool MagneticIsSuspended;

	private int ScreenDegenerateFrames;

	private FVector2D LastActorScreenPos = new FVector2D();

	private readonly Vector TickMousePosVector = Vector.Create();

	public override EKuroSplineConstrainedDragMode Mode { get; }

	private void OnMagneticTick(float deltaMs)
	{
		IKuroSplineConstrainedDrag host = Host;
		if (host == null)
		{
			return;
		}
		USplineComponent? constraintSpline = host.GetConstraintSpline();
		if (constraintSpline != null && ((UnrealObject)constraintSpline).IsValid())
		{
			AActor? actor = host.GetActor();
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				if (HasInitialScreenPos)
				{
					TickMousePosVector.X = CachedMouseScreenPos.X;
					TickMousePosVector.Y = CachedMouseScreenPos.Y;
					TickMousePosVector.Z = 0.0;
					TickMagneticDrag(TickMousePosVector, deltaMs / 1000f);
				}
				return;
			}
		}
		EndDrag();
	}

	public override void OnActivate(IKuroSplineConstrainedDrag host)
	{
		base.OnActivate(host);
		USplineComponent constraintSpline = host.GetConstraintSpline();
		if (constraintSpline != null && ((UnrealObject)constraintSpline).IsValid())
		{
			int requiredSize = ResolveCoarseSampleCount(constraintSpline.GetSplineLength());
			EnsureSampleBufferCapacity(requiredSize);
		}
	}

	public override void OnDeactivate()
	{
		base.OnDeactivate();
		StopTimerIfRunning();
		MagneticVelocity = 0f;
		MagneticIsSuspended = false;
		MagneticFallbackLogged = false;
		ScreenDegenerateFrames = 0;
		HasInitialScreenPos = false;
	}

	public override void BeginDrag()
	{
		base.BeginDrag();
		if (Host != null)
		{
			MagneticVelocity = 0f;
			MagneticFallbackLogged = false;
			LastMagneticTargetDistance = Host.GetCurrentDistanceAlongSpline();
			MagneticIsSuspended = false;
			ScreenDegenerateFrames = 0;
			HasInitialScreenPos = false;
			CachedMouseScreenPos.Set(0f, 0f);
			LastActorScreenPos.Set(0f, 0f);
			USplineComponent constraintSpline = Host.GetConstraintSpline();
			if (constraintSpline != null && ((UnrealObject)constraintSpline).IsValid())
			{
				int requiredSize = ResolveCoarseSampleCount(constraintSpline.GetSplineLength());
				EnsureSampleBufferCapacity(requiredSize);
			}
			EnsureTimerStarted();
		}
	}

	public override void SetCurrentScreenPosition(Vector screenPosition)
	{
		CachedMouseScreenPos.Set((float)screenPosition.X, (float)screenPosition.Y);
		HasInitialScreenPos = true;
		WakeIfSuspended();
	}

	public override void ApplyScreenDelta(Vector screenDelta)
	{
		CachedMouseScreenPos.Set(CachedMouseScreenPos.X + (float)screenDelta.X, CachedMouseScreenPos.Y + (float)screenDelta.Y);
		HasInitialScreenPos = true;
		WakeIfSuspended();
	}

	public override void EndDrag()
	{
		base.EndDrag();
		StopTimerIfRunning();
		MagneticVelocity = 0f;
		MagneticFallbackLogged = false;
		LastMagneticTargetDistance = 0f;
		MagneticIsSuspended = false;
		ScreenDegenerateFrames = 0;
		HasInitialScreenPos = false;
	}

	private void StopTimerIfRunning()
	{
		if (MagneticTimerHandle != null)
		{
			MagneticTimerHandle.Remove();
			MagneticTimerHandle = null;
		}
	}

	private void EnsureTimerStarted()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (MagneticTimerHandle == null)
		{
			MagneticTimerHandle = TimerSystem.Instance.Forever((TTimerAction)OnMagneticTick, 20f, 1f, (Stat)null, "MagneticDrag", true);
		}
	}

	private void WakeIfSuspended()
	{
		if (MagneticIsSuspended)
		{
			MagneticIsSuspended = false;
			EnsureTimerStarted();
		}
	}

	public static IStepSpringResult StepSpringSimulation(float current, float target, float velocity, float stiffness, float damping, float dtSeconds, float maxStepSeconds, float convergeSpeedThreshold, float convergePosThreshold)
	{
		float num = Math.Min(dtSeconds, maxStepSeconds);
		float num2 = (0f - stiffness) * (current - target) - damping * velocity;
		float num3 = velocity + num2 * num;
		float num4 = current + num3 * num;
		bool flag = Math.Abs(num3) < convergeSpeedThreshold && Math.Abs(target - num4) < convergePosThreshold;
		return new StepSpringResult
		{
			NewPosition = (flag ? target : num4),
			NewVelocity = (flag ? 0f : num3),
			Converged = flag
		};
	}

	private static int ResolveCoarseSampleCount(float splineLength)
	{
		int val = SplineConstrainedCommonDefineConstants.magneticCoarseSampleCountByQuality[GameSettingsDeviceRender.Instance.GameQualitySettingLevel];
		if (splineLength > 0f)
		{
			int val2 = (int)Math.Floor((double)splineLength / 0.5) + 1;
			val = Math.Min(val, val2);
		}
		val = Math.Min(val, 128);
		return Math.Max(val, 2);
	}

	private float TickMagneticDrag(Vector currentMouseScreenPosition, float deltaTime)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		IKuroSplineConstrainedDrag host = Host;
		if (host == null)
		{
			return 0f;
		}
		CachedMouseScreenPos.Set((float)currentMouseScreenPosition.X, (float)currentMouseScreenPosition.Y);
		float num = FindClosestSplineDistanceToScreenPos(CachedMouseScreenPos);
		if (num < 0f)
		{
			LogFallbackOnce("all-projection-failed");
			DebugDrawMagnetic();
			return host.GetCurrentDistanceAlongSpline();
		}
		LastMagneticTargetDistance = num;
		float? magneticStiffness = host.GetMagneticStiffness();
		float? magneticDamping = host.GetMagneticDamping();
		float stiffness = ((magneticStiffness.HasValue && magneticStiffness > 0f) ? magneticStiffness.Value : 50f);
		float damping = ((magneticDamping.HasValue && magneticDamping > 0f) ? magneticDamping.Value : 10f);
		IStepSpringResult stepSpringResult = StepSpringSimulation(host.GetCurrentDistanceAlongSpline(), num, MagneticVelocity, stiffness, damping, deltaTime, 1f / 30f, 0.01f, 0.5f);
		MagneticVelocity = stepSpringResult.NewVelocity;
		float result = host.SetDistanceAlongSpline(stepSpringResult.NewPosition);
		TsCharacterController characterController = Global.CharacterController;
		AActor actor = host.GetActor();
		if (characterController != null && ((UnrealObject)characterController).IsValid() && actor != null && ((UnrealObject)actor).IsValid())
		{
			FVectorDouble val = actor.D_K2_GetActorLocation();
			FVector2D lastActorScreenPos = LastActorScreenPos;
			if (UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref lastActorScreenPos, false))
			{
				float x = LastActorScreenPos.X;
				float y = LastActorScreenPos.Y;
				FVector2D val2 = lastActorScreenPos;
				float num2 = val2.X - x;
				float num3 = val2.Y - y;
				float num4 = num2 * num2 + num3 * num3;
				LastActorScreenPos.Set(val2.X, val2.Y);
				if (num4 < 1f)
				{
					ScreenDegenerateFrames++;
				}
				else
				{
					ScreenDegenerateFrames = 0;
				}
			}
		}
		if (stepSpringResult.Converged || ScreenDegenerateFrames >= 5)
		{
			SuspendMagneticTick();
		}
		DebugDrawMagnetic();
		return result;
	}

	private void EnsureSampleBufferCapacity(int requiredSize)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (requiredSize > 128)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("requiredSize", requiredSize);
			buffer[1] = ("Host", Host);
			instance.Error((ELogModule)107, (ELogAuthor)73, "EnsureSampleBufferCapacity 过大", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			while (SampleBuffer.Count < requiredSize)
			{
				SampleBuffer.Add(new SampleBufferEntry
				{
					Distance = 0f,
					ScreenPos = new FVector2D(),
					Valid = false
				});
			}
		}
	}

	private float FindClosestSplineDistanceToScreenPos(FVector2D mouseScreenPos)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		IKuroSplineConstrainedDrag host = Host;
		if (host == null)
		{
			return -1f;
		}
		USplineComponent constraintSpline = host.GetConstraintSpline();
		if (constraintSpline == null || !((UnrealObject)constraintSpline).IsValid())
		{
			return -1f;
		}
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null || !((UnrealObject)characterController).IsValid())
		{
			return -1f;
		}
		float splineLength = constraintSpline.GetSplineLength();
		if (splineLength <= 0f)
		{
			return -1f;
		}
		int num = ResolveCoarseSampleCount(splineLength);
		EnsureSampleBufferCapacity(num);
		int num2 = -1;
		double num3 = double.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			SampleBufferEntry sampleBufferEntry = SampleBuffer[i];
			sampleBufferEntry.Distance = (float)i / (float)(num - 1) * splineLength;
			FVectorDouble val = constraintSpline.D_GetLocationAtDistanceAlongSpline(sampleBufferEntry.Distance, (ESplineCoordinateSpace)1);
			FVector2D screenPos = sampleBufferEntry.ScreenPos;
			if (sampleBufferEntry.Valid = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref screenPos, false))
			{
				sampleBufferEntry.ScreenPos = screenPos;
				double num4 = Math.Pow(sampleBufferEntry.ScreenPos.X - mouseScreenPos.X, 2.0) + Math.Pow(sampleBufferEntry.ScreenPos.Y - mouseScreenPos.Y, 2.0);
				if (num4 < num3)
				{
					num3 = num4;
					num2 = i;
				}
			}
		}
		if (num2 < 0)
		{
			return -1f;
		}
		float loIn = ((num2 > 0) ? SampleBuffer[num2 - 1].Distance : 0f);
		float hiIn = ((num2 < num - 1) ? SampleBuffer[num2 + 1].Distance : splineLength);
		return RefineByBisection(constraintSpline, (APlayerController)(object)characterController, mouseScreenPos, loIn, hiIn);
	}

	private float RefineByBisection(USplineComponent spline, APlayerController playerController, FVector2D mouseScreenPos, float loIn, float hiIn)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int num = 8;
		double num2 = 1.0;
		float num3 = loIn;
		float num4 = hiIn;
		for (int i = 0; i < num; i++)
		{
			float num5 = (num3 + num4) * 0.5f;
			float distance = (num3 + num5) * 0.5f;
			float distance2 = (num5 + num4) * 0.5f;
			double num6 = ScreenDistSqAtDistance(spline, playerController, mouseScreenPos, distance);
			double num7 = ScreenDistSqAtDistance(spline, playerController, mouseScreenPos, distance2);
			if (num6 < 0.0 && num7 < 0.0)
			{
				break;
			}
			if (num6 < 0.0)
			{
				num3 = num5;
				continue;
			}
			if (num7 < 0.0)
			{
				num4 = num5;
				continue;
			}
			if (num6 < num7)
			{
				num4 = num5;
			}
			else
			{
				num3 = num5;
			}
			double num8 = ScreenWidthSqOnSpline(spline, playerController, num3, num4);
			if (num8 >= 0.0 && num8 < num2)
			{
				break;
			}
		}
		return (num3 + num4) * 0.5f;
	}

	private double ScreenDistSqAtDistance(USplineComponent spline, APlayerController playerController, FVector2D mouseScreenPos, float distance)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline(distance, (ESplineCoordinateSpace)1);
		FVector2D bisectionTempScreenPos = BisectionTempScreenPos;
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val, ref bisectionTempScreenPos, false))
		{
			return -1.0;
		}
		BisectionTempScreenPos = bisectionTempScreenPos;
		return FVector2D.DistSquared(ref BisectionTempScreenPos, ref mouseScreenPos);
	}

	private double ScreenWidthSqOnSpline(USplineComponent spline, APlayerController playerController, float lo, float hi)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline(lo, (ESplineCoordinateSpace)1);
		FVectorDouble val2 = spline.D_GetLocationAtDistanceAlongSpline(hi, (ESplineCoordinateSpace)1);
		FVector2D bisectionWidthScreenPosA = BisectionWidthScreenPosA;
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val, ref bisectionWidthScreenPosA, false))
		{
			return -1.0;
		}
		BisectionWidthScreenPosA = bisectionWidthScreenPosA;
		FVector2D bisectionWidthScreenPosB = BisectionWidthScreenPosB;
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val2, ref bisectionWidthScreenPosB, false))
		{
			return -1.0;
		}
		BisectionWidthScreenPosB = bisectionWidthScreenPosB;
		return FVector2D.DistSquared(ref BisectionWidthScreenPosA, ref BisectionWidthScreenPosB);
	}

	private void LogFallbackOnce(string reason)
	{
		if (!MagneticFallbackLogged)
		{
			MagneticFallbackLogged = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("actorKey", Host?.GetActor());
			instance.Info((ELogModule)107, (ELogAuthor)73, "[MagneticDrag] degenerate frame — algorithm returned current distance (no update)", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void SuspendMagneticTick()
	{
		StopTimerIfRunning();
		MagneticIsSuspended = true;
		MagneticVelocity = 0f;
		ScreenDegenerateFrames = 0;
	}

	private void DebugDrawMagnetic()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (SundryModel.Instance.GetModuleDebugLevel("SplineConstrainedDrag") <= 0)
		{
			return;
		}
		IKuroSplineConstrainedDrag host = Host;
		if (host != null)
		{
			USplineComponent constraintSpline = host.GetConstraintSpline();
			AActor actor = host.GetActor();
			if (constraintSpline != null && ((UnrealObject)constraintSpline).IsValid() && actor != null && ((UnrealObject)actor).IsValid())
			{
				FVectorDouble val = actor.D_K2_GetActorLocation();
				FVectorDouble val2 = constraintSpline.D_GetLocationAtDistanceAlongSpline(LastMagneticTargetDistance, (ESplineCoordinateSpace)1);
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val2, 20f, 16, (Nullable)ColorUtils.LinearCyan, 0f, 0f);
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val, val2, ColorUtils.LinearCyan, 0f, 0f);
			}
		}
	}

	public MagneticDragModeStrategy()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
	}
}
