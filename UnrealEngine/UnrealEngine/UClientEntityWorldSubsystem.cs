#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ClientEntityWorldSubsystem")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UClientEntityWorldSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ClientEntityWorldSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnClientEntityStreamingStateChanged;

	private FOnClientEntityStreamingStateChanged? _OnClientEntityStreamingStateChanged;

	public FOnClientEntityStreamingStateChanged OnClientEntityStreamingStateChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnClientEntityStreamingStateChanged ?? (_OnClientEntityStreamingStateChanged = new FOnClientEntityStreamingStateChanged(NativePtr + __PropertyOffset_OnClientEntityStreamingStateChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnClientEntityStreamingStateChanged, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UClientEntityWorldSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UClientEntityWorldSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetValidPackIds(in TArray<int>? InPackIds)
	{
		__SetValidPackIds_Internal(NativePtr, (InPackIds ?? new TArray<int>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetValidPackIds_Internal(nint @this, nint InPackIds);

	static UClientEntityWorldSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ClientEntityWorldSubsystem");
	}

	protected UClientEntityWorldSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
