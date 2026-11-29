using System;
using System.Runtime.CompilerServices;

namespace UnrealEngine;

public struct FScriptArray
{
	public const int Size = 16;

	public const int Pack = 8;

	public nint Data = 0;

	public int ArrayNum = 0;

	public int ArrayMax = 0;

	public FScriptArray()
	{
	}

	public unsafe Span<T> AsSpan<T>()
	{
		return new Span<T>((void*)Data, ArrayNum);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern void* AllocNativeMemory();

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern void* DeallocNativeMemory(nint ScriptArrayPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void MoveAssign(nint DestScriptArrayPtr, nint SrcScriptArrayPtr, int NumBytesPerElement, int AlignmentOfElement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void SetNum(nint ScriptArrayPtr, int NewNum, int NumBytesPerElement, int AlignmentOfElement, bool bAllowShrinking = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int Insert(nint ScriptArrayPtr, int Index, int Count, int NumBytesPerElement, int AlignmentOfElement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int InsertZeroed(nint ScriptArrayPtr, int Index, int Count, int NumBytesPerElement, int AlignmentOfElement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int AddUninitialized(nint ScriptArrayPtr, int Count, int NumBytesPerElement, int AlignmentOfElement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int AddZeroed(nint ScriptArrayPtr, int Count, int NumBytesPerElement, int AlignmentOfElement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void RemoveAt(nint ScriptArrayPtr, int Index, int Count, int NumBytesPerElement, int AlignmentOfElement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void Empty(nint ScriptArrayPtr, int NumBytesPerElement, int AlignmentOfElement, int Slack = 0);
}
