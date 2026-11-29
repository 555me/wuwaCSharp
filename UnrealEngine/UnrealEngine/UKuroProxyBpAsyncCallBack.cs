#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/JsEnv.KuroProxyBpAsyncCallBack")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKuroProxyBpAsyncCallBack : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/JsEnv.KuroProxyBpAsyncCallBack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnResolve;

	private FOnProxyBpAsyncResolve? _OnResolve;

	internal static int __PropertyOffset_OnReject;

	private FOnProxyBpAsyncReject? _OnReject;

	public FOnProxyBpAsyncResolve OnResolve
	{
		get
		{
			FastCheckIsValid();
			return _OnResolve ?? (_OnResolve = new FOnProxyBpAsyncResolve(NativePtr + __PropertyOffset_OnResolve, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnResolve, value?.NativePtr ?? 0);
		}
	}

	public FOnProxyBpAsyncReject OnReject
	{
		get
		{
			FastCheckIsValid();
			return _OnReject ?? (_OnReject = new FOnProxyBpAsyncReject(NativePtr + __PropertyOffset_OnReject, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnReject, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroProxyBpAsyncCallBack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroProxyBpAsyncCallBack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroProxyBpAsyncCallBack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/JsEnv.KuroProxyBpAsyncCallBack");
	}

	protected UKuroProxyBpAsyncCallBack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
