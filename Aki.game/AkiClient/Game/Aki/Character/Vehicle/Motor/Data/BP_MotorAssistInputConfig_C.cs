using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Vehicle.Motor.Data;

[UnrealObjectPath("/Game/Aki/Character/Vehicle/Motor/Data/BP_MotorAssistInputConfig.BP_MotorAssistInputConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_MotorAssistInputConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Vehicle/Motor/Data/BP_MotorAssistInputConfig.BP_MotorAssistInputConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HoldThrottleTime;

	internal static int __PropertyOffset_ForbidHoldThrottleTag;

	private FGameplayTagContainer? _ForbidHoldThrottleTag;

	internal static int __PropertyOffset_HoldThrottleSkill;

	private TArray<int>? _HoldThrottleSkill;

	internal static int __PropertyOffset_NitroBoostTime;

	internal static int __PropertyOffset_ForbidNitroBoostTag;

	private FGameplayTagContainer? _ForbidNitroBoostTag;

	internal static int __PropertyOffset_NitroBoostSkill;

	private TArray<int>? _NitroBoostSkill;

	internal static int __PropertyOffset_DebugHoldThrottle;

	internal static int __PropertyOffset_DebugNitroBoost;

	internal static int __PropertyOffset_DebugAssistDrift;

	public unsafe int HoldThrottleTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HoldThrottleTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HoldThrottleTime) = value;
		}
	}

	public FGameplayTagContainer ForbidHoldThrottleTag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ForbidHoldThrottleTag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ForbidHoldThrottleTag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_ForbidHoldThrottleTag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ForbidHoldThrottleTag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<int> HoldThrottleSkill
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HoldThrottleSkill ?? (_HoldThrottleSkill = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_HoldThrottleSkill, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(HoldThrottleSkill, value);
		}
	}

	public unsafe int NitroBoostTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NitroBoostTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NitroBoostTime) = value;
		}
	}

	public FGameplayTagContainer ForbidNitroBoostTag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ForbidNitroBoostTag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ForbidNitroBoostTag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_ForbidNitroBoostTag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ForbidNitroBoostTag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<int> NitroBoostSkill
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NitroBoostSkill ?? (_NitroBoostSkill = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_NitroBoostSkill, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(NitroBoostSkill, value);
		}
	}

	public unsafe bool DebugHoldThrottle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugHoldThrottle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugHoldThrottle) = value;
		}
	}

	public unsafe bool DebugNitroBoost
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugNitroBoost);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugNitroBoost) = value;
		}
	}

	public unsafe bool DebugAssistDrift
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugAssistDrift);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugAssistDrift) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Vehicle/Motor/Data/BP_MotorAssistInputConfig.BP_MotorAssistInputConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_MotorAssistInputConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_MotorAssistInputConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_MotorAssistInputConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
