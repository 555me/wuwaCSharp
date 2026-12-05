#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroRegionEventBinder")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKuroRegionEventBinder : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroRegionEventBinder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RegionName;

	internal static int __PropertyOffset_Callback;

	private FRegionEventTrigger? _Callback;

	public unsafe string RegionName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_RegionName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_RegionName), value);
		}
	}

	public FRegionEventTrigger Callback
	{
		get
		{
			FastCheckIsValid();
			return _Callback ?? (_Callback = new FRegionEventTrigger(NativePtr + __PropertyOffset_Callback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_Callback, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRegionEventBinder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRegionEventBinder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroRegionEventBinder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroRegionEventBinder");
	}

	protected UKuroRegionEventBinder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
