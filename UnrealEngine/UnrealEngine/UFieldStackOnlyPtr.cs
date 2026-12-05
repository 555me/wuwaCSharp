using System;

namespace UnrealEngine;

public readonly struct UFieldStackOnlyPtr(nint NativePtr)
{
	public nint FieldPtr { get; } = new IntPtr(NativePtr);

	public bool IsValid()
	{
		return FieldPtr != IntPtr.Zero;
	}

	public static implicit operator UFieldStackOnlyPtr(nint Ptr)
	{
		return new UFieldStackOnlyPtr(Ptr);
	}
}
