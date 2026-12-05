using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/RoadNetNavigationRuntime.RoadNetNavigationSystem")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class URoadNetNavigationSystem : URoadNetNavigationSystemBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/RoadNetNavigationRuntime.RoadNetNavigationSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public URoadNetNavigationSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public URoadNetNavigationSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static URoadNetNavigationPath? RoadNet_FindPathToLocationSynchronously(UObject? WorldContextObject, in FVector PathStart, in FVector PathEnd)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<URoadNetNavigationPath>(__RoadNet_FindPathToLocationSynchronously_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in PathStart, in PathEnd));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RoadNet_FindPathToLocationSynchronously_Internal(nint WorldContextObject, in FVector PathStart, in FVector PathEnd);

	static URoadNetNavigationSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/RoadNetNavigationRuntime.RoadNetNavigationSystem");
	}

	protected URoadNetNavigationSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
