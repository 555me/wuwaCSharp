using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/OHNearby.OHNearbyNotifyLib")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UOHNearbyNotifyLib : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/OHNearby.OHNearbyNotifyLib";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UOHNearbyNotifyLib()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UOHNearbyNotifyLib(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UOHNearbyNotify? GetNotify()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UOHNearbyNotify>(__GetNotify_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNotify_Internal();

	static UOHNearbyNotifyLib()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/OHNearby.OHNearbyNotifyLib");
	}

	protected UOHNearbyNotifyLib(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
