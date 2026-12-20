using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay;

public class MoveCharacterConfig
{
	public required OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>> Points;

	public MoveCharacterPoint[]? PointsArray;

	public required bool Navigation;

	public required bool ReturnFalseWhenNavigationFailed;

	public bool? StrictNavigation;

	public required bool IsFly;

	public required bool DebugMode;

	public required bool Loop;

	public bool? CircleMove;

	public Action<ELevelEventState>? Callback;

	public bool ContinueMoveOnEnd;

	public bool? UsePreviousIndex;

	public bool? UseNearestPoint;

	public float? TurnSpeed;

	public float? InitialTurnSpeed;

	public float? Distance;

	public bool? StartWithInversePath;

	public float? ReturnTimeoutFailed;

	public int? StartIndex;

	public bool? NavigateToStartPos;

	public bool? ResetAllPoints;

	public bool? EndDistanceAllPoints;

	public bool? NoAsyncPoint;

	public bool? EnablePlayerAccurateMoveToTarget;

	public Action? OnResetLocationCallback;

	public MoveCharacterConfig Clone()
	{
		return (MoveCharacterConfig)MemberwiseClone();
	}
}
