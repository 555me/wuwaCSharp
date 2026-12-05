using System.Runtime.CompilerServices;

namespace UnrealEngine.Extension;

public static class SoftObjectPtrExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string ToAssetPathName<T>(this TSoftObjectPtr<T> Ptr) where T : UnrealUObject
	{
		return Ptr.ToSoftObjectPath().GetAssetPathString();
	}
}
