using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public class PatrolPoint
{
	public bool IsMain;

	public Vector? Point;

	public int MoveState;

	public float MoveSpeed;

	public float? TurnSpeed;

	public Nullable CharPositionState;

	public bool IsIgnorePoint;

	public float StayTime;

	public bool IsHide;

	public float OffsetRadius;

	public Vector? OffsetNormal;

	public List<ActionInfo>? Actions;
}
