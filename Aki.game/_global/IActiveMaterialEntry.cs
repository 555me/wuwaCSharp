using UnrealEngine;

public interface IActiveMaterialEntry
{
	UObject Data { get; set; }

	bool IsGroup { get; set; }

	bool WithAnimObject { get; set; }
}
