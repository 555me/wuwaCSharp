using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Battle;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Battle/PDA_WuYinQuBattleData.PDA_WuYinQuBattleData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_WuYinQuBattleData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Battle/PDA_WuYinQuBattleData.PDA_WuYinQuBattleData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_IdleToFightingTransitionTime;

	internal static int __PropertyOffset_FightingTransitionTime;

	internal static int __PropertyOffset_FightingToIdleTransitionTime;

	internal static int __PropertyOffset_IdleToFightingCurve;

	internal static int __PropertyOffset_FightingTransitionCurve;

	internal static int __PropertyOffset_FightingToIdleCurve;

	internal static int __PropertyOffset_WuYinQuIdleData;

	internal static int __PropertyOffset_WuYinQuFightingData1;

	internal static int __PropertyOffset_WuYinQuFightingData2;

	internal static int __PropertyOffset_WuYinQuFightingData3;

	internal static int __PropertyOffset_test;

	internal static int __PropertyOffset_GlobalMPC;

	internal static int __PropertyOffset_LandscapeShowingRadiusCurve;

	internal static int __PropertyOffset_LandscapeFadingRadiusCurve;

	internal static int __PropertyOffset_TriggerOuterSize;

	internal static int __PropertyOffset_TriggerInnerSize;

	public unsafe float IdleToFightingTransitionTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleToFightingTransitionTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleToFightingTransitionTime) = value;
		}
	}

	public unsafe float FightingTransitionTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingTransitionTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingTransitionTime) = value;
		}
	}

	public unsafe float FightingToIdleTransitionTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingToIdleTransitionTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingToIdleTransitionTime) = value;
		}
	}

	public unsafe UCurveFloat? IdleToFightingCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleToFightingCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleToFightingCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? FightingTransitionCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingTransitionCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingTransitionCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? FightingToIdleCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingToIdleCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingToIdleCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PDA_WuYinQuBattleIdleData_C? WuYinQuIdleData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_WuYinQuBattleIdleData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuIdleData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuIdleData), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PDA_WuYinQuBattleFightingData_C? WuYinQuFightingData1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_WuYinQuBattleFightingData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PDA_WuYinQuBattleFightingData_C? WuYinQuFightingData2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_WuYinQuBattleFightingData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PDA_WuYinQuBattleFightingData_C? WuYinQuFightingData3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_WuYinQuBattleFightingData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<EWuYinQuState> test
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EWuYinQuState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_test));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_test), value);
		}
	}

	public unsafe UMaterialParameterCollection? GlobalMPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalMPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalMPC), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? LandscapeShowingRadiusCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LandscapeShowingRadiusCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LandscapeShowingRadiusCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? LandscapeFadingRadiusCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LandscapeFadingRadiusCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LandscapeFadingRadiusCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float TriggerOuterSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerOuterSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerOuterSize) = value;
		}
	}

	public unsafe float TriggerInnerSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerInnerSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerInnerSize) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Battle/PDA_WuYinQuBattleData.PDA_WuYinQuBattleData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_WuYinQuBattleData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_WuYinQuBattleData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_WuYinQuBattleData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
