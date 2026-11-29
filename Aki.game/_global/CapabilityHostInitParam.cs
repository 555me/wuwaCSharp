using System;
using UnrealEngine;

public class CapabilityHostInitParam : ICapabilityHostInitParam
{
	public required object Id { get; set; }

	public Func<bool>? IsValid { get; set; }

	public Func<AActor?>? GetBoundActor { get; set; }
}
