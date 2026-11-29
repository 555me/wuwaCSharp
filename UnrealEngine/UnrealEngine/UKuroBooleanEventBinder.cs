#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroBooleanEventBinder")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UKuroBooleanEventBinder : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroBooleanEventBinder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Callback;

	private FOnBooleanEventTrigger? _Callback;

	public FOnBooleanEventTrigger Callback
	{
		get
		{
			FastCheckIsValid();
			return _Callback ?? (_Callback = new FOnBooleanEventTrigger(NativePtr + __PropertyOffset_Callback, this));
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

	public UKuroBooleanEventBinder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBooleanEventBinder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroBooleanEventBinder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroBooleanEventBinder");
	}

	protected UKuroBooleanEventBinder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
