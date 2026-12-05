using System;

namespace UnrealEngine;

public struct FScriptArray_NativeStruct
{
	public nint Data = IntPtr.Zero;

	public int ArrayNum = 0;

	public int ArrayMax = 0;

	public FScriptArray_NativeStruct()
	{
	}
}
