using UnrealEngine;

public interface IPositionData
{
	string Id { get; set; }

	FVector2D Vector { get; set; }

	bool NotShow { get; set; }

	bool IsOptional { get; set; }

	bool IsOptionalFinished { get; set; }
}
