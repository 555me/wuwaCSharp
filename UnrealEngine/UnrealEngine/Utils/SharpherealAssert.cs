using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnrealEngine.Utils;

public static class SharpherealAssert
{
	public static bool EnableEnsureBreak = true;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Ensure(bool Condition, string Fmt, params object[] Args)
	{
		if (!Condition)
		{
			UnrealLogger.Warn(string.Format(Fmt, Args));
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Ensure(bool Condition)
	{
		if (!Condition)
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("SHARPHEREAL_ASSERT_ENABLED")]
	public static void Assert(bool Condition, string Message)
	{
		if (!Condition)
		{
			throw new Exception(Message);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("SHARPHEREAL_ASSERT_ENABLED")]
	public static void Assert(bool Condition, string Fmt, params ReadOnlySpan<object?> Args)
	{
		if (!Condition)
		{
			throw new Exception(string.Format(Fmt, Args));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("SHARPHEREAL_ASSERT_ENABLED")]
	public static void Assert(bool Condition)
	{
		if (!Condition)
		{
			throw new Exception();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED")]
	public static void NativePtrAssert(nint NativePtr)
	{
		if (NativePtr == 0 || (nuint)NativePtr <= (nuint)256u)
		{
			throw new InvalidUObjectOwnerException();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED")]
	public static void FastNativePtrAssert(nint NativePtr)
	{
		if (NativePtr == 0)
		{
			throw new InvalidUObjectOwnerException();
		}
	}
}
