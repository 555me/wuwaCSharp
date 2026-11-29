using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.FemaleM.Zhezhi.Data;

[UnrealObjectPath("/Game/Aki/Character/Role/FemaleM/Zhezhi/Data/BP_SkillTrackCurve.BP_SkillTrackCurve_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SkillTrackCurve_C : AActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Role/FemaleM/Zhezhi/Data/BP_SkillTrackCurve.BP_SkillTrackCurve_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_SplinePointsNum;

	internal static int __PropertyOffset_SplinePointsIndex;

	internal static int __PropertyOffset_SplinePointsMap;

	private TMap<int, FSplinePoint>? _SplinePointsMap;

	private static nint __UpdateSplineData_NativeFunctionPtr;

	public unsafe USplineComponent? Spline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int SplinePointsNum
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplinePointsNum);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplinePointsNum) = value;
		}
	}

	public unsafe int SplinePointsIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplinePointsIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplinePointsIndex) = value;
		}
	}

	public TMap<int, FSplinePoint> SplinePointsMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SplinePointsMap ?? (_SplinePointsMap = new TMap<int, FSplinePoint>(((UnrealObject)this).NativePtr + __PropertyOffset_SplinePointsMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FSplinePoint>(SplinePointsMap, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/FemaleM/Zhezhi/Data/BP_SkillTrackCurve.BP_SkillTrackCurve_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SkillTrackCurve_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SkillTrackCurve_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateSplineData()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateSplineData_NativeFunctionPtr, (void*)null);
	}

	protected BP_SkillTrackCurve_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
