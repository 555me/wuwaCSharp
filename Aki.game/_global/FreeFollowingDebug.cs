using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

[StaticVariableRuleIgnore]
public class FreeFollowingDebug
{
	public static int DebugTargetFilterId = -1;

	public static readonly FLinearColor LinearMagenta = new FLinearColor(1f, 0f, 1f, 1f);

	public static readonly FLinearColor LinearOrange = new FLinearColor(1f, 0.45f, 0f, 1f);

	private readonly Vector Target = Vector.Create();

	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector CacheVector2 = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private EFreeFollowingState LastState;

	private EFreeFollowingSide LastSide = EFreeFollowingSide.Right;

	private double LastSummaryLogTime;

	private bool LastTargetFound = true;

	public static bool ShouldDebug(CharacterActorComponent? follower, bool daDebugDraw)
	{
		if (follower == null)
		{
			return false;
		}
		if (DebugTargetFilterId == 0)
		{
			return true;
		}
		if (DebugTargetFilterId > 0)
		{
			int id = ((ObjectBase)((EntityComponent)follower).Entity).Id;
			int num = follower.CreatureData?.GetPbDataId() ?? 0;
			if (id != DebugTargetFilterId)
			{
				return num == DebugTargetFilterId;
			}
			return true;
		}
		return daDebugDraw;
	}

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
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		EFreeFollowingState state = runtime.State;
		EFreeFollowingSide currentSide = runtime.CurrentSide;
		double followerRadius = runtime.FollowerRadius;
		string distanceZone;
		if (followerRadius <= runtime.ActiveFollowRadius)
		{
			distanceZone = "Inner";
		}
		else
		{
			distanceZone = ((followerRadius <= runtime.ActiveStartFollowingRadius) ? "Hysteresis" : "Outer");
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
		runtime.CopyPredictionCenter(CacheVector);
		DrawSphere(CacheVector, ColorUtils.LinearCyan, 14f);
		UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)GlobalData.World, CacheVector.ToUeVector(false), (float)runtime.ActiveFollowRadius, 30, (Nullable)ColorUtils.LinearCyan, 0f, 2f, (Nullable)leader.ActorForwardProxy.ToUeVector(false), (Nullable)leader.ActorRightProxy.ToUeVector(false), true);
		DrawLine(leader.ActorLocationProxy, CacheVector, ColorUtils.LinearCyan);
		DrawBothSideCandidateSlots(runtime, leader, follower, parameters);
		if (selectedTarget != null)
		{
			Target.DeepCopy(selectedTarget);
			DrawSphere(Target, runtime.IsWalkTemporaryPauseActive() ? ColorUtils.LinearRed : ((runtime.IsDistanceFollowingActive && runtime.StopConfirmTime > 0.0) ? ColorUtils.LinearYellow : ColorUtils.LinearGreen));
			if (runtime.IsWalkTemporaryPauseActive())
			{
				DrawLine(follower.ActorLocationProxy, Target, ColorUtils.LinearRed);
			}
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
		}
		double num = Math.Max(100.0, runtime.ActiveFollowRadius);
		leader.ActorForwardProxy.Multiply(num, CacheVector2);
		CacheVector2.AdditionEqual(leader.ActorLocationProxy);
		DrawArrow(leader.ActorLocationProxy, CacheVector2, ColorUtils.LinearRed);
		runtime.ReferenceForward.Multiply(num, TempVector2);
		TempVector2.AdditionEqual(leader.ActorLocationProxy);
		DrawArrow(leader.ActorLocationProxy, TempVector2, ColorUtils.LinearBlue);
		DrawCircle(leader, runtime.ActiveFollowRadius, ColorUtils.LinearGreen);
		DrawCircle(leader, runtime.ActiveStartFollowingRadius, ColorUtils.LinearYellow);
		DrawFollowerOverheadStatus(runtime, follower, distanceZone, followerMoveState, followerSpeed);
	}

	private void DrawBothSideCandidateSlots(FreeFollowingRuntime runtime, CharacterActorComponent leader, CharacterActorComponent follower, FreeFollowingParams parameters)
	{
		EFreeFollowingSide currentSide = runtime.CurrentSide;
		DrawSideCandidateSlots(EFreeFollowingSide.Left, currentSide, "L", runtime, leader, follower, parameters);
		DrawSideCandidateSlots(EFreeFollowingSide.Right, currentSide, "R", runtime, leader, follower, parameters);
		runtime.CurrentSide = currentSide;
	}

	private void DrawSideCandidateSlots(EFreeFollowingSide side, EFreeFollowingSide activeSide, string prefix, FreeFollowingRuntime runtime, CharacterActorComponent leader, CharacterActorComponent follower, FreeFollowingParams parameters)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		runtime.CurrentSide = side;
		bool flag = side == activeSide;
		string value = (flag ? "主" : "备");
		for (int i = 0; i < FreeFollowingUtilsDefine.FreeFollowingCandidateAngles.Length; i++)
		{
			double num = FreeFollowingUtilsDefine.FreeFollowingCandidateAngles[i];
			runtime.CalculateTarget(TempVector, leader, follower, num, parameters);
			double candidateSideScore = runtime.GetCandidateSideScore(TempVector, leader);
			bool flag2 = candidateSideScore <= 1.0;
			bool flag3 = !flag2 && AiModelController.Instance.IsFollowingPositionOccupied(follower, TempVector.ToUeVector(false));
			FLinearColor color;
			if (flag2)
			{
				color = LinearMagenta;
			}
			else if (flag3)
			{
				color = LinearOrange;
			}
			else
			{
				color = (flag ? ColorUtils.LinearYellow : ColorUtils.LinearCyan);
			}
			string value2;
			if (flag2)
			{
				value2 = $" CrossMid({candidateSideScore:F0})";
			}
			else
			{
				value2 = (flag3 ? " Occupied(被占)" : "");
			}
			DrawSphere(TempVector, color, 10f);
			DrawText(TempVector, $"{prefix}#{i + 1}({value})[{num:+0;-0;0}°]{value2}", color);
		}
	}

	private void DrawFollowerOverheadStatus(FreeFollowingRuntime runtime, CharacterActorComponent follower, string distanceZone, ECharMoveState followerMoveState, double followerSpeed)
	{
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		int id = ((ObjectBase)((EntityComponent)follower).Entity).Id;
		int value = follower.CreatureData?.GetPbDataId() ?? 0;
		string value2 = ((runtime.CurrentSide == EFreeFollowingSide.Right) ? "Right" : "Left");
		string text = $"[E:{id} Pb:{value}] State={FreeFollowingUtilsDefine.FreeFollowingStateNames[(int)runtime.State]} Side={value2}({runtime.FollowerSideRate:F2})\nDist={runtime.FollowerRadius:F0} (Inner={runtime.ActiveFollowRadius:F0} Outer={runtime.ActiveStartFollowingRadius:F0}) Zone={distanceZone}\nActive={runtime.IsDistanceFollowingActive} Gate={runtime.OuterRingGateArmed} WalkRule={runtime.UseWalkFollowingRules} Move={followerMoveState} Spd={followerSpeed:F0}";
		CacheVector.DeepCopy(follower.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(follower, CacheVector, follower.ScaledHalfHeight + 60f);
		DrawText(CacheVector, text, ColorUtils.LinearWhiteOpaque);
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

	private static void DrawSphere(Vector point, FLinearColor color, float radius = 20f)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, point.ToUeVector(false), radius, 10, (Nullable)color, 0f, 0f);
	}

	private static void DrawText(Vector point, string text, FLinearColor color)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, point.ToUeVector(false), text, (AActor)null, (Nullable)color, 0f);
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

	static FreeFollowingDebug()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
	}
}
