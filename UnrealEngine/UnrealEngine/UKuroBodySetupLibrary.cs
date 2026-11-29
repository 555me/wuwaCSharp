using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCollision.KuroBodySetupLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroBodySetupLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCollision.KuroBodySetupLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBodySetupLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBodySetupLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RemoveClearWpBodySetupBlackList(in FName StaticMeshName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LoadClearWpBodySetupBlackList();

	public static void InitClearWpBodySetupBlackList(in TSet<FName>? InClearWpBodySetupBlackList)
	{
		__InitClearWpBodySetupBlackList_Internal((InClearWpBodySetupBlackList ?? new TSet<FName>()).NativeSetPtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EmptyClearWpBodySetupBlackList();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AddClearWpBodySetupBlackList(in FName StaticMeshName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitClearWpBodySetupBlackList_Internal(nint InClearWpBodySetupBlackList);

	static UKuroBodySetupLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCollision.KuroBodySetupLibrary");
	}

	protected UKuroBodySetupLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
