using UnrealEngine;

public class VehicleEnterRouteContext
{
	public UWorld? World;

	public double NpcLateral;

	public float ObstacleHalfLength;

	public float ObstacleHalfWidth;

	public float WaypointHalfLength;

	public double WaypointHalfWidth;

	public VehicleRideLocation? SameSideRide;

	public VehicleRideLocation? OppositeRide;
}
