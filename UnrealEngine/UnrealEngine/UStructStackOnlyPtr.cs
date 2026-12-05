using System;

namespace UnrealEngine;

public readonly struct UStructStackOnlyPtr(nint NativePtr)
{
	public nint StructPtr { get; } = new IntPtr(NativePtr);

	public bool IsValid()
	{
		return StructPtr != IntPtr.Zero;
	}

	public static implicit operator UStructStackOnlyPtr(nint Ptr)
	{
		return new UStructStackOnlyPtr(Ptr);
	}
}
