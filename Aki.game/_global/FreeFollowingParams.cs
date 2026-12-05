using System;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;

public class FreeFollowingParams
{
	public bool Enable;

	public bool FollowOnRight = true;

	public bool AutoChangeSide;

	public bool EnableLocalMovementHold = true;

	public double MovementIntentSmoothingTime = 0.5;

	public double LocalMovementEnterRate = 0.55;

	public double LocalMovementEnterConfirmTime = 0.35;

	public double RunReferenceDirectionSmoothingTime = 0.2;

	public double SprintReferenceDirectionSmoothingTime = 0.12;

	public double StopConfirmTime = 0.2;

	public double WalkBehindTargetPauseTime = 1.0;

	public double StartFollowingRadius;

	public double FollowRadius;

	public double WalkStartFollowingRadius;

	public double WalkFollowRadius;

	public double MaxForwardOffset;

	public double FullForwardOffsetSpeed = 600.0;

	public double SideAngleTolerance = 30.0;

	public double OffsetAngle;

	public bool EnableNavMeshPath;

	public string InvalidReason = "";

	public bool ClampedStartFollowingRadius;

	public bool ClampedWalkStartFollowingRadius;

	public bool DebugDraw;

	public FreeFollowingParams()
	{
	}

	public FreeFollowingParams(SFreeFollowingConfig data)
	{
		Enable = data.Enable;
		FollowOnRight = data.FollowOnRight;
		AutoChangeSide = data.AutoChangeSide;
		EnableLocalMovementHold = data.EnableLocalMovementHold;
		MovementIntentSmoothingTime = data.MovementIntentSmoothingTime;
		LocalMovementEnterRate = MathUtils.Instance.Clamp((double)data.LocalMovementEnterRate, 0.0, 0.7);
		LocalMovementEnterConfirmTime = data.LocalMovementEnterConfirmTime;
		RunReferenceDirectionSmoothingTime = data.RunReferenceDirectionSmoothingTime;
		SprintReferenceDirectionSmoothingTime = data.SprintReferenceDirectionSmoothingTime;
		StopConfirmTime = data.StopConfirmTime;
		WalkBehindTargetPauseTime = data.WalkBehindTargetPauseTime;
		StartFollowingRadius = data.StartFollowingRadius;
		FollowRadius = data.FollowRadius;
		MaxForwardOffset = Math.Max(0f, data.MaxForwardOffset);
		FullForwardOffsetSpeed = ((data.FullForwardOffsetSpeed <= 0f) ? 600f : data.FullForwardOffsetSpeed);
		SideAngleTolerance = MathUtils.Instance.Clamp(data.SideAngleTolerance, 0f, 89f);
		OffsetAngle = MathUtils.Instance.Clamp(data.OffsetAngle, -89f, 89f);
		EnableNavMeshPath = data.EnableNavMeshPath;
		DebugDraw = data.DebugDraw;
		if (!Enable)
		{
			return;
		}
		if (FollowRadius <= 0.0)
		{
			Enable = false;
			InvalidReason = "FollowRadius必须大于0";
			return;
		}
		if (StartFollowingRadius < FollowRadius)
		{
			StartFollowingRadius = FollowRadius;
			ClampedStartFollowingRadius = true;
		}
		WalkFollowRadius = ((data.WalkFollowRadius <= 0f) ? FollowRadius : ((double)data.WalkFollowRadius));
		WalkStartFollowingRadius = ((data.WalkStartFollowingRadius <= 0f) ? StartFollowingRadius : ((double)data.WalkStartFollowingRadius));
		if (WalkStartFollowingRadius < WalkFollowRadius)
		{
			WalkStartFollowingRadius = WalkFollowRadius;
			ClampedWalkStartFollowingRadius = true;
		}
	}
}
