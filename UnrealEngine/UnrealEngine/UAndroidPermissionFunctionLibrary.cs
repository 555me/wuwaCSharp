using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AndroidPermission.AndroidPermissionFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UAndroidPermissionFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AndroidPermission.AndroidPermissionFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAndroidPermissionFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAndroidPermissionFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool CheckPermission(string permission)
	{
		FString permission2 = FString.AllocTemp(permission);
		bool result = __CheckPermission_Internal(in permission2);
		FString.NativeDestruct(&permission2);
		return result;
	}

	public static UAndroidPermissionCallbackProxy? AcquirePermissions(in TArray<string>? permissions)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAndroidPermissionCallbackProxy>(__AcquirePermissions_Internal((permissions ?? new TArray<string>()).NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckPermission_Internal(in FString permission);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AcquirePermissions_Internal(nint permissions);

	static UAndroidPermissionFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AndroidPermission.AndroidPermissionFunctionLibrary");
	}

	protected UAndroidPermissionFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
