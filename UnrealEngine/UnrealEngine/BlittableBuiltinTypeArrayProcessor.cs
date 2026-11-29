using System.Numerics;

namespace UnrealEngine;

public sealed class BlittableBuiltinTypeArrayProcessor<T> : PodBaseWithEqualityOperatorsArrayProcessor<T> where T : unmanaged, IEqualityOperators<T, T, bool>
{
	public unsafe BlittableBuiltinTypeArrayProcessor()
	{
		HasGetTypeHash = true;
		Size = (MinAlignment = sizeof(T));
	}
}
