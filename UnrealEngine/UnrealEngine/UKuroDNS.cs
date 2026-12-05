using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroDNS")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroDNS : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroDNS";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDNS()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDNS(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void DNSResolution(string DomainName, in FName Protocol, FDNSResolutionDelegate? Callback)
	{
		FString DomainName2 = FString.AllocTemp(DomainName);
		fixed (FName* ptr = &Protocol)
		{
			void* ptr2 = ptr;
			__DNSResolution_Internal(in DomainName2, in Protocol, Callback?.NativePtr ?? 0);
			FString.NativeDestruct(&DomainName2);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DNSResolution_Internal(in FString DomainName, in FName Protocol, nint Callback);

	static UKuroDNS()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroDNS");
	}

	protected UKuroDNS(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
