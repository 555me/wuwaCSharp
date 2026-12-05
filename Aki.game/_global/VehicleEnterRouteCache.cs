using System.Collections.Generic;

public class VehicleEnterRouteCache
{
	public int VehicleEntityId;

	public CommonNpcPerformComponent.EEnterVehicleDirection Direction;

	public readonly List<Vector> Path = new List<Vector>();
}
