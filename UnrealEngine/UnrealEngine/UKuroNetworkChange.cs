#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroNetworkChange")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKuroNetworkChange : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroNetworkChange";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NetworkChangeDelegate;

	private FKuroNetworkChangeDelegate? _NetworkChangeDelegate;

	public FKuroNetworkChangeDelegate NetworkChangeDelegate
	{
		get
		{
			FastCheckIsValid();
			return _NetworkChangeDelegate ?? (_NetworkChangeDelegate = new FKuroNetworkChangeDelegate(NativePtr + __PropertyOffset_NetworkChangeDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_NetworkChangeDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroNetworkChange()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroNetworkChange(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public byte GetNetworkType()
	{
		return __GetNetworkType_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __GetNetworkType_Internal(nint @this);

	static UKuroNetworkChange()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroNetworkChange");
	}

	protected UKuroNetworkChange(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
