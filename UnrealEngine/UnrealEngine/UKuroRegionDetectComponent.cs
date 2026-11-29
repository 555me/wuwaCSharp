#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroRegionDetectComponent")]
[UnrealStructLayout(368, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 368)]
public class UKuroRegionDetectComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroRegionDetectComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RegionMap;

	private TMap<string, UKuroRegionShapeComponent>? _RegionMap;

	public TMap<string, UKuroRegionShapeComponent> RegionMap
	{
		get
		{
			FastCheckIsValid();
			return _RegionMap ?? (_RegionMap = new TMap<string, UKuroRegionShapeComponent>(NativePtr + __PropertyOffset_RegionMap, this));
		}
		set
		{
			RegionMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRegionDetectComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRegionDetectComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetEventTargets(TArray<AActor>? DetectTargets, int Id = 0)
	{
		__SetEventTargets_Internal(NativePtr, (DetectTargets ?? new TArray<AActor>()).NativePtr, Id);
	}

	public void SetEventTarget(AActor? DetectTarget, int Id = 0)
	{
		__SetEventTarget_Internal(NativePtr, DetectTarget?.NativePtr ?? IntPtr.Zero, Id);
	}

	public void SetDebugMode(bool IsOpen)
	{
		__SetDebugMode_Internal(NativePtr, IsOpen);
	}

	public void ResetEventTargets()
	{
		__ResetEventTargets_Internal(NativePtr);
	}

	public void RemoveRegionDetect(int Id)
	{
		__RemoveRegionDetect_Internal(NativePtr, Id);
	}

	public unsafe UKuroRegionEventBinder? GetRegionEvent(string RegionName, int Id = 0)
	{
		FString RegionName2 = FString.AllocTemp(RegionName);
		UKuroRegionEventBinder? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRegionEventBinder>(__GetRegionEvent_Internal(NativePtr, in RegionName2, Id));
		FString.NativeDestruct(&RegionName2);
		return orCreateUObjectByNativePointer;
	}

	public int GetRegionDetectId()
	{
		return __GetRegionDetectId_Internal(NativePtr);
	}

	public unsafe bool Detect(in FVectorDouble Point, string RegionName)
	{
		FString RegionName2 = FString.AllocTemp(RegionName);
		bool result = __Detect_Internal(NativePtr, in Point, in RegionName2);
		FString.NativeDestruct(&RegionName2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEventTargets_Internal(nint @this, nint DetectTargets, int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEventTarget_Internal(nint @this, nint DetectTarget, int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDebugMode_Internal(nint @this, bool IsOpen);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetEventTargets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveRegionDetect_Internal(nint @this, int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRegionEvent_Internal(nint @this, in FString RegionName, int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRegionDetectId_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Detect_Internal(nint @this, in FVectorDouble Point, in FString RegionName);

	static UKuroRegionDetectComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroRegionDetectComponent");
	}

	protected UKuroRegionDetectComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
