using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;

namespace UnrealEngine;

public sealed class UnrealDelegateProxyArrayProcessor<T> : NativeArrayProcessorBase<T> where T : FScriptDelegate, IUnrealDelegateProxy, new()
{
	public UnrealDelegateProxyArrayProcessor(int InElementSize, int InMinAlignment)
	{
		Size = InElementSize;
		MinAlignment = InMinAlignment;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T Get(nint Data, int Index)
	{
		nint num = Data + Index * Size;
		return Activator.CreateInstance(typeof(T), num, false, true) as T;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T GetRef_Unsafe(nint Data, int Index, UnrealObject Caller)
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void Set(nint Data, int Index, T? Value)
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int FindIndex(nint Data, int Num, T? Value)
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void ConstructValues(nint Data, int Index, int Count)
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void DestructValues(nint Data, int Index, int Count)
	{
		throw new NotImplementedException();
	}

	public override void CopyTo(nint Data, nint Dest, int Num)
	{
		throw new NotImplementedException();
	}

	public unsafe override void* GetElementPtr(ref T Value, ref bool bRequireToDelete)
	{
		return (void*)Value._NativePtr;
	}
}
