#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Renderer.KuroCaptureEventManager")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UKuroCaptureEventManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Renderer.KuroCaptureEventManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnSceneColorCaptured;

	private FOnSceneColorCapturedDelegate? _OnSceneColorCaptured;

	public FOnSceneColorCapturedDelegate OnSceneColorCaptured
	{
		get
		{
			FastCheckIsValid();
			return _OnSceneColorCaptured ?? (_OnSceneColorCaptured = new FOnSceneColorCapturedDelegate(NativePtr + __PropertyOffset_OnSceneColorCaptured, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSceneColorCaptured, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCaptureEventManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCaptureEventManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UKuroCaptureEventManager? Get()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCaptureEventManager>(__Get_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Get_Internal();

	static UKuroCaptureEventManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Renderer.KuroCaptureEventManager");
	}

	protected UKuroCaptureEventManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
