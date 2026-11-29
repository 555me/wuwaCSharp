using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class FreeFollowingDebug
{
	private readonly Vector Target = Vector.Create();

	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector CacheVector2 = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private EFreeFollowingState LastState;

	private EFreeFollowingSide LastSide = EFreeFollowingSide.Right;

	private double LastSummaryLogTime;

	private bool LastTargetFound = true;

	public void Reset(FreeFollowingRuntime runtime)
	{
		LastState = runtime.State;
		LastSide = runtime.CurrentSide;
		LastSummaryLogTime = 0.0;
		LastTargetFound = true;
	}

	public void RecordTargetResult(bool found, FreeFollowingRuntime runtime)
	{
		if (!found)
		{
			_ = LastTargetFound;
		}
		LastTargetFound = found;
	}

	public void LogWalkTemporaryPause(FreeFollowingRuntime runtime)
	{
	}

	public void DrawCandidate(Vector candidate, bool valid)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		DrawSphere(candidate, valid ? ColorUtils.LinearWhite : ColorUtils.LinearRed);
	}

	public void Draw(FreeFollowingRuntime runtime, CharacterActorComponent leader, CharacterActorComponent follower, ECharMoveState? leaderMoveState, ECharMoveState followerMoveState, double followerSpeed, FreeFollowingParams parameters, Vector? selectedTarget = null)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		EFreeFollowingState state = runtime.State;
		EFreeFollowingSide currentSide = runtime.CurrentSide;
		double followerRadius = runtime.FollowerRadius;
		if (!(followerRadius <= runtime.ActiveFollowRadius))
		{
			_ = runtime.ActiveStartFollowingRadius;
		}
		if (state != LastState)
		{
			LastState = state;
		}
		if (currentSide != LastSide)
		{
			LastSide = currentSide;
		}
		double now = Time.Instance.Now;
		if (now - LastSummaryLogTime >= 2000.0)
		{
			if (!double.IsNaN(runtime.TargetDistance))
			{
				runtime.TargetDistance.ToString("F1");
			}
			if (!runtime.HoldForLocalMovement)
			{
				_ = runtime.LocalMovementActive;
			}
			LastSummaryLogTime = now;
		}
		if (selectedTarget != null)
		{
			Target.DeepCopy(selectedTarget);
		}
		else
		{
			runtime.CalculateTarget(Target, leader, follower, 0.0, parameters);
		}
		DrawSphere(Target, runtime.IsWalkTemporaryPauseActive() ? ColorUtils.LinearRed : ((runtime.IsDistanceFollowingActive && runtime.StopConfirmTime > 0.0) ? ColorUtils.LinearYellow : ColorUtils.LinearGreen));
		if (runtime.IsWalkTemporaryPauseActive())
		{
			DrawLine(follower.ActorLocationProxy, Target, ColorUtils.LinearRed);
		}
		runtime.CopyPredictionCenter(CacheVector);
		DrawSphere(CacheVector, ColorUtils.LinearCyan);
		UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)GlobalData.World, CacheVector.ToUeVector(false), (float)runtime.ActiveFollowRadius, 30, (Nullable)ColorUtils.LinearCyan, 0f, 2f, (Nullable)leader.ActorForwardProxy.ToUeVector(false), (Nullable)leader.ActorRightProxy.ToUeVector(false), true);
		DrawLine(leader.ActorLocationProxy, CacheVector, ColorUtils.LinearCyan);
		double num = Math.Max(100.0, runtime.ActiveFollowRadius);
		leader.ActorForwardProxy.Multiply(num, CacheVector2);
		CacheVector2.AdditionEqual(leader.ActorLocationProxy);
		DrawArrow(leader.ActorLocationProxy, CacheVector2, ColorUtils.LinearRed);
		runtime.ReferenceForward.Multiply(num, TempVector2);
		TempVector2.AdditionEqual(leader.ActorLocationProxy);
		DrawArrow(leader.ActorLocationProxy, TempVector2, ColorUtils.LinearBlue);
		if (runtime.UseWalkFollowingRules)
		{
			Target.Subtraction(leader.ActorLocationProxy, CacheVector2);
		}
		else
		{
			Target.Subtraction(CacheVector, CacheVector2);
		}
		Vector.VectorPlaneProject(CacheVector2, leader.ActorGravityDirectProxy, TempVector);
		if (TempVector.Normalize(9.99999993922529E-09))
		{
			double minDistance = (runtime.UseWalkFollowingRules ? runtime.ActiveFollowRadius : 0.0);
			double maxDistance = (runtime.UseWalkFollowingRules ? runtime.ActiveStartFollowingRadius : runtime.ActiveFollowRadius);
			DrawSectorLine(leader, TempVector, minDistance, maxDistance, ColorUtils.LinearGreen);
			TempVector.RotateAngleAxis(0.0 - parameters.SideAngleTolerance, leader.ActorUpProxy, TempVector2);
			DrawSectorLine(leader, TempVector2, minDistance, maxDistance, ColorUtils.LinearWhite);
			TempVector.RotateAngleAxis(parameters.SideAngleTolerance, leader.ActorUpProxy, TempVector2);
			DrawSectorLine(leader, TempVector2, minDistance, maxDistance, ColorUtils.LinearWhite);
		}
		DrawCircle(leader, runtime.ActiveFollowRadius, ColorUtils.LinearGreen);
		DrawCircle(leader, runtime.ActiveStartFollowingRadius, ColorUtils.LinearYellow);
	}

	private void DrawSectorLine(CharacterActorComponent leader, Vector direction, double minDistance, double maxDistance, FLinearColor color)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		direction.Multiply(minDistance, CacheVector);
		CacheVector.AdditionEqual(leader.ActorLocationProxy);
		direction.Multiply(maxDistance, CacheVector2);
		CacheVector2.AdditionEqual(leader.ActorLocationProxy);
		DrawLine(CacheVector, CacheVector2, color);
	}

	private static void DrawSphere(Vector point, FLinearColor color)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, point.ToUeVector(false), 20f, 10, (Nullable)color, 0f, 0f);
	}

	private static void DrawLine(Vector from, Vector to, FLinearColor color)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, from.ToUeVector(false), to.ToUeVector(false), color, 0f, 0f);
	}

	private static void DrawArrow(Vector from, Vector to, FLinearColor color)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, from.ToUeVector(false), to.ToUeVector(false), 30f, color, 0f, 2f);
	}

	private static void DrawCircle(CharacterActorComponent leader, double radius, FLinearColor color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)GlobalData.World, leader.ActorLocationProxy.ToUeVector(false), (float)radius, 30, (Nullable)color, 0f, 2f, (Nullable)leader.ActorForwardProxy.ToUeVector(false), (Nullable)leader.ActorRightProxy.ToUeVector(false), true);
	}
}
