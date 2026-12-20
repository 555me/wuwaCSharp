#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UI2DLineRaw")]
[UnrealStructLayout(2304, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2304)]
public class UUI2DLineRaw : UUI2DLineRendererBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UI2DLineRaw";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PointArray;

	private TArray<FVector2D>? _PointArray;

	public TArray<FVector2D> PointArray
	{
		get
		{
			FastCheckIsValid();
			return _PointArray ?? (_PointArray = new TArray<FVector2D>(NativePtr + __PropertyOffset_PointArray, this));
		}
		set
		{
			PointArray.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUI2DLineRaw()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUI2DLineRaw(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetVertsData(ULGUIVertsData? InVertsData)
	{
		__SetVertsData_Internal(NativePtr, InVertsData?.NativePtr ?? IntPtr.Zero);
	}

	public void SetPoints(in TArray<FVector2D>? InPoints, bool bAdjustSize = false)
	{
		__SetPoints_Internal(NativePtr, (InPoints ?? new TArray<FVector2D>()).NativePtr, bAdjustSize);
	}

	public void AdjustSize()
	{
		__AdjustSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVertsData_Internal(nint @this, nint InVertsData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPoints_Internal(nint @this, nint InPoints, bool bAdjustSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AdjustSize_Internal(nint @this);

	static UUI2DLineRaw()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UI2DLineRaw");
	}

	protected UUI2DLineRaw(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
