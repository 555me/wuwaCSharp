using System.Runtime.CompilerServices;
using UnrealEngine.Helper;
using UnrealEngine.Interface;

namespace UnrealEngine;

public sealed class TSubclassOfArrayProcessor<T> : PodBaseWithEqualityOperatorsArrayProcessor<TSubclassOf<T>> where T : IUnrealUObject
{
	public TSubclassOfArrayProcessor()
	{
		HasGetTypeHash = true;
		Size = IntPtrHelper.Size;
		MinAlignment = IntPtrHelper.Size;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void* GetElementPtr(ref TSubclassOf<T> Value, ref bool bRequireToDelete)
	{
		return (void*)Unsafe.As<TSubclassOf<T>, UClassStackOnlyPtr>(ref Value)._NativePtr;
	}
}
