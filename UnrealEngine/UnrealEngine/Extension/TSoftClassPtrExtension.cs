using System.Runtime.CompilerServices;
using UnrealEngine.Interface;

namespace UnrealEngine.Extension;

public static class TSoftClassPtrExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string ToAssetPathName<T>(this TSoftClassPtr<T> Ptr) where T : UnrealUObject, IUnrealUObject
	{
		return Ptr.ToSoftObjectPath().GetAssetPathString();
	}
}
