using System;

namespace UnrealEngine;

public readonly struct UScriptStructStackOnlyPtr(nint nativePtr)
{
	public readonly nint ScriptStructPtr = new IntPtr(nativePtr);

	public bool IsValid()
	{
		return ScriptStructPtr != IntPtr.Zero;
	}

	public static implicit operator UScriptStructStackOnlyPtr(nint ptr)
	{
		return new UScriptStructStackOnlyPtr(ptr);
	}

	public static implicit operator nint(UScriptStructStackOnlyPtr ptr)
	{
		return ptr.ScriptStructPtr;
	}
}
