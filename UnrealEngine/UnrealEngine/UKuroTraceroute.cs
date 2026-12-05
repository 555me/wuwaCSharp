using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroTraceroute")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UKuroTraceroute : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroTraceroute";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTraceroute()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTraceroute(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void Traceroute(string Target, FTracerouteDelegate? Callback)
	{
		FString Target2 = FString.AllocTemp(Target);
		__Traceroute_Internal(NativePtr, in Target2, Callback?.NativePtr ?? 0);
		FString.NativeDestruct(&Target2);
	}

	public void Abort()
	{
		__Abort_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Traceroute_Internal(nint @this, in FString Target, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Abort_Internal(nint @this);

	static UKuroTraceroute()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroTraceroute");
	}

	protected UKuroTraceroute(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
