using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayUI.KSC_HeadStateManager")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 184)]
public class UKSC_HeadStateManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplayUI.KSC_HeadStateManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KscWorld;

	public unsafe UKSC_World? KscWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_World>((void**)(NativePtr + __PropertyOffset_KscWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KscWorld), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_HeadStateManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_HeadStateManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void Update(in float DeltaTime, in FVectorDouble CameraLocation)
	{
		fixed (float* ptr = &DeltaTime)
		{
			void* ptr2 = ptr;
			__Update_Internal(NativePtr, in DeltaTime, in CameraLocation);
		}
	}

	public void InitAllRes(USceneComponent? Parent, AUIBaseActor? DynamicBatchActor, AUIBaseActor? HeadStateActor, UCurveFloat? ScaleCurve)
	{
		__InitAllRes_Internal(NativePtr, Parent?.NativePtr ?? IntPtr.Zero, DynamicBatchActor?.NativePtr ?? IntPtr.Zero, HeadStateActor?.NativePtr ?? IntPtr.Zero, ScaleCurve?.NativePtr ?? IntPtr.Zero);
	}

	public static UKSC_HeadStateManager? GetInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_HeadStateManager>(__GetInstance_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyInstance();

	public static UKSC_HeadStateManager? CreateInstance(UObject? Outer)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_HeadStateManager>(__CreateInstance_Internal(Outer?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Update_Internal(nint @this, in float DeltaTime, in FVectorDouble CameraLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitAllRes_Internal(nint @this, nint Parent, nint DynamicBatchActor, nint HeadStateActor, nint ScaleCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstance_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateInstance_Internal(nint Outer);

	static UKSC_HeadStateManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplayUI.KSC_HeadStateManager");
	}

	protected UKSC_HeadStateManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
