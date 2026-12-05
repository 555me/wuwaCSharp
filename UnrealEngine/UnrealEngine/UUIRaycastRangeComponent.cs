#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIRaycastRangeComponent")]
[UnrealStructLayout(312, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 312)]
public class UUIRaycastRangeComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIRaycastRangeComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PointSize;

	internal static int __PropertyOffset_DragDistance;

	internal static int __PropertyOffset_Points;

	private TArray<FVector2D>? _Points;

	public unsafe float PointSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PointSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PointSize) = value;
		}
	}

	public unsafe int DragDistance
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DragDistance);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DragDistance) = value;
		}
	}

	public TArray<FVector2D> Points
	{
		get
		{
			FastCheckIsValid();
			return _Points ?? (_Points = new TArray<FVector2D>(NativePtr + __PropertyOffset_Points, this));
		}
		set
		{
			Points.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIRaycastRangeComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIRaycastRangeComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetVertsData(ULGUIVertsData? InVertsData)
	{
		__SetVertsData_Internal(NativePtr, InVertsData?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVertsData_Internal(nint @this, nint InVertsData);

	static UUIRaycastRangeComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIRaycastRangeComponent");
	}

	protected UUIRaycastRangeComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
