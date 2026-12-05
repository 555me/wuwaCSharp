using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace UnrealEngine;

public sealed class FTextArrayProcessor : NativeArrayProcessorBase<FText>
{
	public FTextArrayProcessor()
	{
		RequireConstructAndDestruct = true;
		UnrealStructLayoutAttribute customAttribute = typeof(FText).GetCustomAttribute<UnrealStructLayoutAttribute>();
		Size = customAttribute.Size;
		MinAlignment = customAttribute.Pack;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override FText Get(nint Data, int Index)
	{
		return new FText(Data + Index * Size, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override FText GetRef_Unsafe(nint Data, int Index, UnrealObject Caller)
	{
		return new FText(Data + Index * Size, Caller);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void Set(nint Data, int Index, FText? Value)
	{
		FText.NativeCopy((void*)(Data + Index * Size), (void*)(Value?._NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int FindIndex(nint Data, int Num, FText? Value)
	{
		return FText.FindIndex(Data, Num, Value?._NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void ConstructValues(nint Data, int Index, int Count)
	{
		FText.NativeConstruct(Data + Index * Size, Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void DestructValues(nint Data, int Index, int Count)
	{
		FText.NativeDestruct(Data + Index * Size, Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void CopyTo(nint Data, nint Dest, int Num)
	{
		FText.NativeCopy((void*)Dest, (void*)Data, Num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void* GetElementPtr(ref FText Value, ref bool bRequireToDelete)
	{
		return (void*)Value._NativePtr;
	}
}
