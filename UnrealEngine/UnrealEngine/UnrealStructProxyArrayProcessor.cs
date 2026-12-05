using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;

namespace UnrealEngine;

public sealed class UnrealStructProxyArrayProcessor<T> : NativeArrayProcessorBase<T> where T : class, IUnrealStructProxy<T>
{
	public UnrealStructProxyArrayProcessor()
	{
		HasGetTypeHash = typeof(T).IsDefined(typeof(HasGetTypeHashAttribute));
		RequireConstructAndDestruct = true;
		Size = T.Size;
		MinAlignment = T.MinAlignment;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T Get(nint Data, int Index)
	{
		return T.Create(Data + Index * Size);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T GetRef_Unsafe(nint Data, int Index, UnrealObject Caller)
	{
		return T.Create(Data + Index * Size, Caller);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void Set(nint Data, int Index, T? Value)
	{
		ArgumentNullException.ThrowIfNull(Value, "Value");
		T.NativeCopy(Data + Index * Size, Value.NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int FindIndex(nint Data, int Num, T? Value)
	{
		ArgumentNullException.ThrowIfNull(Value, "Value");
		return T.NativeFindIndex(Data, Num, Value.NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void ConstructValues(nint Data, int Index, int Count)
	{
		T.NativeConstruct(Data + Index * Size, Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void DestructValues(nint Data, int Index, int Count)
	{
		T.NativeDestruct(Data + Index * Size, Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void CopyTo(nint Src, nint Dest, int Num)
	{
		T.NativeCopy(Dest, Src, Num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void* GetElementPtr(ref T Value, ref bool bRequireToDelete)
	{
		return (void*)Value.NativePtr;
	}
}
