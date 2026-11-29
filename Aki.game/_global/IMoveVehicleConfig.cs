using System;

public class IMoveVehicleConfig
{
	public int SplineId;

	public bool? SimulateRotation;

	public bool? FixedPitch;

	public bool? NeedSync;

	public bool? DynamicGravity;

	public bool? StartFromNearest;

	public bool? ForceToFirstPoint;

	public bool? KeepForward;

	public Action<bool>? OnArriveStartPointHandle;

	public Action<bool>? OnMoveEndHandle;
}
