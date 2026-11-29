using UnrealEngine;

public interface IVehicleInputInfo
{
	string InputClassPath { get; set; }

	ABaseCharacter Owner { get; set; }
}
