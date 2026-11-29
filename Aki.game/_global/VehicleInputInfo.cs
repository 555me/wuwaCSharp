using UnrealEngine;

public class VehicleInputInfo : IVehicleInputInfo
{
	public required string InputClassPath { get; set; }

	public required ABaseCharacter Owner { get; set; }
}
