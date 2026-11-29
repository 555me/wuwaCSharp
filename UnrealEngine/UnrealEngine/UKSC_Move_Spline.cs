using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Move_Spline")]
[UnrealStructLayout(592, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 592)]
public class UKSC_Move_Spline : UKSC_Move, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Move_Spline";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SplineComp_;

	public unsafe USplineComponent? SplineComp_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_SplineComp_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SplineComp_), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_Move_Spline()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_Move_Spline(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSplineWide(float Width)
	{
		__SetSplineWide_Internal(NativePtr, Width);
	}

	public void SetSplineHeight(float Height)
	{
		__SetSplineHeight_Internal(NativePtr, Height);
	}

	public void SetSpline(USplineComponent? SplineComp)
	{
		__SetSpline_Internal(NativePtr, SplineComp?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplineWide_Internal(nint @this, float Width);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplineHeight_Internal(nint @this, float Height);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpline_Internal(nint @this, nint SplineComp);

	static UKSC_Move_Spline()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Move_Spline");
	}

	protected UKSC_Move_Spline(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
