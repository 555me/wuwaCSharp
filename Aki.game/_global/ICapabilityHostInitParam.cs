using System;
using UnrealEngine;

public interface ICapabilityHostInitParam
{
	object Id { get; set; }

	Func<bool>? IsValid { get; set; }

	Func<AActor?>? GetBoundActor { get; set; }
}
