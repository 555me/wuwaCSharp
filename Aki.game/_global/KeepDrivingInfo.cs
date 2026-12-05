using System;

public abstract class KeepDrivingInfo
{
	public Func<bool>? CheckCondition;

	public Action? RunAction;

	public abstract bool UpdateDrivingInfo(float delta, VehicleMoveComponent moveComp);

	public abstract override string ToString();
}
