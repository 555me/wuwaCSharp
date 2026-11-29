using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroOpenHarmonyLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroOpenHarmonyLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroOpenHarmonyLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroOpenHarmonyLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroOpenHarmonyLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void UpdateGameConfigInfo(in FKuroHarmonyGameConfigInfo? ConfigInfo)
	{
		__UpdateGameConfigInfo_Internal((ConfigInfo ?? new FKuroHarmonyGameConfigInfo()).NativePtr);
	}

	public unsafe static bool JumpToAppGalleryStore(string BundleName)
	{
		FString BundleName2 = FString.AllocTemp(BundleName);
		bool result = __JumpToAppGalleryStore_Internal(in BundleName2);
		FString.NativeDestruct(&BundleName2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsScreenFolded();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsFoldableScreen();

	public static void InitGamePerformance(in FKuroHarmonyGamePackageInfo? PackageInfo)
	{
		__InitGamePerformance_Internal((PackageInfo ?? new FKuroHarmonyGamePackageInfo()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearFoldStateChangeDelegate();

	public static void AddFoldStateChangeDelegate(in FOpenHarmonyFoldStateChangeHandler? Handler)
	{
		__AddFoldStateChangeDelegate_Internal(Handler?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateGameConfigInfo_Internal(nint ConfigInfo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __JumpToAppGalleryStore_Internal(in FString BundleName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitGamePerformance_Internal(nint PackageInfo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFoldStateChangeDelegate_Internal(nint Handler);

	static UKuroOpenHarmonyLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroOpenHarmonyLibrary");
	}

	protected UKuroOpenHarmonyLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
