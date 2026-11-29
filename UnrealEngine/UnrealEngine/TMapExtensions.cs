namespace UnrealEngine;

public static class TMapExtensions
{
	public static void CopyTo<K, V>(this TMap<K, V> Self, nint Dest) where K : notnull
	{
		FCScriptMapHelperWrapper.CopyTo(Dest, Self.NativePtr);
	}

	public static void MoveTo<K, V>(this TMap<K, V> Self, nint Dest) where K : notnull
	{
		FCScriptMapHelperWrapper.MoveTo(Dest, Self.NativePtr);
	}

	public static void CopyTo<K, V>(this TMap<K, V> Self, TMap<K, V> Dest) where K : notnull
	{
		FCScriptMapHelperWrapper.CopyTo(Dest.NativeMapPtr, Self.NativePtr);
	}

	public static void CopyAssign<K, V>(this TMap<K, V> Self, TMap<K, V> Src) where K : notnull
	{
		FCScriptMapHelperWrapper.CopyTo(Self.NativeMapPtr, Src.NativePtr);
	}

	public static void MoveTo<K, V>(this TMap<K, V> Self, TMap<K, V> Dest) where K : notnull
	{
		FCScriptMapHelperWrapper.MoveTo(Dest.NativeMapPtr, Self.NativePtr);
	}

	public static void MoveAssign<K, V>(this TMap<K, V> Self, TMap<K, V> Src) where K : notnull
	{
		FCScriptMapHelperWrapper.MoveTo(Self.NativeMapPtr, Src.NativePtr);
	}
}
