using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Move_MultiStage")]
[UnrealStructLayout(568, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 568)]
public class UKSC_Move_MultiStage : UKSC_Move, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Move_MultiStage";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SplineComponent;

	public unsafe USplineComponent? SplineComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_SplineComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SplineComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_Move_MultiStage()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_Move_MultiStage(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SwitchStage(int index)
	{
		__SwitchStage_Internal(NativePtr, index);
	}

	public void SetWaypointLoop(bool Loop)
	{
		__SetWaypointLoop_Internal(NativePtr, Loop);
	}

	public void SetTargetEntity(AKSC_Entity? Entity)
	{
		__SetTargetEntity_Internal(NativePtr, Entity?.NativePtr ?? IntPtr.Zero);
	}

	public void SetSpline(USplineComponent? SplineComp)
	{
		__SetSpline_Internal(NativePtr, SplineComp?.NativePtr ?? IntPtr.Zero);
	}

	public void AddWaypoint(double X, double Y)
	{
		__AddWaypoint_Internal(NativePtr, X, Y);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwitchStage_Internal(nint @this, int index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWaypointLoop_Internal(nint @this, bool Loop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetEntity_Internal(nint @this, nint Entity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpline_Internal(nint @this, nint SplineComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddWaypoint_Internal(nint @this, double X, double Y);

	static UKSC_Move_MultiStage()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Move_MultiStage");
	}

	protected UKSC_Move_MultiStage(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
