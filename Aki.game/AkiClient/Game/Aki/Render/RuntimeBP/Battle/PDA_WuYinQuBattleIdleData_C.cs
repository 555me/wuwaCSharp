using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Battle;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Battle/PDA_WuYinQuBattleIdleData.PDA_WuYinQuBattleIdleData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_WuYinQuBattleIdleData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Battle/PDA_WuYinQuBattleIdleData.PDA_WuYinQuBattleIdleData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AtmosInnerData;

	internal static int __PropertyOffset_AtmosOuterData;

	public unsafe UKuroWeatherDataAsset? AtmosInnerData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroWeatherDataAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AtmosInnerData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AtmosInnerData), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroWeatherDataAsset? AtmosOuterData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroWeatherDataAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AtmosOuterData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AtmosOuterData), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Battle/PDA_WuYinQuBattleIdleData.PDA_WuYinQuBattleIdleData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_WuYinQuBattleIdleData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_WuYinQuBattleIdleData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_WuYinQuBattleIdleData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
