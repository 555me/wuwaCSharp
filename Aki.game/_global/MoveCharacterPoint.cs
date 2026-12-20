using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public class MoveCharacterPoint
{
	public required int Index;

	public required Vector Position;

	public Action? Callback;

	public Nullable MoveState;

	public ECharPositionState? PosState;

	public float? MoveSpeed;

	public float? TurnSpeed;

	public List<ActionInfo>? Actions;

	public bool? IsHide;
}
