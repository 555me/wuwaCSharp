#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroPerceptionEventBinder")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UKuroPerceptionEventBinder : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroPerceptionEventBinder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Callback;

	private FOnPerceptionEventTrigger? _Callback;

	public FOnPerceptionEventTrigger Callback
	{
		get
		{
			FastCheckIsValid();
			return _Callback ?? (_Callback = new FOnPerceptionEventTrigger(NativePtr + __PropertyOffset_Callback, this));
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

	public UKuroPerceptionEventBinder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPerceptionEventBinder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroPerceptionEventBinder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroPerceptionEventBinder");
	}

	protected UKuroPerceptionEventBinder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
