#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSoHotPatch.KuroVerify")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UKuroVerify : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSoHotPatch.KuroVerify";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CheckCallback;

	private FKuroTinkerCheckSoCallback? _CheckCallback;

	public FKuroTinkerCheckSoCallback CheckCallback
	{
		get
		{
			FastCheckIsValid();
			return _CheckCallback ?? (_CheckCallback = new FKuroTinkerCheckSoCallback(NativePtr + __PropertyOffset_CheckCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_CheckCallback, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroVerify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroVerify(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void CheckLib(string Hash)
	{
		FString Hash2 = FString.AllocTemp(Hash);
		__CheckLib_Internal(NativePtr, in Hash2);
		FString.NativeDestruct(&Hash2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CheckLib_Internal(nint @this, in FString Hash);

	static UKuroVerify()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSoHotPatch.KuroVerify");
	}

	protected UKuroVerify(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
