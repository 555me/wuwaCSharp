#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroHttpServerRouterProxy")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 184)]
public class UKuroHttpServerRouterProxy : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroHttpServerRouterProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HttpRequestDelegate;

	private FKuroHttpRequestHandle? _HttpRequestDelegate;

	public FKuroHttpRequestHandle HttpRequestDelegate
	{
		get
		{
			FastCheckIsValid();
			return _HttpRequestDelegate ?? (_HttpRequestDelegate = new FKuroHttpRequestHandle(NativePtr + __PropertyOffset_HttpRequestDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_HttpRequestDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroHttpServerRouterProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroHttpServerRouterProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StartServer()
	{
		__StartServer_Internal(NativePtr);
	}

	public void CreateRouter(int Port)
	{
		__CreateRouter_Internal(NativePtr, Port);
	}

	public unsafe void BindRoute(string ModuleName)
	{
		FString ModuleName2 = FString.AllocTemp(ModuleName);
		__BindRoute_Internal(NativePtr, in ModuleName2);
		FString.NativeDestruct(&ModuleName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartServer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CreateRouter_Internal(nint @this, int Port);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindRoute_Internal(nint @this, in FString ModuleName);

	static UKuroHttpServerRouterProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroHttpServerRouterProxy");
	}

	protected UKuroHttpServerRouterProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
