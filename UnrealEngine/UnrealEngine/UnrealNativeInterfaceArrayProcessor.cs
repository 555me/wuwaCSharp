using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

public sealed class UnrealNativeInterfaceArrayProcessor<T> : NativeArrayProcessorBase<T> where T : class, IUnrealNativeInterface
{
	private readonly MethodInfo RefInterfaceOffsetMethod = typeof(T).GetMethod("InterfaceOffset", BindingFlags.Instance | BindingFlags.Public) ?? throw new InvalidOperationException();

	public unsafe UnrealNativeInterfaceArrayProcessor()
	{
		Size = sizeof(FScriptInterface);
		MinAlignment = typeof(FScriptInterface).GetCustomAttribute<UnrealStructLayoutAttribute>().Pack;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override T Get(nint Data, int Index)
	{
		return ((FScriptInterface*)(Data + Index * Size))->ToInterface<T>();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void Set(nint Data, int Index, T? Value)
	{
		*(FScriptInterface*)(Data + Index * Size) = new FScriptInterface(Value, (Value != null) ? ((int)RefInterfaceOffsetMethod.Invoke(Value, null)) : 0);
	}

	public unsafe override int FindIndex(nint Data, int Num, T? Value)
	{
		FScriptInterface fScriptInterface = new FScriptInterface(Value, (Value != null) ? ((int)RefInterfaceOffsetMethod.Invoke(Value, null)) : 0);
		for (int i = 0; i < Num; i++)
		{
			if (*(FScriptInterface*)(Data + i * Size) == fScriptInterface)
			{
				return i;
			}
		}
		return -1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void ConstructValues(nint Data, int Index, int Count)
	{
		NativeMemory.Clear((void*)(Data + Index * Size), (nuint)(Count * Size));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void CopyTo(nint Data, nint Dest, int Num)
	{
		Buffer.MemoryCopy((void*)Data, (void*)Dest, Size * Num, Size * Num);
	}
}
