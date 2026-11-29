namespace UnrealEngine;

public static class TSetExtensions
{
	public static void CopyTo<T>(this TSet<T> Self, nint DestScriptSetPtr) where T : notnull
	{
		FCScriptSetHelperWrapper.CopyTo(DestScriptSetPtr, Self.NativePtr);
	}

	public static void MoveTo<T>(this TSet<T> Self, nint DestScriptSetPtr) where T : notnull
	{
		FCScriptSetHelperWrapper.MoveTo(DestScriptSetPtr, Self.NativePtr);
	}

	public static void CopyTo<T>(this TSet<T> Self, TSet<T> Dest) where T : notnull
	{
		FCScriptSetHelperWrapper.CopyTo(Dest.NativeSetPtr, Self.NativePtr);
	}

	public static void CopyAssign<T>(this TSet<T> Self, TSet<T> Src) where T : notnull
	{
		FCScriptSetHelperWrapper.CopyTo(Self.NativeSetPtr, Src.NativePtr);
	}

	public static void MoveTo<T>(this TSet<T> Self, TSet<T> Dest) where T : notnull
	{
		FCScriptSetHelperWrapper.MoveTo(Dest.NativeSetPtr, Self.NativePtr);
	}

	public static void MoveAssign<T>(this TSet<T> Self, TSet<T> Src) where T : notnull
	{
		FCScriptSetHelperWrapper.MoveTo(Self.NativeSetPtr, Src.NativePtr);
	}
}
