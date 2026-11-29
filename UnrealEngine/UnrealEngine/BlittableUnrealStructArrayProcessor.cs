using System.Numerics;
using System.Reflection;
using UnrealEngine.Service;

namespace UnrealEngine;

public sealed class BlittableUnrealStructArrayProcessor<T> : PodBaseWithEqualityOperatorsArrayProcessor<T> where T : unmanaged, IEqualityOperators<T, T, bool>
{
	public unsafe BlittableUnrealStructArrayProcessor()
	{
		HasGetTypeHash = typeof(T).IsDefined(typeof(HasGetTypeHashAttribute));
		Size = sizeof(T);
		MinAlignment = typeof(T).GetCustomAttribute<UnrealStructLayoutAttribute>().Pack;
	}
}
