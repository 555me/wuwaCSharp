using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;

[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/BP_AIRaceStrategy.BP_AIRaceStrategy_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_AIRaceStrategy_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/BP_AIRaceStrategy.BP_AIRaceStrategy_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSpeed;

	internal static int __PropertyOffset_DefaultAcceleration;

	internal static int __PropertyOffset_DefaultDeceleration;

	internal static int __PropertyOffset_CorrectionByDistanceConfig;

	private SAiRaceStrategyCorrectionByDistance? _CorrectionByDistanceConfig;

	internal static int __PropertyOffset_CorrectionBySpeedConfig;

	private SAiRaceStrategyCorrectionBySpeed? _CorrectionBySpeedConfig;

	internal static int __PropertyOffset_CorrectionByTimeConfig;

	private SAiRaceStrategyCorrectionByTime? _CorrectionByTimeConfig;

	internal static int __PropertyOffset_CalcTargetSpeedConfig;

	public unsafe float DefaultSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSpeed) = value;
		}
	}

	public unsafe float DefaultAcceleration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultAcceleration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultAcceleration) = value;
		}
	}

	public unsafe float DefaultDeceleration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultDeceleration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultDeceleration) = value;
		}
	}

	public SAiRaceStrategyCorrectionByDistance CorrectionByDistanceConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CorrectionByDistanceConfig ?? (_CorrectionByDistanceConfig = new SAiRaceStrategyCorrectionByDistance(((UnrealObject)this).NativePtr + __PropertyOffset_CorrectionByDistanceConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiRaceStrategyCorrectionByDistance.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CorrectionByDistanceConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SAiRaceStrategyCorrectionBySpeed CorrectionBySpeedConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CorrectionBySpeedConfig ?? (_CorrectionBySpeedConfig = new SAiRaceStrategyCorrectionBySpeed(((UnrealObject)this).NativePtr + __PropertyOffset_CorrectionBySpeedConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiRaceStrategyCorrectionBySpeed.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CorrectionBySpeedConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SAiRaceStrategyCorrectionByTime CorrectionByTimeConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CorrectionByTimeConfig ?? (_CorrectionByTimeConfig = new SAiRaceStrategyCorrectionByTime(((UnrealObject)this).NativePtr + __PropertyOffset_CorrectionByTimeConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiRaceStrategyCorrectionByTime.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CorrectionByTimeConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe SAiRaceStrategyMultiParamFunction CalcTargetSpeedConfig
	{
		get
		{
			return Unsafe.Read<SAiRaceStrategyMultiParamFunction>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CalcTargetSpeedConfig));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CalcTargetSpeedConfig), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/BP_AIRaceStrategy.BP_AIRaceStrategy_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_AIRaceStrategy_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_AIRaceStrategy_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_AIRaceStrategy_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
