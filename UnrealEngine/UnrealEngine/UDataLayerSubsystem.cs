#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.DataLayerSubsystem")]
[UnrealStructLayout(352, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 352)]
public class UDataLayerSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.DataLayerSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnGlobalDataLayerActivationStateChanged;

	private FOnGlobalDataLayerActivationStateChanged? _OnGlobalDataLayerActivationStateChanged;

	internal static int __PropertyOffset_OnGlobalDataLayerStateChanged;

	private FOnGlobalDataLayerStateChanged? _OnGlobalDataLayerStateChanged;

	public FOnGlobalDataLayerActivationStateChanged OnGlobalDataLayerActivationStateChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnGlobalDataLayerActivationStateChanged ?? (_OnGlobalDataLayerActivationStateChanged = new FOnGlobalDataLayerActivationStateChanged(NativePtr + __PropertyOffset_OnGlobalDataLayerActivationStateChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnGlobalDataLayerActivationStateChanged, value?.NativePtr ?? 0);
		}
	}

	public FOnGlobalDataLayerStateChanged OnGlobalDataLayerStateChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnGlobalDataLayerStateChanged ?? (_OnGlobalDataLayerStateChanged = new FOnGlobalDataLayerStateChanged(NativePtr + __PropertyOffset_OnGlobalDataLayerStateChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnGlobalDataLayerStateChanged, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDataLayerSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDataLayerSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public TArray<string> GetAllDataLayerLabels()
	{
		return new TArray<string>(__GetAllDataLayerLabels_Internal(NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllDataLayerLabels_Internal(nint @this);

	static UDataLayerSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.DataLayerSubsystem");
	}

	protected UDataLayerSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
