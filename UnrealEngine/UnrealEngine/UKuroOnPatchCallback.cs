#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSoHotPatch.KuroOnPatchCallback")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UKuroOnPatchCallback : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSoHotPatch.KuroOnPatchCallback";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Callback;

	private FKuroOnPatchResultDelegate? _Callback;

	public FKuroOnPatchResultDelegate Callback
	{
		get
		{
			FastCheckIsValid();
			return _Callback ?? (_Callback = new FKuroOnPatchResultDelegate(NativePtr + __PropertyOffset_Callback, this));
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

	public UKuroOnPatchCallback()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroOnPatchCallback(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UKuroOnPatchCallback? GetInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroOnPatchCallback>(__GetInstance_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstance_Internal();

	static UKuroOnPatchCallback()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSoHotPatch.KuroOnPatchCallback");
	}

	protected UKuroOnPatchCallback(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
