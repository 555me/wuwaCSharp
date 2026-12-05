using System;

namespace UnrealEngine;

public readonly struct UFunctionStackOnlyPtr(nint NativePtr)
{
	public nint FunctionPtr { get; } = new IntPtr(NativePtr);

	public bool IsValid()
	{
		return FunctionPtr != IntPtr.Zero;
	}

	public static implicit operator UFunctionStackOnlyPtr(nint Ptr)
	{
		return new UFunctionStackOnlyPtr(Ptr);
	}
}
