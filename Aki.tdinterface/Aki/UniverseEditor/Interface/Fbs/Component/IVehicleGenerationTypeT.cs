namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleGenerationTypeT
{
	public EVehicleGenerationType Type { get; set; }

	public int Id { get; set; }

	public int Weight { get; set; }

	public IVehicleGenerationTypeT()
	{
		Type = EVehicleGenerationType.VehicleEntityTemplate;
		Id = 0;
		Weight = 0;
	}
}
