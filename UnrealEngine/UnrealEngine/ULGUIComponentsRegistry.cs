#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIComponentsRegistry")]
[UnrealStructLayout(512, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 512)]
public class ULGUIComponentsRegistry : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIComponentsRegistry";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TsClassName;

	internal static int __PropertyOffset_Components;

	private TArray<AActor>? _Components;

	internal static int __PropertyOffset_MissingComponents;

	private TMap<int, string>? _MissingComponents;

	public unsafe string TsClassName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_TsClassName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_TsClassName), value);
		}
	}

	public TArray<AActor> Components
	{
		get
		{
			FastCheckIsValid();
			return _Components ?? (_Components = new TArray<AActor>(NativePtr + __PropertyOffset_Components, this));
		}
		set
		{
			Components.CopyAssign(value);
		}
	}

	public TMap<int, string> MissingComponents
	{
		get
		{
			FastCheckIsValid();
			return _MissingComponents ?? (_MissingComponents = new TMap<int, string>(NativePtr + __PropertyOffset_MissingComponents, this));
		}
		set
		{
			MissingComponents.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIComponentsRegistry()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIComponentsRegistry(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetComponents(in TArray<AActor>? NewComponents)
	{
		__SetComponents_Internal(NativePtr, (NewComponents ?? new TArray<AActor>()).NativePtr);
	}

	public TArray<AActor> GetComponents()
	{
		return new TArray<AActor>(__GetComponents_Internal(NativePtr), null);
	}

	public void CopyFrom(ULGUIComponentsRegistry? Other)
	{
		__CopyFrom_Internal(NativePtr, Other?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetComponents_Internal(nint @this, nint NewComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponents_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CopyFrom_Internal(nint @this, nint Other);

	static ULGUIComponentsRegistry()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIComponentsRegistry");
	}

	protected ULGUIComponentsRegistry(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
