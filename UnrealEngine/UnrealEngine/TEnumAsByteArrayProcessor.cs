using System;

namespace UnrealEngine;

public sealed class TEnumAsByteArrayProcessor<T> : PodBaseWithEqualityOperatorsArrayProcessor<TEnumAsByte<T>> where T : Enum
{
	public TEnumAsByteArrayProcessor()
	{
		HasGetTypeHash = true;
		Size = 1;
		MinAlignment = 1;
	}
}
